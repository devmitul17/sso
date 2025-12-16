using AuthApp.Core.Models.General;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.SystemFlag
{
    public  class SystemFlagFilterModel
    {
        [DefaultValue("")]
        public string byTag { get; set; } = "";
        [DefaultValue("")]
        public string SearchString { get; set; } = "";
        public PaginationModel Pagination { get; set; }

    }
}
