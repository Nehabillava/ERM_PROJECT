namespace ERP.Models
{
    public class DashboardViewModel
    {
        // Filters

        public string? FinancialYear { get; set; }
        public string? BusinessUnit { get; set; }
        public string? FunctionName { get; set; }

        // Dropdowns

        public List<string> FinancialYears { get; set; } = new();
        public List<string> BusinessUnits { get; set; } = new();
        public List<string> Functions { get; set; } = new();

        // KPI Cards

        public int TotalRisks { get; set; }
        public int PendingApprovals { get; set; }
        public int ApprovedRisks { get; set; }
        public int RejectedRisks { get; set; }
        public int OverdueRisks { get; set; }

        // Charts

        public Dictionary<string, int> RisksByBusinessUnit { get; set; } = new();
        public Dictionary<string, int> RisksByQuarter { get; set; } = new();
        public Dictionary<string, int> RisksByFunction { get; set; } = new();


        //Activities

        public List<ActivityModel> RecentActivities { get; set; } = new();

    }
}