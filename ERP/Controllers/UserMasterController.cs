using ERP.Models;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using System.Security.Cryptography;
using System.Text;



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
        public async Task<IActionResult> Index(
            string search = "",
            int page = 1)
        {
            var username =
    HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var role =
                HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return Unauthorized();
            }




            int pageSize = 10;

            List<UserMasterModel> users = new();

            using var conn = new MySqlConnection(_connString);

            await conn.OpenAsync();

            // TOTAL COUNT

            var countCmd = new MySqlCommand(@"
                SELECT COUNT(*)
                FROM user_master
                WHERE
                    FullName LIKE @search
                    OR Username LIKE @search
                    OR Email LIKE @search",
                conn);

            countCmd.Parameters.AddWithValue(
                "@search",
                "%" + search + "%");

            int totalUsers =
                Convert.ToInt32(await countCmd.ExecuteScalarAsync());

            int totalPages =
                (int)Math.Ceiling((double)totalUsers / pageSize);

            // PAGINATION QUERY

            int offset = (page - 1) * pageSize;

            var cmd = new MySqlCommand(@"
        SELECT UserId,
            Username,
            FullName,
            Email,
            Mobile,
            Role,
            Status
        FROM user_master
        WHERE
            FullName LIKE @search
            OR Username LIKE @search
            OR Email LIKE @search
        ORDER BY UserId DESC
        LIMIT @PageSize OFFSET @Offset", conn);

            cmd.Parameters.AddWithValue("@PageSize", pageSize);
            cmd.Parameters.AddWithValue(
                "@search",
                "%" + search + "%");
            cmd.Parameters.AddWithValue("@Offset", offset);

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

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Search = search;

            return View(users);
        }

        // =========================
        // OPEN CREATE PAGE
        // =========================
        public IActionResult Create()
        {
            var username =
    HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var role =
                HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return Unauthorized();
            }



            return View();
        }

        // =========================
        // SAVE USER
        // =========================
        // =========================
        // SAVE USER
        // =========================
        [HttpPost]
        public async Task<IActionResult> Save(UserMasterModel model)
        {
            var username =
    HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var role =
                HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return Unauthorized();
            }



            using var conn = new MySqlConnection(_connString);

            await conn.OpenAsync();

            // HASH PASSWORD

            string hashedPassword = Convert.ToHexString(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(model.Password ?? "")
                )
            ).ToLower();

            var cmd = new MySqlCommand(@"
        INSERT INTO user_master 
        (
            Username,
            Password,
            Role,
            Status,
            LoginType,
            FullName,
            Email,
            Mobile
        )
        VALUES 
        (
            @Username,
            @Password,
            @Role,
            @Status,
            @LoginType,
            @FullName,
            @Email,
            @Mobile
        )", conn);

            cmd.Parameters.AddWithValue("@Username", model.Username ?? "");

            cmd.Parameters.AddWithValue("@Password", hashedPassword);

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
            var username =
    HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var role =
                HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return Unauthorized();
            }



            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            // prevent deleting admin
            var checkCmd = new MySqlCommand(
                "SELECT Username FROM user_master WHERE UserId=@id",
                conn);

            checkCmd.Parameters.AddWithValue("@id", id);

            var dbUsername =
    (string?)await checkCmd.ExecuteScalarAsync();

            if (dbUsername == "admin")
                return RedirectToAction("Index");

            var cmd = new MySqlCommand(
                "DELETE FROM user_master WHERE UserId=@id",
                conn);

            cmd.Parameters.AddWithValue("@id", id);

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }

        // =========================
        // OPEN EDIT PAGE
        // =========================

        public async Task<IActionResult> Edit(int id)
        {
            var username =
    HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var role =
                HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return Unauthorized();
            }



            UserMasterModel user = new();

            using var conn = new MySqlConnection(_connString);

            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"
        SELECT UserId,
               Username,
               FullName,
               Email,
               Mobile,
               Role,
               Status
        FROM user_master
        WHERE UserId=@id", conn);

            cmd.Parameters.AddWithValue("@id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                user.UserId = reader.GetInt32("UserId");
                user.Username = reader["Username"]?.ToString();
                user.FullName = reader["FullName"]?.ToString();
                user.Email = reader["Email"]?.ToString();
                user.Mobile = reader["Mobile"]?.ToString();
                user.Role =
    reader["Role"]?.ToString();
                user.Status = reader["Status"]?.ToString();
            }

            return View(user);
        }

        // =========================
        // UPDATE USER
        // =========================

        [HttpPost]
        public async Task<IActionResult> Update(UserMasterModel model)
        {
            var username =
    HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var role =
                HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return Unauthorized();
            }




            using var conn = new MySqlConnection(_connString);

            await conn.OpenAsync();
                
            var cmd = new MySqlCommand(@"
        UPDATE user_master
        SET
            FullName=@FullName,
            Email=@Email,
            Mobile=@Mobile,
            Status=@Status
        WHERE UserId=@UserId", conn);

            cmd.Parameters.AddWithValue("@UserId", model.UserId);
            cmd.Parameters.AddWithValue("@FullName", model.FullName ?? "");
            cmd.Parameters.AddWithValue("@Email", model.Email ?? "");
            cmd.Parameters.AddWithValue("@Mobile", model.Mobile ?? "");
            cmd.Parameters.AddWithValue("@Status", model.Status ?? "Active");

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }
    }
}