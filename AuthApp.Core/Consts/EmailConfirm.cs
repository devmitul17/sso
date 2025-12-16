using System.ComponentModel;

namespace AuthApp.Core.Consts{
    public enum EmailConfirm
    {
        [Description("Confirmed")]
        Confirmed = 0,

        [Description("Not Confirmed")]
        NotConfirmed = 1,

        [Description("All")]
        All = 2
    }
}