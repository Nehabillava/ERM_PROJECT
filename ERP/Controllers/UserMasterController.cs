using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ERP.Models;

namespace ERP.Controllers
{
    public class UserMasterController : Controller
    {
        private readonly string _connString;

        public UserMasterController(IConfiguration configuration)
        {
            _connString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // =========================
        // LIST USERS
        // =========================
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
                return RedirectToAction("Index", "Dashboard");

            List<UserMasterModel> users = new List<UserMasterModel>();

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand(
                "SELECT UserId, Username, FullName, Email, Mobile, Role, Status FROM user_master",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new UserMasterModel
                {
                    UserId = reader.GetInt32("UserId"),
                    Username = reader["Username"]?.ToString(),
                    FullName = reader["FullName"]?.ToString(),
                    Email = reader["Email"]?.ToString(),
                    Mobile = reader["Mobile"]?.ToString(),
                    Role = reader["Role"]?.ToString(),
                    Status = reader["Status"]?.ToString()
                });
            }

            return View(users);
        }

        // =========================
        // OPEN CREATE PAGE
        // =========================
        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
                return RedirectToAction("Index", "Dashboard");

            return View();
        }

        // =========================
        // SAVE USER
        // =========================
        [HttpPost]
        public async Task<IActionResult> Save(UserMasterModel model)
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
                return RedirectToAction("Index", "Dashboard");

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"
                INSERT INTO user_master 
                (Username, Password, Role, Status, LoginType, FullName, Email, Mobile)
                VALUES 
                (@Username, @Password, @Role, @Status, @LoginType, @FullName, @Email, @Mobile)", conn);

            cmd.Parameters.AddWithValue("@Username", model.Username ?? "");
            cmd.Parameters.AddWithValue("@Password", model.Password ?? "");
            cmd.Parameters.AddWithValue("@Role", model.Role ?? "");
            cmd.Parameters.AddWithValue("@Status", model.Status ?? "Active");
            cmd.Parameters.AddWithValue("@LoginType", "Custom");
            cmd.Parameters.AddWithValue("@FullName", model.FullName ?? "");
            cmd.Parameters.AddWithValue("@Email", model.Email ?? "");
            cmd.Parameters.AddWithValue("@Mobile", model.Mobile ?? "");

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }

        // =========================
        // DELETE USER
        // =========================
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
                return RedirectToAction("Index", "Dashboard");

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            // prevent deleting admin
            var checkCmd = new MySqlCommand(
                "SELECT Username FROM user_master WHERE UserId=@id",
                conn);

            checkCmd.Parameters.AddWithValue("@id", id);

            var username = (string?)await checkCmd.ExecuteScalarAsync();

            if (username == "admin")
                return RedirectToAction("Index");

            var cmd = new MySqlCommand(
                "DELETE FROM user_master WHERE UserId=@id",
                conn);

            cmd.Parameters.AddWithValue("@id", id);

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }
    }
}