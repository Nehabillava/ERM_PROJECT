using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ERP.Models;

namespace ERP.Controllers
{
    public class ProfileController : Controller
    {
        private readonly string _connString;

        public ProfileController(IConfiguration configuration)
        {
            _connString =
                configuration.GetConnectionString(
                    "DefaultConnection");
        }

        public async Task<IActionResult> Index()
        {
            var username =
                HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            UserMasterModel model =
                new UserMasterModel();

            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"

SELECT *

FROM User_Master

WHERE Username = @Username

", conn);

            cmd.Parameters.AddWithValue(
                "@Username",
                username);

            using var reader =
                await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                model.UserId =
                    Convert.ToInt32(reader["UserId"]);

                model.Username =
                    reader["Username"]?.ToString();

                model.FullName =
                    reader["FullName"]?.ToString();

                model.Email =
                    reader["Email"]?.ToString();

                model.Mobile =
                    reader["Mobile"]?.ToString();

                model.Status =
                    reader["Status"]?.ToString();

                model.AdminFlag =
                    reader["AdminFlag"]?.ToString();

                model.CreatedDate =
                    Convert.ToDateTime(
                        reader["CreatedDate"]);
            }

            return View(model);
        }
    }
}