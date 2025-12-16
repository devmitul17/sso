using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.User
{
    public class UserInvitationLinkRequestModel
    {
        public string Email { get; set; }
        public string ReturnUrl { get; set; }
    }
}
