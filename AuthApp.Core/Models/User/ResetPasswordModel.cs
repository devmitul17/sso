using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.User
{
    public class ResetPasswordModel
    {
        public string Email { get; set; } // From query string or hidden input
        public string Token { get; set; } // From query string
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
