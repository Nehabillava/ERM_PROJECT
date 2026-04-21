using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ERP.Models;

namespace ERP.Controllers
{
    public class RiskApprovalController : Controller
    {
        private readonly string _connString;

        public RiskApprovalController(IConfiguration configuration)
        {
            _connString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // 🔹 FIX: Sidebar → Approvals (Index)
        public IActionResult Index()
        {
            // TEMP: redirect to first risk (change later to list page)
            return RedirectToAction("Details", new { id = 1 });
        }

        // 🔹 SHOW APPROVAL PAGE
        public async Task<IActionResult> Details(int id)
        {
            RiskEntryModel risk = new RiskEntryModel();
            List<dynamic> history = new List<dynamic>();

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            // 🔹 1. FETCH RISK DETAILS
            var cmd = new MySqlCommand("SELECT * FROM Risk_Master WHERE RiskId=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                risk.RiskId = Convert.ToInt32(reader["RiskId"]);
                risk.Company = reader["Company"]?.ToString();
                risk.Department = reader["Department"]?.ToString();
                risk.RiskCategory = reader["RiskCategory"]?.ToString();
                risk.RiskSubCategory = reader["RiskSubCategory"]?.ToString();
                risk.RiskTitle = reader["RiskTitle"]?.ToString();
                risk.RiskDescription = reader["RiskDescription"]?.ToString();
                risk.MitigationPlan = reader["MitigationPlan"]?.ToString();
                risk.Impact = reader["Impact"]?.ToString();
                risk.Status = reader["Status"]?.ToString();
            }

            reader.Close(); // VERY IMPORTANT

            // 🔹 2. FETCH APPROVAL HISTORY
            var historyCmd = new MySqlCommand(
                "SELECT * FROM RiskApprovalHistory WHERE RiskId=@id ORDER BY ActionDate DESC",
                conn);

            historyCmd.Parameters.AddWithValue("@id", id);

            using var historyReader = await historyCmd.ExecuteReaderAsync();

            while (await historyReader.ReadAsync())
            {
                history.Add(new
                {
                    Date = Convert.ToDateTime(historyReader["ActionDate"]).ToString("yyyy-MM-dd"),
                    Action = historyReader["Action"]?.ToString(),
                    By = historyReader["DoneBy"]?.ToString(),
                    Remarks = historyReader["Remarks"]?.ToString()
                });
            }

            ViewBag.History = history;

            return View(risk);
        }

        // 🔹 APPROVE
        [HttpPost]
        public async Task<IActionResult> Approve(int id, string remarks)
        {
            var username = HttpContext.Session.GetString("Username") ?? "Admin";

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            // ✅ Update Status
            var updateCmd = new MySqlCommand(
                "UPDATE Risk_Master SET Status='Approved' WHERE RiskId=@id", conn);
            updateCmd.Parameters.AddWithValue("@id", id);
            await updateCmd.ExecuteNonQueryAsync();

            // ✅ Insert History
            var historyCmd = new MySqlCommand(@"
                INSERT INTO RiskApprovalHistory
                (RiskId, Action, Remarks, DoneBy)
                VALUES (@rid, 'Approved', @remarks, @user)", conn);

            historyCmd.Parameters.AddWithValue("@rid", id);
            historyCmd.Parameters.AddWithValue("@remarks", remarks);
            historyCmd.Parameters.AddWithValue("@user", username);

            await historyCmd.ExecuteNonQueryAsync();

            return RedirectToAction("Details", new { id = id });
        }

        // 🔹 REJECT
        [HttpPost]
        public async Task<IActionResult> Reject(int id, string remarks)
        {
            var username = HttpContext.Session.GetString("Username") ?? "Admin";

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            // ❌ Update Status
            var updateCmd = new MySqlCommand(
                "UPDATE Risk_Master SET Status='Rejected' WHERE RiskId=@id", conn);
            updateCmd.Parameters.AddWithValue("@id", id);
            await updateCmd.ExecuteNonQueryAsync();

            // ❌ Insert History
            var historyCmd = new MySqlCommand(@"
                INSERT INTO RiskApprovalHistory
                (RiskId, Action, Remarks, DoneBy)
                VALUES (@rid, 'Rejected', @remarks, @user)", conn);

            historyCmd.Parameters.AddWithValue("@rid", id);
            historyCmd.Parameters.AddWithValue("@remarks", remarks);
            historyCmd.Parameters.AddWithValue("@user", username);

            await historyCmd.ExecuteNonQueryAsync();

            return RedirectToAction("Details", new { id = id });
        }
    }
}