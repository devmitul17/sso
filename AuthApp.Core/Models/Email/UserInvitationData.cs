namespace AuthApp.Core.Models.Email
{
    public class UserInvitationData
    {
        public string Email { get; set; }
        public string UserName { get; set; }
        public string InviterName { get; set; }
        public string InvitationLink { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}
