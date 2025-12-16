using System.ComponentModel;

namespace AuthApp.Core.Consts
{
    public enum RoleTypes
    {
        [Description("Super Admin")]
        SuperAdmin = 1,
        [Description("Admin")]
        Admin = 2,
        [Description("User")]
        User = 3,
        [Description("Guest")]
        Guest = 4,
    }
}
