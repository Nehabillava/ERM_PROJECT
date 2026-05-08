namespace ERP.Models
{
    public class UserPermissionModel
    {
        public int PermissionId { get; set; }

        public int UserId { get; set; }

        public string? Username { get; set; }
        
        public string? FullName { get; set; }

        public string? BUId { get; set; }

        public string? BUName { get; set; }

        public string? Role { get; set; }
    }
}