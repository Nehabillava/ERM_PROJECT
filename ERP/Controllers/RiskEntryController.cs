using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using MySqlConnector;
using ERP.Models;

namespace ERP.Controllers
{
    public class RiskEntryController : Controller
    {
        private readonly string _connString;

        public RiskEntryController(IConfiguration configuration)
        {
            _connString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IActionResult> Index()
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }

            List<RiskEntryModel> risks = new List<RiskEntryModel>();

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand("SELECT * FROM Risk_Master ORDER BY RiskId DESC", conn);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                risks.Add(new RiskEntryModel
                {
                    Company = reader["Company"]?.ToString(),
                    Department = reader["Department"]?.ToString(),
                    RiskCategory = reader["RiskCategory"]?.ToString(),
                    RiskTitle = reader["RiskTitle"]?.ToString(),
                    Status = reader["Status"]?.ToString(),
                    RiskId = Convert.ToInt32(reader["RiskId"])
                });
            }

            return View(risks);
        }

        public async Task<IActionResult> Create()
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }

            List<string> companies = new List<string>();
            List<string> categories = new List<string>();

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            // ✅ FETCH COMPANIES
            var cmd = new MySqlCommand("SELECT BUName FROM BU_Master WHERE Status='Active'", conn);

            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    companies.Add(reader["BUName"].ToString());
                }
            } // reader closed here automatically

            // ✅ FETCH CATEGORIES
            var cmd2 = new MySqlCommand("SELECT RiskCatName FROM riskcategory_master WHERE Status='Active'", conn);
            using (var reader2 = await cmd2.ExecuteReaderAsync())
            {
                while (await reader2.ReadAsync())
                {
                    categories.Add(reader2["RiskCatName"].ToString());
                }
            }

            ViewBag.Companies = companies;
            ViewBag.Categories = categories;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Save(RiskEntryModel model)
        {
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"
                INSERT INTO Risk_Master
                (Company, Department, RiskCategory, RiskSubCategory, RiskTitle,
                 RiskDescription, Impact, Likelihood, RiskRating,
                 MitigationPlan, RiskOwner, RiskChampion, TargetDate,
                 ReviewFrequency, Status)
                VALUES
                (@Company, @Department, @RiskCategory, @RiskSubCategory, @RiskTitle,
                 @RiskDescription, @Impact, @Likelihood, @RiskRating,
                 @MitigationPlan, @RiskOwner, @RiskChampion, @TargetDate,
                 @ReviewFrequency, @Status)", conn);

            cmd.Parameters.AddWithValue("@Company", model.Company ?? "");
            cmd.Parameters.AddWithValue("@Department", model.Department ?? "");
            cmd.Parameters.AddWithValue("@RiskCategory", model.RiskCategory ?? "");
            cmd.Parameters.AddWithValue("@RiskSubCategory", model.RiskSubCategory ?? "");
            cmd.Parameters.AddWithValue("@RiskTitle", model.RiskTitle ?? "");
            cmd.Parameters.AddWithValue("@RiskDescription", model.RiskDescription ?? "");
            cmd.Parameters.AddWithValue("@Impact", model.Impact ?? "");
            cmd.Parameters.AddWithValue("@Likelihood", model.Likelihood ?? "");
            cmd.Parameters.AddWithValue("@RiskRating", model.RiskRating ?? "");
            cmd.Parameters.AddWithValue("@MitigationPlan", model.MitigationPlan ?? "");
            cmd.Parameters.AddWithValue("@RiskOwner", model.RiskOwner ?? "");
            cmd.Parameters.AddWithValue("@RiskChampion", model.RiskChampion ?? "");
            cmd.Parameters.AddWithValue("@TargetDate", model.TargetDate);
            cmd.Parameters.AddWithValue("@ReviewFrequency", model.ReviewFrequency ?? "");
            cmd.Parameters.AddWithValue("@Status", model.Status ?? "");

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand("DELETE FROM Risk_Master WHERE RiskId = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }
    }
}