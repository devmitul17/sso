using AuthApp.Core.Consts;
using AuthApp.Core.Models.General;
using System.ComponentModel;

namespace AuthApp.Core.Models.EmailTemplate;
public class EmailTemplateFilterModel
{
    [DefaultValue("")]
    public string SearchString { get; set; } = "";
    [DefaultValue(null)]
    public RecordStatus? Status { get; set; } = null;
    public PaginationModel Pagination { get; set; }
}
