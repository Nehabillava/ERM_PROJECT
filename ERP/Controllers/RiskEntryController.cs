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

        // ===================== INDEX =====================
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

        // ===================== VIEW =====================
        public async Task<IActionResult> View(int id)
        {
            var risk = await GetRiskById(id);
            return View(risk);
        }

        // ===================== CREATE =====================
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

            var cmd = new MySqlCommand("SELECT BUName FROM BU_Master WHERE Status='Active'", conn);
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    companies.Add(reader["BUName"].ToString());
                }
            }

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

        // ===================== SAVE =====================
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

        // ===================== EDIT =====================
        // ===================== EDIT (GET) =====================
        public async Task<IActionResult> Edit(int id)
        {
            var risk = await GetRiskById(id);

            List<string> companies = new List<string>();

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            // Load Companies (same as Create)
            var cmd = new MySqlCommand("SELECT BUName FROM BU_Master WHERE Status='Active'", conn);
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    companies.Add(reader["BUName"].ToString());
                }
            }

            ViewBag.Companies = companies;

            return View(risk);
        }

        // ===================== EDIT (POST) =====================
        [HttpPost]
        public async Task<IActionResult> Edit(RiskEntryModel model)
        {
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"
        UPDATE Risk_Master SET
        Company = @Company,
        Department = @Department,
        RiskCategory = @RiskCategory,
        RiskSubCategory = @RiskSubCategory,
        RiskTitle = @RiskTitle,
        RiskDescription = @RiskDescription,
        Impact = @Impact,
        Likelihood = @Likelihood,
        RiskRating = @RiskRating,
        MitigationPlan = @MitigationPlan,
        RiskOwner = @RiskOwner,
        RiskChampion = @RiskChampion,
        TargetDate = @TargetDate,
        ReviewFrequency = @ReviewFrequency
        WHERE RiskId = @RiskId", conn);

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
            cmd.Parameters.AddWithValue("@RiskId", model.RiskId);

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }

        // ===================== UPDATE STATUS =====================
        public async Task<IActionResult> UpdateStatus(int id)
        {
            var risk = await GetRiskById(id);
            return View(risk);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            // 1️⃣ Get current status
            var getCmd = new MySqlCommand("SELECT Status FROM Risk_Master WHERE RiskId=@id", conn);
            getCmd.Parameters.AddWithValue("@id", id);

            var currentStatus = (string?)await getCmd.ExecuteScalarAsync();

            // 2️⃣ Restrict downgrade
            if (currentStatus == "Completed" && status != "Completed")
            {
                TempData["Error"] = "Cannot change Completed risk";
                return RedirectToAction("UpdateStatus", new { id });
            }

            if (currentStatus == "In Progress" && status == "Not Started")
            {
                TempData["Error"] = "Cannot move back to Not Started";
                return RedirectToAction("UpdateStatus", new { id });
            }

            // 3️⃣ Update status
            var updateCmd = new MySqlCommand(
                "UPDATE Risk_Master SET Status=@status WHERE RiskId=@id", conn);

            updateCmd.Parameters.AddWithValue("@status", status);
            updateCmd.Parameters.AddWithValue("@id", id);

            await updateCmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }

        // ===================== QUARTERLY UPDATE =====================
        public async Task<IActionResult> QuarterlyUpdate(int id)
        {
            var risk = await GetRiskById(id);

            List<RiskQuarterlyUpdateModel> history = new();

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand(
                "SELECT * FROM Risk_Quarterly_Update WHERE RiskId=@id ORDER BY UpdatedDate DESC", conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                history.Add(new RiskQuarterlyUpdateModel
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    RiskId = Convert.ToInt32(reader["RiskId"]),
                    Quarter = reader["Quarter"]?.ToString(),
                    Progress = Convert.ToInt32(reader["Progress"]),
                    Comments = reader["Comments"]?.ToString(),
                    UpdatedDate = reader["UpdatedDate"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(reader["UpdatedDate"])
                });
            }

            ViewBag.History = history;
            ViewBag.RiskTitle = risk.RiskTitle;

            return View(risk);
        }

        [HttpPost]
        public async Task<IActionResult> QuarterlyUpdate(RiskQuarterlyUpdateModel model)
        {
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            // 1️⃣ Insert update
            var insertCmd = new MySqlCommand(@"
        INSERT INTO Risk_Quarterly_Update (RiskId, Quarter, Progress, Comments)
        VALUES (@RiskId, @Quarter, @Progress, @Comments)", conn);

            insertCmd.Parameters.AddWithValue("@RiskId", model.RiskId);
            insertCmd.Parameters.AddWithValue("@Quarter", model.Quarter);
            insertCmd.Parameters.AddWithValue("@Progress", model.Progress);
            insertCmd.Parameters.AddWithValue("@Comments", model.Comments ?? "");

            await insertCmd.ExecuteNonQueryAsync();

            // 2️⃣ Get MAX progress for that risk
            var maxCmd = new MySqlCommand(@"
        SELECT MAX(Progress) 
        FROM Risk_Quarterly_Update 
        WHERE RiskId = @RiskId", conn);

            maxCmd.Parameters.AddWithValue("@RiskId", model.RiskId);

            var maxProgressObj = await maxCmd.ExecuteScalarAsync();
            int maxProgress = maxProgressObj != DBNull.Value ? Convert.ToInt32(maxProgressObj) : 0;

            // 3️⃣ Decide status
            string status = "";

            if (maxProgress == 100)
                status = "Completed";
            else if (maxProgress > 0)
                status = "In Progress";
            else
                status = "Not Started";

            // 4️⃣ Update Risk_Master
            var updateCmd = new MySqlCommand(@"
        UPDATE Risk_Master 
        SET Status = @Status 
        WHERE RiskId = @RiskId", conn);

            updateCmd.Parameters.AddWithValue("@Status", status);
            updateCmd.Parameters.AddWithValue("@RiskId", model.RiskId);

            await updateCmd.ExecuteNonQueryAsync();

            return RedirectToAction("QuarterlyUpdate", new { id = model.RiskId });
        }

        // ===================== DELETE =====================
        public async Task<IActionResult> Delete(int id)
        {
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand("DELETE FROM Risk_Master WHERE RiskId = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }

        // ===================== COMMON METHOD =====================
        private async Task<RiskEntryModel> GetRiskById(int id)
        {
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand("SELECT * FROM Risk_Master WHERE RiskId=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new RiskEntryModel
                {
                    RiskId = Convert.ToInt32(reader["RiskId"]),

                    Company = reader["Company"]?.ToString(),
                    Department = reader["Department"]?.ToString(),
                    RiskCategory = reader["RiskCategory"]?.ToString(),
                    RiskSubCategory = reader["RiskSubCategory"]?.ToString(),

                    RiskTitle = reader["RiskTitle"]?.ToString(),
                    RiskDescription = reader["RiskDescription"]?.ToString(),

                    Impact = reader["Impact"]?.ToString(),
                    Likelihood = reader["Likelihood"]?.ToString(),
                    RiskRating = reader["RiskRating"]?.ToString(),

                    MitigationPlan = reader["MitigationPlan"]?.ToString(),

                    RiskOwner = reader["RiskOwner"]?.ToString(),
                    RiskChampion = reader["RiskChampion"]?.ToString(),

                    ReviewFrequency = reader["ReviewFrequency"]?.ToString(),
                    Status = reader["Status"]?.ToString(),

                    TargetDate = reader["TargetDate"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(reader["TargetDate"])
                };
            }

            return new RiskEntryModel();
        }
    }
    }