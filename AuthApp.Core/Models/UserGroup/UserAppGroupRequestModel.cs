using AuthApp.Core.Consts;
using System.ComponentModel;

namespace AuthApp.Core.Models.UserGroup
{
    public class UserAppGroupRequestModel
    {
        public int Id { get; set; }
        public int UserAppId { get; set; }  
        public string Name { get; set; }
        public string Description { get; set; }
        public RecordStatus RecordStatus { get; set; }
    }
}
