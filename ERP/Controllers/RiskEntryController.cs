using ERP.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using System.Collections;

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
        
// ===================== INDEX =====================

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

            // =========================
            // SESSION
            // =========================

            var role =
                HttpContext.Session.GetString("Role");

            var bu =
                HttpContext.Session.GetString("BU");

            List<RiskEntryModel> risks = new();

            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            // =========================
            // QUERY
            // =========================

            string query = @"

SELECT

rm.*,

bm.BUName AS CompanyName,

(
    SELECT COUNT(*)
    FROM risk_status_history rsh
    WHERE rsh.RiskId = rm.RiskId
    AND rsh.ApprovalStatus = 'Pending'
) AS PendingCount

FROM Risk_Master rm

LEFT JOIN BU_Master bm
ON rm.Company = bm.BUName

WHERE 1 = 1

";

            // =========================
            // BU FILTER
            // =========================

            if (role != "Admin")
            {
                query += " AND rm.Company = @BU ";
            }

            // =========================
            // ORDER
            // =========================

            query += " ORDER BY rm.RiskId DESC ";

            // =========================
            // COMMAND
            // =========================

            var cmd = new MySqlCommand(query, conn);

            // =========================
            // PARAMETER
            // =========================

            if (role != "Admin")
            {
                cmd.Parameters.AddWithValue("@BU", bu);
            }

            using var reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                risks.Add(new RiskEntryModel
                {
                    RiskId =
                        Convert.ToInt32(reader["RiskId"]),

                    FinancialYear =
                        reader["FinancialYear"]?.ToString(),

                    Company =
                        reader["CompanyName"]?.ToString(),

                    Department =
                        reader["Department"]?.ToString(),

                    FunctionName =
                        reader["FunctionName"]?.ToString(),

                    RiskCategory =
                        reader["RiskCategory"]?.ToString(),

                    RiskSubCategory =
                        reader["RiskSubCategory"]?.ToString(),

                    RiskTitle =
                        reader["RiskTitle"]?.ToString(),

                    RiskDescription =
                        reader["RiskDescription"]?.ToString(),

                    Impact =
                        reader["Impact"]?.ToString(),

                    Likelihood =
                        reader["Likelihood"]?.ToString(),

                    RiskRating =
                        reader["RiskRating"]?.ToString(),

                    MitigationPlan =
                        reader["MitigationPlan"]?.ToString(),

                    LineOfAction =
                        reader["LineOfAction"]?.ToString(),

                    RiskOwner =
                        reader["RiskOwner"]?.ToString(),

                    RiskChampion =
                        reader["RiskChampion"]?.ToString(),

                    ReviewFrequency =
                        reader["ReviewFrequency"]?.ToString(),

                    Status =
                        reader["Status"]?.ToString(),

                    PendingCount =
                        reader["PendingCount"] == DBNull.Value
                        ? 0
                        : Convert.ToInt32(reader["PendingCount"]),

                    TargetDate =
                        reader["TargetDate"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(
                            reader["TargetDate"])
                });
            }

            return View(risks);
        }



        // ===================== VIEW =====================

        public async Task<IActionResult> View(int id)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }

            var role = HttpContext.Session.GetString("Role");

            var bu = HttpContext.Session.GetString("BU");
            
            RiskEntryModel model = new();

            List<RiskQuarterlyUpdateModel> quarterlyUpdates =
                new List<RiskQuarterlyUpdateModel>();

            List<RiskStatusHistoryModel> statusHistory =
                new List<RiskStatusHistoryModel>();

            using (MySqlConnection conn =
                new MySqlConnection(_connString))
            {
                await conn.OpenAsync();

                // =========================
                // LOAD RISK
                // =========================

                var cmd = new MySqlCommand(@"
SELECT * FROM risk_master
WHERE RiskId=@RiskId
", conn);

                cmd.Parameters.AddWithValue("@RiskId", id);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        model.RiskId =
                            Convert.ToInt32(reader["RiskId"]);

                        model.FinancialYear =
                            reader["FinancialYear"]?.ToString();

                        model.Company =
                            reader["Company"]?.ToString();

                        model.Department =
                            reader["Department"]?.ToString();

                        model.FunctionName =
                            reader["FunctionName"]?.ToString();

                        model.RiskCategory =
                            reader["RiskCategory"]?.ToString();

                        model.RiskSubCategory =
                            reader["RiskSubCategory"]?.ToString();

                        model.RiskTitle =
                            reader["RiskTitle"]?.ToString();

                        model.RiskDescription =
                            reader["RiskDescription"]?.ToString();

                        model.Impact =
                            reader["Impact"]?.ToString();

                        model.Likelihood =
                            reader["Likelihood"]?.ToString();

                        model.RiskRating =
                            reader["RiskRating"]?.ToString();

                        model.MitigationPlan =
                            reader["MitigationPlan"]?.ToString();

                        model.LineOfAction =
                            reader["LineOfAction"]?.ToString();

                        model.RiskOwner =
                            reader["RiskOwner"]?.ToString();

                        model.RiskChampion =
                            reader["RiskChampion"]?.ToString();

                        model.Status =
                            reader["Status"]?.ToString();

                        if (reader["TargetDate"] != DBNull.Value)
                        {
                            model.TargetDate =
                                Convert.ToDateTime(reader["TargetDate"]);
                        }
                    }
                    
// =========================
// SECURITY CHECK
// =========================

if (role != "Admin"
    && model.Company != bu)
                    {
                        return Unauthorized();
                    }


                }

                // =========================
                // LOAD QUARTERLY UPDATES
                // =========================

                var quarterCmd = new MySqlCommand(@"
SELECT * FROM risk_quarterly_update
WHERE RiskId=@RiskId
ORDER BY Id DESC
", conn);

                quarterCmd.Parameters.AddWithValue("@RiskId", id);

                using (var quarterReader =
                    await quarterCmd.ExecuteReaderAsync())
                {
                    while (await quarterReader.ReadAsync())
                    {
                        quarterlyUpdates.Add(
                            new RiskQuarterlyUpdateModel
                            {
                                Id =
                                    Convert.ToInt32(
                                        quarterReader["Id"]),

                                RiskId =
                                    Convert.ToInt32(
                                        quarterReader["RiskId"]),

                                FinancialYear =
                                    quarterReader["FinancialYear"]
                                    ?.ToString(),

                                Quarter =
                                    quarterReader["Quarter"]
                                    ?.ToString(),

                                GrossImpact =
                                    quarterReader["GrossImpact"]
                                    ?.ToString(),

                                GrossLikelihood =
                                    quarterReader["GrossLikelihood"]
                                    ?.ToString(),

                                GrossScore =
                                    Convert.ToInt32(
                                        quarterReader["GrossScore"]),

                                GrossRating =
                                    quarterReader["GrossRating"]
                                    ?.ToString(),

                                ResidualImpact =
                                    quarterReader["ResidualImpact"]
                                    ?.ToString(),

                                ResidualLikelihood =
                                    quarterReader["ResidualLikelihood"]
                                    ?.ToString(),

                                ResidualScore =
                                    Convert.ToInt32(
                                        quarterReader["ResidualScore"]),

                                ResidualRating =
                                    quarterReader["ResidualRating"]
                                    ?.ToString()
                            });
                    }
                }

                // =========================
                // LOAD STATUS HISTORY
                // =========================

                var statusCmd = new MySqlCommand(@"
SELECT * FROM risk_status_history
WHERE RiskId=@RiskId
ORDER BY
CASE
    WHEN ApprovalStatus IN ('Approved','Rejected')
    THEN ApprovedDate
    ELSE UpdatedDate
END DESC
", conn);

                statusCmd.Parameters.AddWithValue("@RiskId", id);

                using (var statusReader =
                    await statusCmd.ExecuteReaderAsync())
                {
                    while (await statusReader.ReadAsync())
                    {
                        statusHistory.Add(
                            new RiskStatusHistoryModel
                            {
                                Id =
                                    Convert.ToInt32(
                                        statusReader["Id"]),

                                RiskId =
                                    Convert.ToInt32(
                                        statusReader["RiskId"]),

                                Status =
                                    statusReader["Status"]
                                    ?.ToString(),

                                Remarks =
                                    statusReader["Remarks"]
                                    ?.ToString(),

                                AttachmentPath =
                                    statusReader["AttachmentPath"]
                                    ?.ToString(),

                                UpdatedBy =
                                    statusReader["UpdatedBy"]
                                    ?.ToString(),

                                UpdatedDate =
                                    statusReader["UpdatedDate"] == DBNull.Value
                                    ? null
                                    : Convert.ToDateTime(
                                        statusReader["UpdatedDate"]),

                                ApprovalStatus =
                                    statusReader["ApprovalStatus"]
                                    ?.ToString(),

                                ApprovalRemarks =
                                    statusReader["ApprovalRemarks"]
                                    ?.ToString(),

                                ApprovedBy =
                                    statusReader["ApprovedBy"]
                                    ?.ToString(),

                                ApprovedDate =
                                    statusReader["ApprovedDate"] == DBNull.Value
                                    ? null
                                    : Convert.ToDateTime(
                                        statusReader["ApprovedDate"])
                            });
                    }
                }
            }

            ViewBag.QuarterlyUpdates =
                quarterlyUpdates;

            ViewBag.StatusHistory =
                statusHistory;

            return View(model);
        }

        // ===================== CREATE =====================
        public async Task<IActionResult> Create()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin"
    && role != "RiskChampion")
            {
                return RedirectToAction("Index");
            }
            
            
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }

            var companies = new List<dynamic>();
            List<string> categories = new();

            List<string> owners = new();
            List<string> champions = new();

            using var conn = new MySqlConnection(_connString);

            await conn.OpenAsync();

            // =========================
            // LOAD COMPANIES
            // =========================


            // =========================
            // LOAD COMPANIES
            // =========================

            if (role == "Admin")
            {
                var cmd = new MySqlCommand(@"
        SELECT BUName
        FROM BU_Master
        WHERE Status='Active'
    ", conn);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        companies.Add(
                            reader["BUName"]?.ToString() ?? ""
                        );
                    }
                }
            }
            else
            {
                companies.Add(
                    HttpContext.Session.GetString("BU") ?? ""
                );
            }

            // =========================
            // LOAD CATEGORIES
            // =========================

            var cmd2 = new MySqlCommand(
                "SELECT RiskCatName FROM riskcategory_master WHERE Status='Active'",
                conn);

            using (var reader2 = await cmd2.ExecuteReaderAsync())
            {
                while (await reader2.ReadAsync())
                {
                    categories.Add(
                        reader2["RiskCatName"].ToString());
                }
            }

            // =========================
            // LOAD RISK OWNERS
            // =========================

            var ownerCmd = new MySqlCommand(@"
    SELECT um.FullName
    FROM UserPermission up
    INNER JOIN User_Master um
        ON up.UserId = um.UserId
    WHERE up.Role = 'O'
    AND um.Status = 'Active'
    ", conn);

            using (var ownerReader =
                await ownerCmd.ExecuteReaderAsync())
            {
                while (await ownerReader.ReadAsync())
                {
                    owners.Add(
                        ownerReader["FullName"].ToString());
                }
            }

            // =========================
            // LOAD RISK CHAMPIONS
            // =========================

            var championCmd = new MySqlCommand(@"
    SELECT um.FullName
    FROM UserPermission up
    INNER JOIN User_Master um
        ON up.UserId = um.UserId
    WHERE up.Role = 'C'
    AND um.Status = 'Active'
    ", conn);

            using (var championReader =
                await championCmd.ExecuteReaderAsync())
            {
                while (await championReader.ReadAsync())
                {
                    champions.Add(
                        championReader["FullName"].ToString());
                }
            }

            // =========================
            // SEND TO VIEW
            // =========================

            ViewBag.Companies = companies;

            ViewBag.Categories = categories;

            ViewBag.Owners = owners;

            ViewBag.Champions = champions;

            return View();
        }

        // ===================== SAVE =====================
        [HttpPost]
        public async Task<IActionResult> Save(RiskEntryModel model)
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin"
    && role != "RiskChampion")
            {
                return RedirectToAction("Index");
            }

            var bu = HttpContext.Session.GetString("BU");

            if (role == "RiskChampion"
                && model.Company != bu)
            {
                return Unauthorized();
            }
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"
INSERT INTO Risk_Master
(
    FinancialYear,
    Company,
    Department,
    FunctionName,
    RiskCategory,
    RiskSubCategory,
    RiskTitle,
    RiskDescription,
    Impact,
    Likelihood,
    RiskRating,
    MitigationPlan,
    LineOfAction,
    RiskOwner,
    RiskChampion,
    TargetDate,
    ReviewFrequency,
    Status
)
VALUES
(
    @FinancialYear,
    @Company,
    @Department,
    @FunctionName,
    @RiskCategory,
    @RiskSubCategory,
    @RiskTitle,
    @RiskDescription,
    @Impact,
    @Likelihood,
    @RiskRating,
    @MitigationPlan,
    @LineOfAction,
    @RiskOwner,
    @RiskChampion,
    @TargetDate,
    @ReviewFrequency,
    @Status
)", conn);
            cmd.Parameters.AddWithValue("@FinancialYear", model.FinancialYear ?? "");
            cmd.Parameters.AddWithValue("@Company", model.Company ?? "");
            cmd.Parameters.AddWithValue("@Department", model.Department ?? "");
            cmd.Parameters.AddWithValue("@FunctionName", model.FunctionName ?? "");
            cmd.Parameters.AddWithValue("@RiskCategory", model.RiskCategory ?? "");
            cmd.Parameters.AddWithValue("@RiskSubCategory", model.RiskSubCategory ?? "");
            cmd.Parameters.AddWithValue("@RiskTitle", model.RiskTitle ?? "");
            cmd.Parameters.AddWithValue("@RiskDescription", model.RiskDescription ?? "");
            cmd.Parameters.AddWithValue("@Impact", model.Impact ?? "");
            cmd.Parameters.AddWithValue("@Likelihood", model.Likelihood ?? "");
            cmd.Parameters.AddWithValue("@RiskRating", model.RiskRating ?? "");
            cmd.Parameters.AddWithValue("@MitigationPlan", model.MitigationPlan ?? "");
            cmd.Parameters.AddWithValue("@LineOfAction", model.LineOfAction ?? "");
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

            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin"
    && role != "RiskChampion")
            {
                return RedirectToAction("Index");
            }
            var risk = await GetRiskById(id);

            var bu = HttpContext.Session.GetString("BU");

            if (role != "Admin"
                && risk.Company != bu)
            {
                return Unauthorized();
            }

            List<string> companies = new();

    List<string> owners = new List<string>();

            List<string> champions = new List<string>();

            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            // =========================
            // LOAD BUSINESS UNITS
            // =========================

            // =========================
            // LOAD BUSINESS UNITS
            // =========================

            if (role == "Admin")
            {
                var companyCmd = new MySqlCommand(@"
        SELECT BUName
        FROM BU_Master
        WHERE Status='Active'
    ", conn);

                using (var reader =
                    await companyCmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        companies.Add(
                            reader["BUName"]?.ToString() ?? ""
                        );
                    }
                }
            }
            else
            {
                companies.Add(
                    HttpContext.Session.GetString("BU") ?? ""
                );
            }

            
            // =========================
            // LOAD OWNERS
            // =========================

            var ownerCmd = new MySqlCommand(@"
    SELECT um.FullName
    FROM UserPermission up
    INNER JOIN User_Master um
        ON up.UserId = um.UserId
    WHERE up.Role = 'O'
    AND um.Status = 'Active'
    ", conn);

            using (var ownerReader =
                await ownerCmd.ExecuteReaderAsync())
            {
                while (await ownerReader.ReadAsync())
                {
                    owners.Add(
                        ownerReader["FullName"].ToString() ?? "");
                }
            }

            // =========================
            // LOAD CHAMPIONS
            // =========================

            var championCmd = new MySqlCommand(@"
    SELECT um.FullName
    FROM UserPermission up
    INNER JOIN User_Master um
        ON up.UserId = um.UserId
    WHERE up.Role = 'C'
    AND um.Status = 'Active'
    ", conn);

            using (var championReader =
                await championCmd.ExecuteReaderAsync())
            {
                while (await championReader.ReadAsync())
                {
                    champions.Add(
                        championReader["FullName"].ToString() ?? "");
                }
            }

            ViewBag.Companies = companies;

            ViewBag.Owners = owners;

            ViewBag.Champions = champions;

            return View(risk);
        }


        // ===================== EDIT (POST) =====================

        [HttpPost]
        public async Task<IActionResult> Edit(RiskEntryModel model)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin"
    && role != "RiskChampion")
            {
                return RedirectToAction("Index");
            }

            var bu = HttpContext.Session.GetString("BU");

            var existingRisk = await GetRiskById(model.RiskId);
            if (role == "RiskChampion"
    && model.Company != bu)
            {
                return Unauthorized();
            }

            if (role != "Admin"
                && existingRisk.Company != bu)
            {
                return Unauthorized();
            }
            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"

    UPDATE Risk_Master SET

    FinancialYear = @FinancialYear,

    Company = @Company,

    Department = @Department,

    FunctionName = @FunctionName,

    RiskCategory = @RiskCategory,

    RiskSubCategory = @RiskSubCategory,

    RiskTitle = @RiskTitle,

    RiskDescription = @RiskDescription,

    Impact = @Impact,

    Likelihood = @Likelihood,

    RiskRating = @RiskRating,

    MitigationPlan = @MitigationPlan,

    LineOfAction = @LineOfAction,

    RiskOwner = @RiskOwner,

    RiskChampion = @RiskChampion,

    TargetDate = @TargetDate,

    ReviewFrequency = @ReviewFrequency,

    Status = @Status

    WHERE RiskId = @RiskId

    ", conn);

            cmd.Parameters.AddWithValue(
                "@FinancialYear",
                model.FinancialYear ?? "");

            cmd.Parameters.AddWithValue(
                "@Company",
                model.Company ?? "");

            cmd.Parameters.AddWithValue(
                "@Department",
                model.Department ?? "");

            cmd.Parameters.AddWithValue(
                "@FunctionName",
                model.FunctionName ?? "");

            cmd.Parameters.AddWithValue(
                "@RiskCategory",
                model.RiskCategory ?? "");

            cmd.Parameters.AddWithValue(
                "@RiskSubCategory",
                model.RiskSubCategory ?? "");

            cmd.Parameters.AddWithValue(
                "@RiskTitle",
                model.RiskTitle ?? "");

            cmd.Parameters.AddWithValue(
                "@RiskDescription",
                model.RiskDescription ?? "");

            cmd.Parameters.AddWithValue(
                "@Impact",
                model.Impact ?? "");

            cmd.Parameters.AddWithValue(
                "@Likelihood",
                model.Likelihood ?? "");

            cmd.Parameters.AddWithValue(
                "@RiskRating",
                model.RiskRating ?? "");

            cmd.Parameters.AddWithValue(
                "@MitigationPlan",
                model.MitigationPlan ?? "");

            cmd.Parameters.AddWithValue(
                "@LineOfAction",
                model.LineOfAction ?? "");

            cmd.Parameters.AddWithValue(
                "@RiskOwner",
                model.RiskOwner ?? "");

            cmd.Parameters.AddWithValue(
                "@RiskChampion",
                model.RiskChampion ?? "");

            cmd.Parameters.AddWithValue(
                "@TargetDate",
                model.TargetDate);

            cmd.Parameters.AddWithValue(
                "@ReviewFrequency",
                model.ReviewFrequency ?? "");

            cmd.Parameters.AddWithValue(
                "@Status",
                model.Status ?? "Not Started");

            cmd.Parameters.AddWithValue(
                "@RiskId",
                model.RiskId);

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }


        // ===================== UPDATE STATUS =====================
        public async Task<IActionResult> UpdateStatus(int id)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin"
    && role != "RiskChampion"
    && role != "RiskOwner")
            {
                return RedirectToAction("Index");
            }

            var bu = HttpContext.Session.GetString("BU");

            
            var risk = await GetRiskById(id);

            if (role != "Admin"
                && risk.Company != bu)
            {
                return Unauthorized();
            }

            List<RiskStatusHistoryModel> history = new();

            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"
        SELECT * 
        FROM Risk_Status_History
        WHERE RiskId=@id
        ORDER BY
        CASE
            WHEN ApprovalStatus IN ('Approved','Rejected')
            THEN ApprovedDate
            ELSE UpdatedDate
        END DESC", conn);

            cmd.Parameters.AddWithValue("@id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                history.Add(new RiskStatusHistoryModel
                {
                    Id = Convert.ToInt32(reader["Id"]),

                    RiskId = Convert.ToInt32(reader["RiskId"]),

                    Status = reader["Status"]?.ToString(),

                    Remarks = reader["Remarks"]?.ToString(),

                    AttachmentPath =
                        reader["AttachmentPath"]?.ToString(),

                    UpdatedBy =
                        reader["UpdatedBy"]?.ToString(),

                    UpdatedDate =
                        reader["UpdatedDate"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(reader["UpdatedDate"]),

                    ApprovalStatus =
                        reader["ApprovalStatus"]?.ToString(),

                    ApprovalRemarks =
                        reader["ApprovalRemarks"]?.ToString(),

                    ApprovedBy =
                        reader["ApprovedBy"]?.ToString(),

                    ApprovedDate =
                        reader["ApprovedDate"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(reader["ApprovedDate"])
                });
            }

            ViewBag.History = history;

            return View(risk);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(
    int RiskId,
    string status,
    string remarks,
    IFormFile? attachment)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin"
    && role != "RiskChampion"
    && role != "RiskOfficer")
            {
                return RedirectToAction("Index");
            }

            var bu = HttpContext.Session.GetString("BU");

            var existingRisk = await GetRiskById(RiskId);

            if (role != "Admin"
                && existingRisk.Company != bu)
            {
                return Unauthorized();
            }
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            string? filePath = null;

            // FILE UPLOAD
            if (attachment != null && attachment.Length > 0)
            {
                var uploadsFolder =
                    Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot/uploads");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var fileName =
                    Guid.NewGuid() + Path.GetExtension(attachment.FileName);

                var fullPath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await attachment.CopyToAsync(stream);
                }

                filePath = "/uploads/" + fileName;
            }

            // INSERT HISTORY
            var insertCmd = new MySqlCommand(@"

INSERT INTO Risk_Status_History
(
    RiskId,
    Status,
    Remarks,
    AttachmentPath,
    UpdatedBy,
    UpdatedDate,

    ApprovalStatus,
    ApprovalRemarks,
    ApprovedBy,
    ApprovedDate
)

VALUES
(
    @RiskId,
    @Status,
    @Remarks,
    @AttachmentPath,
    @UpdatedBy,
    NOW(),

    'Pending',
    '',
    '',
    NULL
)

", conn);

            insertCmd.Parameters.AddWithValue(
                "@RiskId",
                RiskId);

            insertCmd.Parameters.AddWithValue(
                "@Status",
                status);

            insertCmd.Parameters.AddWithValue(
                "@Remarks",
                remarks ?? "");

            insertCmd.Parameters.AddWithValue(
                "@AttachmentPath",
                filePath ?? "");

            insertCmd.Parameters.AddWithValue(
                "@UpdatedBy",
                HttpContext.Session.GetString("Username")
                ?? "Admin");

            await insertCmd.ExecuteNonQueryAsync();

            return RedirectToAction("UpdateStatus", new { id = RiskId });
        }

        // ===================== QUARTERLY UPDATE =====================
        // ===================== QUARTERLY UPDATE =====================

        public async Task<IActionResult> QuarterlyUpdate(int id)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }
            var role = HttpContext.Session.GetString("Role");

