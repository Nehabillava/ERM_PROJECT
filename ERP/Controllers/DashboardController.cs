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

        // =========================================
        // DASHBOARD PAGE
        // =========================================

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

            string connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                conn.Open();

                // =========================================
                // DROPDOWNS
                // =========================================

                string fyQuery = @"
                    SELECT DISTINCT FinancialYear
                    FROM risk_master
                    ORDER BY FinancialYear DESC";

                using (MySqlCommand cmd =
                    new MySqlCommand(fyQuery, conn))
                using (MySqlDataReader reader =
                    cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.FinancialYears.Add(
                            reader["FinancialYear"].ToString());
                    }
                }

                string buQuery = @"
                    SELECT DISTINCT Company
                    FROM risk_master
                    ORDER BY Company";

                using (MySqlCommand cmd =
                    new MySqlCommand(buQuery, conn))
                using (MySqlDataReader reader =
                    cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.BusinessUnits.Add(
                            reader["Company"].ToString());
                    }
                }

                // =========================================
                // FILTERS
                // =========================================

                string whereClause = " WHERE 1=1 ";

                if (!string.IsNullOrEmpty(financialYear))
                {
                    whereClause +=
                        " AND FinancialYear = @FinancialYear ";
                }

                if (!string.IsNullOrEmpty(businessUnit))
                {
                    whereClause +=
                        " AND Company = @BusinessUnit ";
                }

                // =========================================
                // TOTAL RISKS
                // =========================================

                string totalQuery = $@"
                    SELECT COUNT(*)
                    FROM risk_master
                    {whereClause}";

                using (MySqlCommand cmd =
                    new MySqlCommand(totalQuery, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue(
                            "@FinancialYear",
                            financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue(
                            "@BusinessUnit",
                            businessUnit);
                    }

                    model.TotalRisks =
                        Convert.ToInt32(cmd.ExecuteScalar());
                }

                // =========================================
                // PENDING RISKS
                // =========================================

                string pendingQuery = @"
                    SELECT COUNT(*)
                    FROM risk_master
                    WHERE Status = 'Pending'";

                using (MySqlCommand cmd =
                    new MySqlCommand(pendingQuery, conn))
                {
                    model.PendingApprovals =
                        Convert.ToInt32(cmd.ExecuteScalar());
                }

                // =========================================
                // APPROVED RISKS
                // =========================================

                string approvedQuery = @"
                    SELECT COUNT(*)
                    FROM risk_master
                    WHERE Status = 'Approved'";

                using (MySqlCommand cmd =
                    new MySqlCommand(approvedQuery, conn))
                {
                    model.ApprovedRisks =
                        Convert.ToInt32(cmd.ExecuteScalar());
                }

                // =========================================
                // REJECTED RISKS
                // =========================================

                string rejectedQuery = @"
                    SELECT COUNT(*)
                    FROM risk_master
                    WHERE Status = 'Rejected'";

                using (MySqlCommand cmd =
                    new MySqlCommand(rejectedQuery, conn))
                {
                    model.RejectedRisks =
                        Convert.ToInt32(cmd.ExecuteScalar());
                }

                // =========================================
                // OVERDUE RISKS
                // =========================================

                string overdueQuery = $@"
                    SELECT COUNT(*)
                    FROM risk_master
                    {whereClause}
                    AND TargetDate < CURDATE()
                    AND Status = 'In Progress'";

                using (MySqlCommand cmd =
                    new MySqlCommand(overdueQuery, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue(
                            "@FinancialYear",
                            financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue(
                            "@BusinessUnit",
                            businessUnit);
                    }

                    model.OverdueRisks =
                        Convert.ToInt32(cmd.ExecuteScalar());
                }

                // =========================================
                // RISKS BY BUSINESS UNIT
                // =========================================

                string buChartQuery = $@"
                    SELECT Company,
                           COUNT(*) AS Total
                    FROM risk_master
                    {whereClause}
                    GROUP BY Company";

                using (MySqlCommand cmd =
                    new MySqlCommand(buChartQuery, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue(
                            "@FinancialYear",
                            financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue(
                            "@BusinessUnit",
                            businessUnit);
                    }

                    using (MySqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            model.RisksByBusinessUnit.Add(
                                reader["Company"].ToString(),
                                Convert.ToInt32(reader["Total"]));
                        }
                    }
                }

                // =========================================
                // RISKS BY QUARTER
                // =========================================

                string quarterQuery = @"
    SELECT
        Quarter,
        COUNT(*) AS Total
    FROM risk_quarterly_update
    WHERE
        (@FinancialYear IS NULL
        OR FinancialYear = @FinancialYear)
    GROUP BY Quarter
    ORDER BY Quarter";

                using (MySqlCommand cmd =
    new MySqlCommand(quarterQuery, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@FinancialYear",

                        string.IsNullOrEmpty(financialYear)
                        ? DBNull.Value
                        : financialYear);

                    using (MySqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            model.RisksByQuarter.Add(
                                reader["Quarter"].ToString(),

                                Convert.ToInt32(
                                    reader["Total"]));
                        }
                    }
                }

                // =========================================
                // RISKS BY FUNCTION
                // =========================================

                string functionQuery = $@"
                    SELECT FunctionName,
                           COUNT(*) AS Total
                    FROM risk_master
                    {whereClause}
                    GROUP BY FunctionName";

                using (MySqlCommand cmd =
                    new MySqlCommand(functionQuery, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue(
                            "@FinancialYear",
                            financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue(
                            "@BusinessUnit",
                            businessUnit);
                    }

                    using (MySqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            model.RisksByFunction.Add(
                                reader["FunctionName"].ToString(),
                                Convert.ToInt32(reader["Total"]));
                        }
                    }
                }

                // =========================================
                // RECENT ACTIVITIES
                // =========================================

                string activityQuery = @"
                    SELECT
                        RiskId,
                        Status,
                        UpdatedBy,
                        UpdatedDate
                    FROM risk_status_history
                    ORDER BY UpdatedDate DESC
                    LIMIT 5";

                using (MySqlCommand cmd =
                    new MySqlCommand(activityQuery, conn))
                using (MySqlDataReader reader =
                    cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.RecentActivities.Add(
                            new ActivityModel
                            {
                                Title =
                                    reader["Status"]?.ToString(),

                                Description =
                                    "Risk ID " +
                                    reader["RiskId"]?.ToString() +
                                    " updated by " +
                                    reader["UpdatedBy"]?.ToString(),

                                CreatedAt =
                                    reader["UpdatedDate"] == DBNull.Value
                                    ? DateTime.Now
                                    : Convert.ToDateTime(
                                        reader["UpdatedDate"])
                            });
                    }
                }
            }

            ViewBag.Username = username;

            return View(model);
        }

        // =========================================
        // LINE OF ACTION PAGE
        // =========================================

        public IActionResult LineOfAction(
            string financialYear,
            string businessUnit)
        {
            var username =
                HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }

            LineOfActionViewModel model =
                new LineOfActionViewModel();

            model.FinancialYear = financialYear;
            model.BusinessUnit = businessUnit;

            string connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                conn.Open();

                // =========================================
                // DROPDOWNS
                // =========================================

                string fyQuery = @"
                    SELECT DISTINCT FinancialYear
                    FROM risk_master";

                using (MySqlCommand cmd =
                    new MySqlCommand(fyQuery, conn))
                using (MySqlDataReader reader =
                    cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.FinancialYears.Add(
                            reader["FinancialYear"].ToString());
                    }
                }

                string buQuery = @"
                    SELECT DISTINCT Company
                    FROM risk_master";

                using (MySqlCommand cmd =
                    new MySqlCommand(buQuery, conn))
                using (MySqlDataReader reader =
                    cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.BusinessUnits.Add(
                            reader["Company"].ToString());
                    }
                }

                // =========================================
                // FILTERS
                // =========================================

                string whereClause = " WHERE 1=1 ";



                if (!string.IsNullOrEmpty(financialYear))
                {
                    whereClause +=
                        " AND FinancialYear = @FinancialYear ";
                }

                if (!string.IsNullOrEmpty(businessUnit))
                {
                    whereClause +=
                        " AND Company = @BusinessUnit ";
                }

                // =========================================
                // RISK LEVELS
                // =========================================

                string riskQuery = $@"
                    SELECT RiskRating,
                           COUNT(*) AS Total
                    FROM risk_master
                    {whereClause}
                    GROUP BY RiskRating";

                using (MySqlCommand cmd =
                    new MySqlCommand(riskQuery, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue(
                            "@FinancialYear",
                            financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue(
                            "@BusinessUnit",
                            businessUnit);
                    }

                    using (MySqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            model.RiskLevels.Add(
                                reader["RiskRating"].ToString(),
                                Convert.ToInt32(reader["Total"]));
                        }
                    }
                }

                // =========================================
                // STATUS COUNTS
                // =========================================

                string statusQuery = $@"
                    SELECT Status,
                           COUNT(*) AS Total
                    FROM risk_master
                    {whereClause}
                    GROUP BY Status";

                using (MySqlCommand cmd =
                    new MySqlCommand(statusQuery, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue(
                            "@FinancialYear",
                            financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue(
                            "@BusinessUnit",
                            businessUnit);
                    }

                    using (MySqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string status =
                                reader["Status"].ToString();

                            int count =
                                Convert.ToInt32(reader["Total"]);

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

                // =========================================
                // OVERDUE
                // =========================================

                string overdueQuery = $@"
                    SELECT COUNT(*)
                    FROM risk_master
                    {whereClause}
                    AND TargetDate < CURDATE()
                    AND Status = 'In Progress'";

                using (MySqlCommand cmd =
                    new MySqlCommand(overdueQuery, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue(
                            "@FinancialYear",
                            financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue(
                            "@BusinessUnit",
                            businessUnit);
                    }

                    model.OverdueCount =
                        Convert.ToInt32(cmd.ExecuteScalar());
                }

                // =========================================
                // ACTION MONITORING
                // =========================================

                string actionQuery = $@"
    SELECT
        RiskId,
        RiskDescription,
        LineOfAction,
        RiskOwner,
        TargetDate,
        Status
    FROM risk_master
    {whereClause}
    ORDER BY TargetDate ASC
    LIMIT 10";

                using (MySqlCommand cmd =
                    new MySqlCommand(actionQuery, conn))
                {
                    if (!string.IsNullOrEmpty(financialYear))
                    {
                        cmd.Parameters.AddWithValue(
                            "@FinancialYear",
                            financialYear);
                    }

                    if (!string.IsNullOrEmpty(businessUnit))
                    {
                        cmd.Parameters.AddWithValue(
                            "@BusinessUnit",
                            businessUnit);
                    }

                    using (MySqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            model.ActionItems.Add(
                                new LineOfActionItem
                                {
                                    RiskId =
                                        Convert.ToInt32(
                                            reader["RiskId"]),

                                    RiskDescription =
                                        reader["RiskDescription"]?.ToString(),

                                    LineOfAction = 
                                        reader["LineOfAction"]?.ToString(),

                                    RiskOwner =
                                        reader["RiskOwner"]?.ToString(),

                                    Status =
                                        reader["Status"]?.ToString(),

                                    TargetDate =
                                        reader["TargetDate"] == DBNull.Value
                                        ? null
                                        : Convert.ToDateTime(
                                            reader["TargetDate"])
                                });
                        }
                    }
                }
            }

            return View(model);
        }
    }
}