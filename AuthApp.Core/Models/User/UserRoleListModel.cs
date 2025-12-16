using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.User
{
    public class UserRoleListModel
    {
        public IEnumerable<RoleModel> RoleRecords { get; set; }
        public int TotalRecords { get; set; }
    }
}
