using AuthApp.Core.Consts;
using AuthApp.Core.Models.General;
using System.Collections.Generic;
using System.ComponentModel;

namespace AuthApp.Core.Models.User;
public class UserDetailFilterModel
{
    [DefaultValue("")]
    public string SearchString { get; set; } = "";
    [DefaultValue(EmailConfirm.All)]
    public EmailConfirm EmailConfirm { get; set; }  = EmailConfirm.All;
    [DefaultValue(null)]
    public RecordStatus? Status { get; set; } = null;
    public PaginationModel Pagination { get; set; }
}
