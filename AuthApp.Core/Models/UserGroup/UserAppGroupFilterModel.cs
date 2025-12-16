using AuthApp.Core.Consts;
using AuthApp.Core.Models.General;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.UserGroup
{
    public class UserAppGroupFilterModel
    {
        [DefaultValue("")]
        public string SearchString { get; set; } = "";
        public RecordStatus? Status { get; set; } = null;
        public PaginationModel Pagination { get; set; }
    }
}
