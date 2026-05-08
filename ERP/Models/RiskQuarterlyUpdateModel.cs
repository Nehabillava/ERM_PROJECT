namespace ERP.Models
{
    public class RiskQuarterlyUpdateModel
    {
        public int Id { get; set; }
        public int RiskId { get; set; }
        public string? Quarter { get; set; }
        public int Progress { get; set; }
        public string? Comments { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}