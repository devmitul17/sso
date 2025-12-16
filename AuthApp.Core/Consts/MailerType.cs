using System.ComponentModel;

namespace AuthApp.Core.Consts
{
    public enum MailerType
    {
        [Description("Smtp")]
        Smtp = 0,
        [Description("ThirdParty")]
        ThirdParty = 1,
    }
}
