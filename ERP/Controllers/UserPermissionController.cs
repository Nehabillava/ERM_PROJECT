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
            _connString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IActionResult> Index()
        {
            List<UserPermissionModel> permissions = new();

            using var conn = new MySqlConnection(_connString);

            await conn.OpenAsync();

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
            ", conn);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                permissions.Add(new UserPermissionModel
                {
                    PermissionId = reader.GetInt32("PermissionId"),

                    UserId = reader.GetInt32("UserId"),

                    Username = reader["Username"]?.ToString(),

                    FullName = reader["FullName"]?.ToString(),

                    BUId = reader["BUId"]?.ToString(),

                    BUName = reader["BUName"]?.ToString(),

                    Role = reader["Role"]?.ToString()
                });
            }

            ViewBag.Users = await GetUsers();

            ViewBag.BusinessUnits = await GetBusinessUnits();
            return View(permissions);
        }

        [HttpPost]
        public async Task<IActionResult> Save(
    int? permissionId,
    int userId,
    string buId,
    string role)
        {
            using var conn = new MySqlConnection(_connString);

            await conn.OpenAsync();

            MySqlCommand cmd;

            // UPDATE
            if (permissionId.HasValue && permissionId > 0)
            {
                cmd = new MySqlCommand(@"
            UPDATE UserPermission
            SET
                UserId = @UserId,
                BUId = @BUId,
                Role = @Role
            WHERE PermissionId = @PermissionId
        ", conn);

                cmd.Parameters.AddWithValue("@PermissionId", permissionId);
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

            cmd.Parameters.AddWithValue("@UserId", userId);

            cmd.Parameters.AddWithValue("@BUId", buId);

            cmd.Parameters.AddWithValue("@Role", role);

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            using var conn = new MySqlConnection(_connString);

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

            using var conn = new MySqlConnection(_connString);

            await conn.OpenAsync();

            var cmd = new MySqlCommand(
                "SELECT UserId, Username, FullName FROM user_master",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new UserMasterModel
                {
                    UserId = reader.GetInt32("UserId"),

                    Username = reader["Username"]?.ToString(),

                    FullName = reader["FullName"]?.ToString()
                });
            }

            return users;
        }

        private async Task<List<BusinessUnitModel>> GetBusinessUnits()
        {
            List<BusinessUnitModel> bus = new();

            using var conn = new MySqlConnection(_connString);

            await conn.OpenAsync();

            var cmd = new MySqlCommand(
                "SELECT BUId, BUName FROM bu_master",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                bus.Add(new BusinessUnitModel
                {
                    BUId = reader["BUId"]?.ToString(),

                    BUName = reader["BUName"]?.ToString()
                });
            }

            return bus;
        }
    }
}