if (role != "Admin" && role != "RiskChampion")
{
    return RedirectToAction("Index");
}
            var risk = await GetRiskById(id);
            var bu = HttpContext.Session.GetString("BU");

            if (role != "Admin"
                && risk.Company != bu)
            {
                return Unauthorized();
            }

            List<RiskQuarterlyUpdateModel> history = new();

            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"

    SELECT *
    FROM Risk_Quarterly_Update
    WHERE RiskId = @id
    ORDER BY Id DESC

    ", conn);

            cmd.Parameters.AddWithValue("@id", id);

            using var reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                history.Add(new RiskQuarterlyUpdateModel
                {
                    Id =
                        Convert.ToInt32(reader["Id"]),

                    RiskId =
                        Convert.ToInt32(reader["RiskId"]),

                    FinancialYear =
                        reader["FinancialYear"]?.ToString(),

                    Quarter =
                        reader["Quarter"]?.ToString(),

                    // =========================
                    // GROSS
                    // =========================

                    GrossImpact =
                        reader["GrossImpact"]?.ToString(),

                    GrossLikelihood =
                        reader["GrossLikelihood"]?.ToString(),

                    GrossScore =
                        Convert.ToInt32(reader["GrossScore"]),

                    GrossRating =
                        reader["GrossRating"]?.ToString(),

                    // =========================
                    // RESIDUAL
                    // =========================

                    ResidualImpact =
                        reader["ResidualImpact"]?.ToString(),

                    ResidualLikelihood =
                        reader["ResidualLikelihood"]?.ToString(),

                    ResidualScore =
                        Convert.ToInt32(reader["ResidualScore"]),

                    ResidualRating =
                        reader["ResidualRating"]?.ToString(),

                    // =========================
                    // AUDIT
                    // =========================

                    CreatedBy =
                        reader["CreatedBy"]?.ToString(),

                    CreatedOn =
                        reader["CreatedOn"] == DBNull.Value
                        ? DateTime.Now
                        : Convert.ToDateTime(
                            reader["CreatedOn"])
                });
            }

            ViewBag.History = history;

            return View(risk);
        }

        [HttpPost]
        public async Task<IActionResult> QuarterlyUpdate(
    RiskQuarterlyUpdateModel model)

        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin" && role != "RiskChampion")
            {
                return RedirectToAction("Index");
            }

            var bu = HttpContext.Session.GetString("BU");

            var existingRisk = await GetRiskById(model.RiskId);

            if (role != "Admin"
                && existingRisk.Company != bu)
            {
                return Unauthorized();
            }
            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"

