using AuthApp.Core.Models.General;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.User
{
    public class UserRoleFilterModel
    {
        [DefaultValue("")]
        public string SearchString { get; set; } = "";
        public PaginationModel Pagination { get; set; }

    }
}

