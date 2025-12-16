using System.ComponentModel;

namespace AuthApp.Core.Consts
{
    public enum RoleTypePriority
    {
        [Description("Super Admin")]
        SuperAdmin = 1,
        [Description("Admin")]
        Admin = 4,
        [Description("Guest")]
        Guest = 16,
    }
}
