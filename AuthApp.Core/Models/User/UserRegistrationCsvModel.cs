namespace AuthApp.Core.Models.User
{
    public class UserRegistrationCsvModel
    {
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string RoleId { get; set; }
        public string UserAppId { get; set; }  // e.g., "1,2"
        public string UserAppGroupId { get; set; } // e.g., "4,5"
        public bool TwoFactorEnabled { get; set; }
    }
}
