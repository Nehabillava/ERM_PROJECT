using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ERP.Models;

namespace ERP.Controllers
{
    public class UserPermissionController : Controller
    {
        private readonly string _connString;

        public UserPermissionController(IConfiguration configuration)
        {
            _connString =
                configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IActionResult> Index(
            string search = "",
            string role = "",
            string bu = "",
            int page = 1)
        {
            var username =
    HttpContext.Session.GetString(
        "Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var sessionRole =
                HttpContext.Session.GetString(
                    "Role");

            if (sessionRole != "Admin")
            {
                return Unauthorized();
            }
            int pageSize = 10;

            List<UserPermissionModel> permissions = new();

            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            // TOTAL COUNT

            var countCmd = new MySqlCommand(@"

                SELECT COUNT(*)

                FROM UserPermission up

                INNER JOIN user_master u
                    ON up.UserId = u.UserId

                INNER JOIN bu_master b
                    ON up.BUId = b.BUId

                WHERE
                (
                    u.FullName LIKE @search
                    OR u.Username LIKE @search
                    OR b.BUName LIKE @search
                )

                AND
                (
                    @role = ''
                    OR up.Role = @role
                )

                AND
                (
                    @bu = ''
                    OR b.BUName = @bu
                )

            ", conn);

            countCmd.Parameters.AddWithValue(
                "@search",
                "%" + search + "%");

            countCmd.Parameters.AddWithValue(
                "@role",
                role);

            countCmd.Parameters.AddWithValue(
                "@bu",
                bu);

            int totalRecords =
                Convert.ToInt32(
                    await countCmd.ExecuteScalarAsync());

            int totalPages =
                (int)Math.Ceiling(
                    (double)totalRecords / pageSize);

            // MAIN QUERY

            var cmd = new MySqlCommand(@"

                SELECT
                    up.PermissionId,
                    up.UserId,
                    u.Username,
                    u.FullName,
                    up.BUId,
                    b.BUName,
                    up.Role

                FROM UserPermission up

                INNER JOIN user_master u
                    ON up.UserId = u.UserId

                INNER JOIN bu_master b
                    ON up.BUId = b.BUId

                WHERE
                (
                    u.FullName LIKE @search
                    OR u.Username LIKE @search
                    OR b.BUName LIKE @search
                )

                AND
                (
                    @role = ''
                    OR up.Role = @role
                )

                AND
                (
                    @bu = ''
                    OR b.BUName = @bu
                )

                ORDER BY up.PermissionId DESC

                LIMIT @limit OFFSET @offset

            ", conn);

            cmd.Parameters.AddWithValue(
                "@search",
                "%" + search + "%");

            cmd.Parameters.AddWithValue(
                "@role",
                role);

            cmd.Parameters.AddWithValue(
                "@bu",
                bu);

            cmd.Parameters.AddWithValue(
                "@limit",
                pageSize);

            cmd.Parameters.AddWithValue(
                "@offset",
                (page - 1) * pageSize);

            using var reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                permissions.Add(new UserPermissionModel
                {
                    PermissionId =
                        reader.GetInt32("PermissionId"),

                    UserId =
                        reader.GetInt32("UserId"),

                    Username =
                        reader["Username"]?.ToString(),

                    FullName =
                        reader["FullName"]?.ToString(),

                    BUId =
                        reader["BUId"]?.ToString(),

                    BUName =
                        reader["BUName"]?.ToString(),

                    Role =
                        reader["Role"]?.ToString()
                });
            }

            ViewBag.CurrentPage = page;

            ViewBag.TotalPages = totalPages;

            ViewBag.Search = search;

            ViewBag.SelectedRole = role;

            ViewBag.SelectedBU = bu;

            ViewBag.Users = await GetUsers();

            ViewBag.BusinessUnits =
                await GetBusinessUnits();

            return View(permissions);
        }

        [HttpPost]
        public async Task<IActionResult> Save(
            int? permissionId,
            int userId,
            string buId,
            string role)
        {
            var username =
    HttpContext.Session.GetString(
        "Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var sessionRole =
                HttpContext.Session.GetString(
                    "Role");

            if (sessionRole != "Admin")
            {
                return Unauthorized();
            }
            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            MySqlCommand cmd;

            // UPDATE

            if (permissionId.HasValue
                && permissionId > 0)
            {
                cmd = new MySqlCommand(@"

                    UPDATE UserPermission

                    SET
                        UserId = @UserId,
                        BUId = @BUId,
                        Role = @Role

                    WHERE PermissionId = @PermissionId

                ", conn);

                cmd.Parameters.AddWithValue(
                    "@PermissionId",
                    permissionId);
            }

            // INSERT

            else
            {
                cmd = new MySqlCommand(@"

                    INSERT INTO UserPermission
                    (UserId, BUId, Role)

                    VALUES
                    (@UserId, @BUId, @Role)

                ", conn);
            }

            cmd.Parameters.AddWithValue(
                "@UserId",
                userId);

            cmd.Parameters.AddWithValue(
                "@BUId",
                buId);

            cmd.Parameters.AddWithValue(
                "@Role",
                role);

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var username =
    HttpContext.Session.GetString(
        "Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var sessionRole =
                HttpContext.Session.GetString(
                    "Role");

            if (sessionRole != "Admin")
            {
                return Unauthorized();
            }
            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"

                DELETE FROM UserPermission
                WHERE PermissionId = @Id

            ", conn);

            cmd.Parameters.AddWithValue("@Id", id);

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }

        private async Task<List<UserMasterModel>> GetUsers()
        {
            List<UserMasterModel> users = new();

            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"

                SELECT
                    UserId,
                    Username,
                    FullName

                FROM user_master

                WHERE Status='Active'

                ORDER BY FullName

            ", conn);

            using var reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new UserMasterModel
                {
                    UserId =
                        reader.GetInt32("UserId"),

                    Username =
                        reader["Username"]?.ToString(),

                    FullName =
                        reader["FullName"]?.ToString()
                });
            }

            return users;
        }

        private async Task<List<BusinessUnitModel>> GetBusinessUnits()
        {
            List<BusinessUnitModel> bus = new();

            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"

                SELECT BUId, BUName
                FROM bu_master
                ORDER BY BUName

            ", conn);

            using var reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                bus.Add(new BusinessUnitModel
                {
                    BUId =
                        reader["BUId"]?.ToString(),

                    BUName =
                        reader["BUName"]?.ToString()
                });
            }

            return bus;
        }

        
[HttpGet]
public async Task<IActionResult> Create()
        {
            var username =
    HttpContext.Session.GetString(
        "Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var sessionRole =
                HttpContext.Session.GetString(
                    "Role");

            if (sessionRole != "Admin")
            {
                return Unauthorized();
            }
            ViewBag.Users = await GetUsers();

            ViewBag.BusinessUnits =
                await GetBusinessUnits();

            return View();
        }



[HttpGet]
public async Task<IActionResult> Edit(int id)
        {
            var username =
    HttpContext.Session.GetString(
        "Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var sessionRole =
                HttpContext.Session.GetString(
                    "Role");

            if (sessionRole != "Admin")
            {
                return Unauthorized();
            }
            UserPermissionModel model = new();

            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"

        SELECT *
        FROM UserPermission
        WHERE PermissionId=@Id

    ", conn);

            cmd.Parameters.AddWithValue("@Id", id);

            using var reader =
                await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                model.PermissionId =
                    reader.GetInt32("PermissionId");

                model.UserId =
                    reader.GetInt32("UserId");

                model.BUId =
                    reader["BUId"]?.ToString();

                model.Role =
                    reader["Role"]?.ToString();
            }

            ViewBag.Users = await GetUsers();

            ViewBag.BusinessUnits =
                await GetBusinessUnits();

            return View(model);
        }



    }
}
