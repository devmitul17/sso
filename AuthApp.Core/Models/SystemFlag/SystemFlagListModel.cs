using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.SystemFlag
{
    public class SystemFlagListModel
    {
        public IEnumerable<SystemFlagRequestModel> SystemFlagRecords { get; set; }
        public int TotalRecords { get; set; }

    }
}
