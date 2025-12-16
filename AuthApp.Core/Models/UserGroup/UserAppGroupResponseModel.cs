using AuthApp.Core.Consts;
using AuthApp.Core.Models.UserApp;

namespace AuthApp.Core.Models.UserGroup
{
    public class UserAppGroupResponseModel
    {
        public int Id { get; set; }
        public UserAppRequestModel UserApps { get; set; }  
        public string Name { get; set; }
        public string Description { get; set; }
        public RecordStatus RecordStatus { get; set; }
    }
}
