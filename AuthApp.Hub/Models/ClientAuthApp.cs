namespace AuthApp.Hub.Models
{
    public class ClientAuthApp
    {
        public int Id { get; set; }
        public string ClinetId { get; set; }
        public string DisplayName { get; set; }
        public string RedirectUri { get; set; }
        public string PostLogoutRedirectUri { get; set; }
        public string Description { get; set; }
    }
}
