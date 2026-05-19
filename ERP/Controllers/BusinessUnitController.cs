using ERP.Models;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;


namespace ERP.Controllers
{
    public class BusinessUnitController : Controller
    {
        private readonly string _connString;

        public BusinessUnitController(IConfiguration configuration)
        {
            _connString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // =============================
        // LOAD BUSINESS UNIT LIST
        // =============================
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("Role");
            var username = HttpContext.Session.GetString("Username");

            ViewBag.Role = role;

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Index", "Login");

            if (role != "Admin")
            {
                return Unauthorized();
            }

            var list = new List<BusinessUnitModel>();

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand(
                "SELECT BUId, BUName, BUShortName, Status FROM BU_Master",
                conn);

            var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new BusinessUnitModel
                {
                    BUId = reader["BUId"].ToString(),
                    BUName = reader["BUName"].ToString(),
                    BUShortName = reader["BUShortName"].ToString(),
                    Status = reader["Status"].ToString()
                });
            }

            return View(list);
        }

        // =============================
        // SAVE (INSERT OR UPDATE)
        // =============================
        [HttpPost]
        public async Task<IActionResult> Save(BusinessUnitModel model)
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

            var role =
                HttpContext.Session.GetString(
                    "Role");

            if (role != "Admin")
            {
                return Unauthorized();
            }
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            if (string.IsNullOrEmpty(model.BUId))
            {
                // Generate next BUId
                var getIdCmd = new MySqlCommand(
                    "SELECT IFNULL(MAX(CAST(SUBSTRING(BUId,3) AS UNSIGNED)),0)+1 FROM BU_Master",
                    conn);

                var nextId = Convert.ToInt32(await getIdCmd.ExecuteScalarAsync());
                string newBUId = "BU" + nextId.ToString("D3");

                var cmd = new MySqlCommand(@"
    INSERT INTO BU_Master (BUId, BUName, BUShortName, Status)
    VALUES (@id, @name, @short, @status)
", conn);

                cmd.Parameters.AddWithValue("@id", newBUId);
                cmd.Parameters.AddWithValue("@name", model.BUName);
                cmd.Parameters.AddWithValue("@short", model.BUShortName);
                cmd.Parameters.AddWithValue("@status", model.Status ?? "Active");

                await cmd.ExecuteNonQueryAsync();
            }
            else
            {
                var cmd = new MySqlCommand(@"
    UPDATE BU_Master 
    SET BUName=@name, BUShortName=@short, Status=@status 
    WHERE BUId=@id
", conn);

                cmd.Parameters.AddWithValue("@id", model.BUId);
                cmd.Parameters.AddWithValue("@name", model.BUName);
                cmd.Parameters.AddWithValue("@short", model.BUShortName);
                cmd.Parameters.AddWithValue("@status", model.Status ?? "Active");

                await cmd.ExecuteNonQueryAsync();
            }

            return RedirectToAction("Index");
        }

        // =============================
        // UPDATE STATUS (TOGGLE SWITCH)
        // =============================
        

        [HttpPost]
        public async Task<IActionResult> UpdateStatus([FromBody] BusinessUnitModel model)
        {
            var username =
    HttpContext.Session.GetString(
        "Username");

            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized();
            }

            var role =
                HttpContext.Session.GetString(
                    "Role");

            if (role != "Admin")
            {
                return Unauthorized();
            }
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand(
                "UPDATE BU_Master SET Status = @status WHERE BUId = @id",
                conn);

            cmd.Parameters.AddWithValue("@id", model.BUId);
            cmd.Parameters.AddWithValue("@status", model.Status);

            await cmd.ExecuteNonQueryAsync();

            return Ok();
        }

        // =============================
        // DELETE
        // =============================
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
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

            var role =
                HttpContext.Session.GetString(
                    "Role");

            if (role != "Admin")
            {
                return Unauthorized();
            }
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand(
                "DELETE FROM BU_Master WHERE BUId = @id",
                conn);

            cmd.Parameters.AddWithValue("@id", id);

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }
    }
}