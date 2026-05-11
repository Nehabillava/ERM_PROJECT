using ERP.Models;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace ERP.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IConfiguration _configuration;

        public DashboardController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ==============================
        // DASHBOARD PAGE
        // ==============================

        public IActionResult Index(string financialYear, string businessUnit)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }

            DashboardViewModel model = new DashboardViewModel();

            model.FinancialYear = financialYear;
            model.BusinessUnit = businessUnit;

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // =========================
                // Dropdowns
                // =========================

                string fyQuery = @"
                    SELECT DISTINCT FinancialYear
                    FROM risk_master
                    ORDER BY FinancialYear DESC";

                using (MySqlCommand cmd = new MySqlCommand(fyQuery, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.FinancialYears.Add(reader["FinancialYear"].ToString());
                    }
                }

                string buQuery = @"
                    SELECT DISTINCT Company
                    FROM risk_master
                    ORDER BY Company";

                using (MySqlCommand cmd = new MySqlCommand(buQuery, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.BusinessUnits.Add(reader["Company"].ToString());
                    }
                }

                // =========================
                // Filters
                // =========================

                string whereClause = " WHERE 1=1 ";

                if (!string.IsNullOrEmpty(financialYear))
                {
                    whereClause += " AND FinancialYear = @FinancialYear ";
                }

                if (!string.IsNullOrEmpty(businessUnit))
                {
                    whereClause += " AND Company = @BusinessUnit ";
                }

                // =========================
                // Total Risks
                // =========================

                string totalQuery = $@"
                    SELECT COUNT(*)
                    FROM risk_master
                    {whereClause}";

                using (MySqlCommand cmd = new MySqlCommand(totalQuery, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue("@FinancialYear", financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue("@BusinessUnit", businessUnit);
                    }

                    model.TotalRisks = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // =========================
                // Risks By Business Unit
                // =========================

                string query1 = $@"
                    SELECT Company, COUNT(*) Total
                    FROM risk_master
                    {whereClause}
                    GROUP BY Company";

                using (MySqlCommand cmd = new MySqlCommand(query1, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue("@FinancialYear", financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue("@BusinessUnit", businessUnit);
                    }

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            model.RisksByBusinessUnit.Add(
                                reader["Company"].ToString(),
                                Convert.ToInt32(reader["Total"])
                            );
                        }
                    }
                }

                // =========================
                // Risks By Quarter
                // =========================

                string query2 = $@"
                    SELECT 
                        CONCAT('Q', QUARTER(TargetDate)) AS Quarter,
                        COUNT(*) AS Total
                    FROM risk_master
                    {whereClause}
                    GROUP BY QUARTER(TargetDate)";

                using (MySqlCommand cmd = new MySqlCommand(query2, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue("@FinancialYear", financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue("@BusinessUnit", businessUnit);
                    }

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            model.RisksByQuarter.Add(
                                reader["Quarter"].ToString(),
                                Convert.ToInt32(reader["Total"])
                            );
                        }
                    }
                }

                // =========================
                // Risks By Function
                // =========================

                string query3 = $@"
                    SELECT FunctionName, COUNT(*) Total
                    FROM risk_master
                    {whereClause}
                    GROUP BY FunctionName";

                using (MySqlCommand cmd = new MySqlCommand(query3, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue("@FinancialYear", financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue("@BusinessUnit", businessUnit);
                    }

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            model.RisksByFunction.Add(
                                reader["FunctionName"].ToString(),
                                Convert.ToInt32(reader["Total"])
                            );
                        }
                    }
                }

                // =========================
                // Pending Risks
                // =========================

                string pendingQuery = @"
    SELECT COUNT(*)
    FROM risk_master
    WHERE Status = 'Pending'";

                using (MySqlCommand cmd = new MySqlCommand(pendingQuery, conn))
                {
                    model.PendingApprovals = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // =========================
                // Approved Risks
                // =========================

                string approvedQuery = @"
                    SELECT COUNT(*)
                    FROM risk_master
                    WHERE Status = 'Approved'";

                using (MySqlCommand cmd = new MySqlCommand(approvedQuery, conn))
                {
                    model.ApprovedRisks = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // =========================
                // Rejected Risks
                // =========================

                string rejectedQuery = @"
                    SELECT COUNT(*)
                    FROM risk_master
                    WHERE Status = 'Rejected'";

                using (MySqlCommand cmd = new MySqlCommand(rejectedQuery, conn))
                {
                    model.RejectedRisks = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // =========================
                // Overdue Risks
                // =========================

                string overdueQuery = $@"
                    SELECT COUNT(*)
                    FROM risk_master
                    {whereClause}
                    AND TargetDate < CURDATE()
                    AND Status = 'In Progress'";

                using (MySqlCommand cmd = new MySqlCommand(overdueQuery, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue("@FinancialYear", financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue("@BusinessUnit", businessUnit);
                    }

                    model.OverdueRisks = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            ViewBag.Username = username;

            return View(model);
        }

        // ==============================
        // LINE OF ACTION PAGE
        // ==============================

        public IActionResult LineOfAction(string financialYear, string businessUnit)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }

            LineOfActionViewModel model = new LineOfActionViewModel();

            model.FinancialYear = financialYear;
            model.BusinessUnit = businessUnit;

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // =========================
                // Dropdowns
                // =========================

                string fyQuery = @"
                    SELECT DISTINCT FinancialYear
                    FROM risk_master";

                using (MySqlCommand cmd = new MySqlCommand(fyQuery, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.FinancialYears.Add(reader["FinancialYear"].ToString());
                    }
                }

                string buQuery = @"
                    SELECT DISTINCT Company
                    FROM risk_master";

                using (MySqlCommand cmd = new MySqlCommand(buQuery, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.BusinessUnits.Add(reader["Company"].ToString());
                    }
                }

                string whereClause = " WHERE 1=1 ";

                if (!string.IsNullOrEmpty(financialYear))
                {
                    whereClause += " AND FinancialYear = @FinancialYear ";
                }

                if (!string.IsNullOrEmpty(businessUnit))
                {
                    whereClause += " AND Company = @BusinessUnit ";
                }

                // =========================
                // Risk Levels
                // =========================

                string riskQuery = $@"
                    SELECT RiskRating, COUNT(*) Total
                    FROM risk_master
                    {whereClause}
                    GROUP BY RiskRating";

                using (MySqlCommand cmd = new MySqlCommand(riskQuery, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue("@FinancialYear", financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue("@BusinessUnit", businessUnit);
                    }

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            model.RiskLevels.Add(
                                reader["RiskRating"].ToString(),
                                Convert.ToInt32(reader["Total"])
                            );
                        }
                    }
                }

                // =========================
                // Status Counts
                // =========================

                string statusQuery = $@"
                    SELECT Status, COUNT(*) Total
                    FROM risk_master
                    {whereClause}
                    GROUP BY Status";

                using (MySqlCommand cmd = new MySqlCommand(statusQuery, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue("@FinancialYear", financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue("@BusinessUnit", businessUnit);
                    }

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string status = reader["Status"].ToString();
                            int count = Convert.ToInt32(reader["Total"]);

                            switch (status)
                            {
                                case "Not Started":
                                    model.NotStartedCount = count;
                                    break;

                                case "In Progress":
                                    model.InProgressCount = count;
                                    break;

                                case "Completed":
                                    model.CompletedCount = count;
                                    break;
                            }
                        }
                    }
                }

                // =========================
                // Overdue
                // =========================

                string overdueQuery = $@"
                    SELECT COUNT(*)
                    FROM risk_master
                    {whereClause}
                    AND TargetDate < CURDATE()
                    AND Status = 'In Progress'";

                using (MySqlCommand cmd = new MySqlCommand(overdueQuery, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue("@FinancialYear", financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue("@BusinessUnit", businessUnit);
                    }

                    model.OverdueCount = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            return View(model);
        }
    }
}