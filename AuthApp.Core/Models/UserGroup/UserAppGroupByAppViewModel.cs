using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.UserGroup
{
    public class UserAppGroupByAppViewModel
    {
            public int Id { get; set; }
            public string Label { get; set; }
            public List<UserAppGroupByAppRequestModel> Options { get; set; }
      
    }
}
