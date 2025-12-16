using AuthApp.Core.Models.UserApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.UserGroup
{
    public class UserAppGroupListModel
    {
        public IEnumerable<UserAppGroupRequestModel> UserAppGroupRecords { get; set; }
        public int TotalRecords { get; set; }
    }
}
