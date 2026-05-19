using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ERP.Models;
using System.Security.Cryptography;
using System.Text;

namespace ERP.Controllers
{
    public class LoginController : Controller
    {
        private readonly string _connString;

        public LoginController(IConfiguration configuration)
        {
            _connString = configuration.GetConnectionString("DefaultConnection")!;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginModel model)
        {
            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            // Get user from DB
            using var cmd = new MySqlCommand("sp_GetUserForLogin", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("p_Username", model.Username);

            using var reader = await cmd.ExecuteReaderAsync();

            if (!reader.HasRows)
            {
                // User not found
                ViewBag.Error = "Invalid username or password.";
                return View(model);
            }

            await reader.ReadAsync();
            int userId = reader.GetInt32("UserId");
            string loginType = reader.GetString("LoginType");
            string? dbPassword = reader.IsDBNull(reader.GetOrdinal("Password")) ? null : reader.GetString("Password");
            string status = reader.GetString("Status");
            int failedAttempts = reader.GetInt32("FailedAttempts");
            bool isLocked = reader.GetBoolean("IsLocked");
            await reader.CloseAsync();
            // GET ROLE FROM USER PERMISSION TABLE

            string role = "";

            string buName = "";

            using (var buCmd = new MySqlCommand(@"
SELECT b.BUName
FROM UserPermission up
INNER JOIN BU_Master b
ON up.BUId = b.BUId
WHERE up.UserId = @UserId
LIMIT 1
", conn))
            {
                buCmd.Parameters.AddWithValue("@UserId", userId);

                var result = await buCmd.ExecuteScalarAsync();

                if (result != null)
                {
                    buName = result.ToString() ?? "";
                }
            }

            using (var roleCmd = new MySqlCommand(@"
    SELECT Role
    FROM UserPermission
    WHERE UserId = @UserId
    LIMIT 1
", conn))
            {
                roleCmd.Parameters.AddWithValue("@UserId", userId);

                var result = await roleCmd.ExecuteScalarAsync();

                if (result != null)
                {
                    role = result.ToString() ?? "";

                    if (role == "O")
                        role = "RiskOwner";

                    else if (role == "C")
                        role = "RiskChampion";

                    else if (role == "N")
                        role = "RiskOfficer";

                    else if (role == "V")
                        role = "Viewer";
                }
                if (model.Username.ToLower() == "admin")
                {
                    role = "Admin";
                    buName = "";
                }
            }

            // Check if locked
            if (isLocked)
            {
                await LogAudit(conn, userId, model.Username, loginType, "LOCKED", ipAddress, "Account is locked");
                ViewBag.Error = "Your account is locked. Please contact administrator.";
                return View(model);
            }

            // Check if inactive
            if (status != "Active")
            {
                ViewBag.Error = "Your account is inactive. Please contact administrator.";
                return View(model);
            }

            // Verify password
            string hashedInput = HashPassword(model.Password);
            if (string.IsNullOrEmpty(dbPassword)
    || dbPassword != hashedInput)
            {
                failedAttempts++;

                if (failedAttempts >= 3)
                {
                    // Lock the account
                    await LockAccount(conn, userId);
                    await LogAudit(conn, userId, model.Username, loginType, "LOCKED", ipAddress, "Too many failed attempts");
                    ViewBag.Error = "Your account has been locked after 3 failed attempts. Contact administrator.";
                }
                else
                {
                    await UpdateFailedAttempts(conn, userId, failedAttempts);
                    await LogAudit(conn, userId, model.Username, loginType, "FAILED", ipAddress, "Wrong password");
                    ViewBag.Error = $"Invalid password. {3 - failedAttempts} attempt(s) remaining.";
                }
                return View(model);
            }

            // Success!
            await ResetFailedAttempts(conn, userId);
            await LogAudit(conn, userId, model.Username, loginType, "SUCCESS", ipAddress, null);

            // Save session
            HttpContext.Session.SetInt32("UserId", userId);

            HttpContext.Session.SetString(
                "Username",
                model.Username);

            HttpContext.Session.SetString(
                "Role",
                role);

            HttpContext.Session.SetString(
                "BU",
                buName);

            return RedirectToAction("Index", "Dashboard");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }

        private async Task UpdateFailedAttempts(MySqlConnection conn, int userId, int attempts)
        {
            using var cmd = new MySqlCommand("sp_UpdateFailedAttempts", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("p_UserId", userId);
            cmd.Parameters.AddWithValue("p_Attempts", attempts);
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task ResetFailedAttempts(MySqlConnection conn, int userId)
        {
            using var cmd = new MySqlCommand("sp_ResetFailedAttempts", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("p_UserId", userId);
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task LockAccount(MySqlConnection conn, int userId)
        {
            using var cmd = new MySqlCommand("sp_LockAccount", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("p_UserId", userId);
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task LogAudit(MySqlConnection conn, int? userId, string username, string loginType, string status, string ipAddress, string failureReason)
        {
            using var cmd = new MySqlCommand("sp_InsertLoginAudit", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("p_UserId", userId.HasValue ? userId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("p_Username", username);
            cmd.Parameters.AddWithValue("p_LoginType", loginType);
            cmd.Parameters.AddWithValue("p_Status", status);
            cmd.Parameters.AddWithValue("p_IPAddress", ipAddress);
            cmd.Parameters.AddWithValue("p_FailureReason", (object)failureReason ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}