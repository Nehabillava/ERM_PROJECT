namespace ERP.Models
{
    public class RiskQuarterlyUpdateModel
    {
        public int Id { get; set; }

        public int RiskId { get; set; }

        public string? FinancialYear { get; set; }

        public string? Quarter { get; set; }

        public string? GrossImpact { get; set; }

        public string? GrossLikelihood { get; set; }

        public int GrossScore { get; set; }

        public string? GrossRating { get; set; }

        public string? ResidualImpact { get; set; }

        public string? ResidualLikelihood { get; set; }

        public int ResidualScore { get; set; }

        public string? ResidualRating { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}