using AuthApp.Core.Consts;
using System;
using System.Collections.Generic;

namespace AuthApp.Core.Models.User
{
    public class UserRegistrationModel
    {
        public Guid? Id { get; set; }
        public string UserName { get; set; }
        public string? Password { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string RoleId { get; set; }
        public IEnumerable<int> UserAppId { get; set; } = null;
        public IEnumerable<int> UserAppGroupId { get; set; } = null;
        public RecordStatus RecordStatus { get; set; }
        public bool TwoFactorEnabled { get; set; }
    }
}
