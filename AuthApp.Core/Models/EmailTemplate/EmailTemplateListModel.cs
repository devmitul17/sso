using AuthApp.Api.Models.EmailTemplate;
using System.Collections.Generic;


namespace AuthApp.Core.Models.EmailTemplate
{
    public class EmailTemplateListModel
    {
        public IEnumerable<EmailTemplateRequestModel> EmailTemplateRecords { get; set; }
        public int TotalRecords { get; set; }
    }
}
