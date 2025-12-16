using System.ComponentModel;

namespace AuthApp.Core.Consts
{
    public enum EmailType
    {
        [Description("Invitation")]
        Invitation = 1,
        [Description("Reset Password")]
        ResetPassword = 2,
    }
}
