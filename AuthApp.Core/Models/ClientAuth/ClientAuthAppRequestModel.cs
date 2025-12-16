using AuthApp.Core.Consts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.ClientAuth
{
    public class ClientAuthAppRequestModel
    {
        public int Id { get; set; }
        public string ClientId { get; set; }
        public string DisplayName { get; set; }
        public string RedirectUri { get; set; }
        public string PostLogoutRedirectUri { get; set; }
        public string Description { get; set; }
        public RecordStatus RecordStatus { get; set; }
    }
}
