using AuthApp.Core.Consts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.SystemFlag
{
    public class SystemFlagRequestModel
    {
        public int Id { get; set; }
        [Required]
        public string FlagName { get; set; }
        [Required]
        public string Value { get; set; }
        public string Description { get; set; }
        public string Tags { get; set; }
        public RecordStatus RecordStatus { get; set; }

    }
}
