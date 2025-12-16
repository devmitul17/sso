using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace AuthApp.DBL.Entities
{
    public class Role : IdentityRole
    {
        public virtual ICollection<UserRole> UserRoles { get; set; }
    }
}