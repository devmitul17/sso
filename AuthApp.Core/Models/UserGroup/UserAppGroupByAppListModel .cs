using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.UserGroup
{
    public class UserAppGroupByAppListModel
    {
        public IEnumerable<UserAppGroupByAppViewModel> UserAppGroupGroupedRecords { get; set; }
        public int TotalRecords { get; set; }
    }
}