INSERT INTO risk_quarterly_update
(
    RiskId,
    FinancialYear,
    Quarter,

    GrossImpact,
    GrossLikelihood,
    GrossScore,
    GrossRating,

    ResidualImpact,
    ResidualLikelihood,
    ResidualScore,
    ResidualRating,

    CreatedBy,
    CreatedOn
)

VALUES
(
    @RiskId,
    @FinancialYear,
    @Quarter,

    @GrossImpact,
    @GrossLikelihood,
    @GrossScore,
    @GrossRating,

    @ResidualImpact,
    @ResidualLikelihood,
    @ResidualScore,
    @ResidualRating,

    @CreatedBy,
    NOW()
)

", conn);

            cmd.Parameters.AddWithValue(
                "@RiskId",
                model.RiskId);

            cmd.Parameters.AddWithValue(
                "@FinancialYear",
                model.FinancialYear ?? "");

            cmd.Parameters.AddWithValue(
                "@Quarter",
                model.Quarter ?? "");

            cmd.Parameters.AddWithValue(
                "@GrossImpact",
                model.GrossImpact ?? "");

            cmd.Parameters.AddWithValue(
                "@GrossLikelihood",
                model.GrossLikelihood ?? "");

            cmd.Parameters.AddWithValue(
                "@GrossScore",
                model.GrossScore);

            cmd.Parameters.AddWithValue(
                "@GrossRating",
                model.GrossRating ?? "");

            cmd.Parameters.AddWithValue(
                "@ResidualImpact",
                model.ResidualImpact ?? "");

            cmd.Parameters.AddWithValue(
                "@ResidualLikelihood",
                model.ResidualLikelihood ?? "");

            cmd.Parameters.AddWithValue(
                "@ResidualScore",
                model.ResidualScore);

            cmd.Parameters.AddWithValue(
                "@ResidualRating",
                model.ResidualRating ?? "");

            cmd.Parameters.AddWithValue(
    "@CreatedBy",
    HttpContext.Session.GetString("Username")
    ?? "System");

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction(
                "QuarterlyUpdate",
                new { id = model.RiskId });
        }

        // ===================== DELETE =====================
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin"
    && role != "RiskChampion")
            {
                return RedirectToAction("Index");
            }
            using var conn = new MySqlConnection(_connString);

            await conn.OpenAsync();

            var risk = await GetRiskById(id);

            var bu = HttpContext.Session.GetString("BU");

            if (role != "Admin"
                && risk.Company != bu)
            {
                return Unauthorized();
            }
            // =========================
            // DELETE QUARTERLY HISTORY
            // =========================

            var quarterlyCmd = new MySqlCommand(@"
    DELETE FROM Risk_Quarterly_Update
    WHERE RiskId = @id
    ", conn);

            quarterlyCmd.Parameters.AddWithValue("@id", id);

            await quarterlyCmd.ExecuteNonQueryAsync();

            // =========================
            // DELETE STATUS HISTORY
            // =========================

            var historyCmd = new MySqlCommand(@"
    DELETE FROM Risk_Status_History
    WHERE RiskId = @id
    ", conn);

            historyCmd.Parameters.AddWithValue("@id", id);

            await historyCmd.ExecuteNonQueryAsync();

            // =========================
            // DELETE MAIN RISK
            // =========================

            var riskCmd = new MySqlCommand(@"
    DELETE FROM Risk_Master
    WHERE RiskId = @id
    ", conn);

            riskCmd.Parameters.AddWithValue("@id", id);

            await riskCmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }



        [HttpGet]
        public async Task<JsonResult> GetUsersByCompany(string company)
        {
            List<string> owners = new();

            List<string> champions = new();

            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            // =========================
            // OWNERS
            // =========================

            var ownerCmd = new MySqlCommand(@"

SELECT DISTINCT um.FullName

FROM UserPermission up

INNER JOIN User_Master um
    ON up.UserId = um.UserId

INNER JOIN BU_Master b
    ON up.BUId = b.BUId

WHERE up.Role = 'O'
AND b.BUName = @Company
AND um.Status = 'Active'

", conn);

            ownerCmd.Parameters.AddWithValue(
                "@Company",
                company);

            using (var reader =
                await ownerCmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    owners.Add(
                        reader["FullName"]?.ToString() ?? "");
                }
            }

            // =========================
            // CHAMPIONS
            // =========================

            var championCmd = new MySqlCommand(@"

SELECT DISTINCT um.FullName

FROM UserPermission up

INNER JOIN User_Master um
    ON up.UserId = um.UserId

INNER JOIN BU_Master b
    ON up.BUId = b.BUId

WHERE up.Role = 'C'
AND b.BUName = @Company
AND um.Status = 'Active'

", conn);

            championCmd.Parameters.AddWithValue(
                "@Company",
                company);

            using (var reader =
                await championCmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    champions.Add(
                        reader["FullName"]?.ToString() ?? "");
                }
            }

            return Json(new
            {
                owners,
                champions
            });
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

                    FinancialYear =
        reader["FinancialYear"]?.ToString(),

                    Company =
        reader["Company"]?.ToString(),

                    Department =
        reader["Department"]?.ToString(),

                    FunctionName =
        reader["FunctionName"]?.ToString(),

                    RiskCategory =
        reader["RiskCategory"]?.ToString(),

                    RiskSubCategory =
        reader["RiskSubCategory"]?.ToString(),

                    RiskTitle =
        reader["RiskTitle"]?.ToString(),

                    RiskDescription =
        reader["RiskDescription"]?.ToString(),

                    Impact =
        reader["Impact"]?.ToString(),

                    Likelihood =
        reader["Likelihood"]?.ToString(),

                    RiskRating =
        reader["RiskRating"]?.ToString(),

                    MitigationPlan =
        reader["MitigationPlan"]?.ToString(),

                    LineOfAction =
        reader["LineOfAction"]?.ToString(),

                    RiskOwner =
        reader["RiskOwner"]?.ToString(),

                    RiskChampion =
        reader["RiskChampion"]?.ToString(),

                    ReviewFrequency =
        reader["ReviewFrequency"]?.ToString(),

                    Status =
        reader["Status"]?.ToString(),

                    TargetDate = reader["TargetDate"] == DBNull.Value
        ? null
        : Convert.ToDateTime(reader["TargetDate"])
                };
            }

            return new RiskEntryModel();
        }
    }
    }