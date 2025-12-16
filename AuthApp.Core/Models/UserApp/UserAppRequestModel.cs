using AuthApp.Core.Consts;
using AuthApp.Core.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AuthApp.Core.Models.UserApp
{
    public class UserAppRequestModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public RecordStatus RecordStatus { get; set; }
    }
}
