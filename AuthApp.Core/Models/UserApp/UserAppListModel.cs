using AuthApp.Core.Models.UserApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.UserApp
{
    public class UserAppListModel
    {
        public IEnumerable<UserAppRequestModel> UserAppRecords { get; set; }
        public int TotalRecords { get; set; }

    }
}
