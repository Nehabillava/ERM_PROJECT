namespace ERP.Models
{
    public class LineOfActionViewModel
    {
        // Filters

        public string? FinancialYear { get; set; }
        public string? BusinessUnit { get; set; }

        // Dropdowns

        public List<string> FinancialYears { get; set; } = new();
        public List<string> BusinessUnits { get; set; } = new();

        // Risk Levels

        public Dictionary<string, int> RiskLevels { get; set; } = new();

        // Status Counts

        public int OverdueCount { get; set; }
        public int NotStartedCount { get; set; }
        public int InProgressCount { get; set; }
        public int CompletedCount { get; set; }

        public List<LineOfActionItem> ActionItems { get; set; } = new();
    }
}