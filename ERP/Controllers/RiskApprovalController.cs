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
            _connString =
                configuration.GetConnectionString("DefaultConnection");
        }

        // =========================
        // PENDING APPROVALS PAGE
        // =========================
        public async Task<IActionResult> Pending(
    string? riskId,
    string? company)
        {
            List<RiskStatusHistoryModel> list =
                new List<RiskStatusHistoryModel>();

            List<string> businessUnits =
                new List<string>();

            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            // =========================
            // LOAD BUSINESS UNITS
            // =========================

            var buCmd = new MySqlCommand(@"
        SELECT BUName
        FROM BU_Master
        WHERE Status = 'Active'
        ORDER BY BUName
    ", conn);

            using (var buReader = await buCmd.ExecuteReaderAsync())
            {
                while (await buReader.ReadAsync())
                {
                    businessUnits.Add(
                        buReader["BUName"]?.ToString() ?? "");
                }
            }

            ViewBag.BusinessUnits = businessUnits;

            // =========================
            // MAIN QUERY
            // =========================

            string query = @"

SELECT

rsh.Id,
rsh.RiskId,
rsh.Status,
rsh.Remarks,
rsh.AttachmentPath,
rsh.UpdatedBy,
rsh.UpdatedDate,
rsh.ApprovalStatus,

rm.Company,
rm.RiskDescription,
rm.LineOfAction,
rm.RiskOwner

FROM risk_status_history rsh

INNER JOIN risk_master rm
ON rsh.RiskId = rm.RiskId

WHERE rsh.ApprovalStatus = 'Pending'

";

            // FILTER BY RISK ID

            if (!string.IsNullOrEmpty(riskId))
            {
                query += " AND rsh.RiskId = @RiskId ";
            }

            // FILTER BY COMPANY

            if (!string.IsNullOrEmpty(company))
            {
                query += " AND rm.Company = @Company ";
            }

            query += " ORDER BY rsh.UpdatedDate DESC ";

            var cmd = new MySqlCommand(query, conn);

            if (!string.IsNullOrEmpty(riskId))
            {
                cmd.Parameters.AddWithValue(
                    "@RiskId",
                    riskId);
            }

            if (!string.IsNullOrEmpty(company))
            {
                cmd.Parameters.AddWithValue(
                    "@Company",
                    company);
            }

            using var reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new RiskStatusHistoryModel
                {
                    Id = Convert.ToInt32(reader["Id"]),

                    RiskId =
                        Convert.ToInt32(reader["RiskId"]),

                    Status =
                        reader["Status"]?.ToString(),

                    Remarks =
                        reader["Remarks"]?.ToString(),

                    AttachmentPath =
                        reader["AttachmentPath"]?.ToString(),

                    UpdatedBy =
                        reader["UpdatedBy"]?.ToString(),

                    ApprovalStatus =
                        reader["ApprovalStatus"]?.ToString(),

                    Company =
                        reader["Company"]?.ToString(),

                    RiskDescription =
                        reader["RiskDescription"]?.ToString(),

                    LineOfAction =
                        reader["LineOfAction"]?.ToString(),

                    RiskOwner =
                        reader["RiskOwner"]?.ToString(),

                    UpdatedDate =
                        reader["UpdatedDate"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(reader["UpdatedDate"])
                });
            }

            return View(list);
        }

        // =========================
        // APPROVE
        // =========================

        [HttpPost]
        public async Task<IActionResult> Approve(
    int id,
    string remarks)
        {
            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            // =========================
            // GET STATUS + RISK ID
            // =========================

            int riskId = 0;

            string latestStatus = "";

            var getCmd = new MySqlCommand(@"

SELECT RiskId, Status
FROM risk_status_history
WHERE Id = @Id

", conn);

            getCmd.Parameters.AddWithValue("@Id", id);

            using (var reader = await getCmd.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    riskId =
                        Convert.ToInt32(reader["RiskId"]);

                    latestStatus =
                        reader["Status"]?.ToString() ?? "";
                }
            }

            // =========================
            // UPDATE APPROVAL
            // =========================

            var cmd = new MySqlCommand(@"

UPDATE risk_status_history

SET
ApprovalStatus = 'Approved',
ApprovalRemarks = @Remarks,
ApprovedBy = 'Admin',
ApprovedDate = NOW()

WHERE Id = @Id

", conn);

            cmd.Parameters.AddWithValue(
                "@Remarks",
                remarks ?? "");

            cmd.Parameters.AddWithValue(
                "@Id",
                id);

            await cmd.ExecuteNonQueryAsync();

            // =========================
            // UPDATE MAIN RISK STATUS
            // =========================

            var riskCmd = new MySqlCommand(@"

UPDATE risk_master
SET Status = @Status
WHERE RiskId = @RiskId

", conn);

            riskCmd.Parameters.AddWithValue(
                "@Status",
                latestStatus);

            riskCmd.Parameters.AddWithValue(
                "@RiskId",
                riskId);

            await riskCmd.ExecuteNonQueryAsync();

            return RedirectToAction("Pending");
        }

        // =========================
        // REJECT
        // =========================

        [HttpPost]
        public async Task<IActionResult> Reject(
            int id,
            string remarks)
        {
            using var conn =
                new MySqlConnection(_connString);

            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"

UPDATE risk_status_history

SET

ApprovalStatus = 'Rejected',
ApprovalRemarks = @Remarks,
ApprovedBy = 'Admin',
ApprovedDate = NOW()

WHERE Id = @Id

", conn);

            cmd.Parameters.AddWithValue(
                "@Remarks",
                remarks ?? "");

            cmd.Parameters.AddWithValue(
                "@Id",
                id);

            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Pending");
        }
    }
}