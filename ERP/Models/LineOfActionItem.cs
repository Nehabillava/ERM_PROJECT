namespace ERP.Models
{
    public class LineOfActionItem
    {
        public int RiskId { get; set; }

        public string? RiskDescription { get; set; }

        public string? LineOfAction { get; set; }

        public string? RiskOwner { get; set; }

        public DateTime? TargetDate { get; set; }

        public string? Status { get; set; }
    }
}