using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ERP.Models;

namespace ERP.Controllers
{
    public class BusinessUnitController : Controller
    {
        private readonly string _connString;

        public BusinessUnitController(IConfiguration configuration)
        {
            _connString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Index", "Login");

            var list = new List<BusinessUnitModel>();

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand("SELECT * FROM BU_Master", conn);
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
    }
}