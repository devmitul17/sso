using System.Collections.Generic;

namespace AuthApp.Core.Models.User
{
    public class UserDetailListModel
    {
        public IEnumerable<UserResponseModel> Records { get; set; }
        public int TotalRecords { get; set; }
    }

}
