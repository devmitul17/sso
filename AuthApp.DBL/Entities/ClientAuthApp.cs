using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.DBL.Entities
{
    public class ClientAuthApp : RecordStatusEntity
    {
        public int Id { get; set; }
        public string ClinetId { get; set; }
        public string DisplayName { get; set; }
        public string RedirectUri { get; set; }
        public string PostLogoutRedirectUri { get; set; }
        public string Description { get; set; }
    }
}
