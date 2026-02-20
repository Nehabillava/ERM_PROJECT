namespace ERP.Models
{
    public class LoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class UserModel
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string LoginType { get; set; }
        public string Status { get; set; }
        public int FailedAttempts { get; set; }
        public bool IsLocked { get; set; }
    }
}