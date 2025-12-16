using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace AuthApp.DBL.Entities
{
    public class User : IdentityUser {
        public virtual UserDetail UserDetails { get; set; }
        public virtual ICollection<UserInApp> UserInApps { get; set; }
        public virtual ICollection<UserInGroup> UserInGroups { get; set; }
        public virtual ICollection<UserRole> UserRoles { get; set; }
    }
}
