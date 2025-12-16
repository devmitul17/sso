using AuthApp.Core.Consts;

namespace AuthApp.Api.Models.EmailTemplate
{
    public class EmailTemplateRequestModel
    {
        public int Id { get; set; }
        public int Type { get; set; }
        public string Body { get; set; }
        public string Subject { get; set; }
        public RecordStatus RecordStatus{ get; set; }
    }
}
