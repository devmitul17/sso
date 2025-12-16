namespace AuthApp.Hub.Models
{
    public class HubViewModel
    {
        public IEnumerable<ClientAuthApp> AllApps { get; set; } = new List<ClientAuthApp>();
        public IEnumerable<string> AssignedApps { get; set; } = new List<string>();
        public string ReturnUrl { get; set; } = "";
    }
}
