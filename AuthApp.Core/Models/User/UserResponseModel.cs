using AuthApp.Core.Consts;
using System;
using System.Collections.Generic;

namespace AuthApp.Core.Models.User
{
    public class UserResponseModel
    {
        public Guid? Id { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public RoleModel Role { get; set; }
        public string RoleName { get; set; }
        public bool EmailConfirmed { get; set; }
        public IEnumerable<int> UserAppIds { get; set; }
        public IEnumerable<int> UserAppGroupIds { get; set; }
        public RecordStatus RecordStatus { get; set; }
        public bool TwoFactorEnabled { get; set; }
        // Add these for Apps and Groups
        public IEnumerable<UserAppModel> Apps { get; set; }
    }
    public class UserAppModel
    {
        public string App { get; set; }
        public List<string> Groups { get; set; }
    }
}
