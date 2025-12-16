namespace AuthApp.Services.Interfaces
{
    public interface IRoleService
    {
        bool IsAdmin(string role);
        bool IsGuest(string role);
    }
}
