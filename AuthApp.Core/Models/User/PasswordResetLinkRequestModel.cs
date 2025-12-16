namespace AuthApp.Core.Models.User
{
    public class PasswordResetLinkRequestModel
    {
        public string Email { get; set; }
        public string ReturnUrl { get; set; }
    }
}
