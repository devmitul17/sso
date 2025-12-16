using AuthApp.Core.Consts;

namespace AuthApp.Core.Utilities.Auth
{
    public interface IUserContextAccessor
    {
        public string? UserId { get; }
        public bool? IsAuthorizedUser { get; }
        public  RoleTypes? UserRole { get; }
        //public int? Priority { get; }
    }
}
