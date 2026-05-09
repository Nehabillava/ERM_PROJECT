namespace ERP.Models
{
    public class RiskStatusHistoryModel
    {
        public int Id { get; set; }

        public int RiskId { get; set; }

        public string? Status { get; set; }

        public string? Remarks { get; set; }

        public string? AttachmentPath { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? ApprovalStatus { get; set; }

        public string? ApprovalRemarks { get; set; }

        public string? ApprovedBy { get; set; }

        public DateTime? ApprovedDate { get; set; }

        /* FROM RISK MASTER */

        public string? Company { get; set; }

        public string? RiskDescription { get; set; }

        public string? LineOfAction { get; set; }

        public string? RiskOwner { get; set; }
    }
}