namespace ERP.Models
{
    public class UserMasterModel
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? Role { get; set; }
        public string? Status { get; set; }
        public string? Password { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? AdminFlag { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}