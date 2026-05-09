namespace ERP.Models
{
    public class RiskEntryModel
    {
        public int RiskId { get; set; }

        public string? FinancialYear { get; set; }

        public string? Company { get; set; }

        public string? Department { get; set; }

        public string? FunctionName { get; set; }

        public string? RiskCategory { get; set; }

        public string? RiskSubCategory { get; set; }

        public string? RiskTitle { get; set; }

        public string? RiskDescription { get; set; }

        public string? Impact { get; set; }

        public string? Likelihood { get; set; }

        public string? RiskRating { get; set; }

        public string? MitigationPlan { get; set; }

        public string? LineOfAction { get; set; }

        public string? RiskOwner { get; set; }

        public string? RiskChampion { get; set; }

        public DateTime? TargetDate { get; set; }

        public string? ReviewFrequency { get; set; }

        public string? Status { get; set; }

        public string? PendingStatus { get; set; }

        public string? PendingApprovalState { get; set; }

        public int PendingCount { get; set; }
    }
}