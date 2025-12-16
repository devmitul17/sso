using AuthApp.Api.Models.EmailTemplate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthApp.Core.Models.ClientAuth
{
    public class ClientAuthAppListModel
    {
        public IEnumerable<ClientAuthAppRequestModel> ClientAuthAppRecords { get; set; }
        public int TotalRecords { get; set; }
    }
}
