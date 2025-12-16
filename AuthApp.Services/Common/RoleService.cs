using AuthApp.Core.Consts;
using AuthApp.Core.Exstensions;
using AuthApp.Services.Interfaces;

namespace AuthApp.Services.Common
{
    public class RoleService : IRoleService
    {
        public bool IsAdmin(string role)
        {
            return role == RoleTypes.Admin.GetEnumDescriptionAttribute();
        }

        public bool IsGuest(string role)
        {
            return role == RoleTypes.Guest.GetEnumDescriptionAttribute();
        }
    }
}
