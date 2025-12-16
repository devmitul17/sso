using AuthApp.DBL.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthApp.DBL.Configuration
{
    // Base Identity DbContext with all generics specified
    public class IdentityBaseDbContext : IdentityDbContext<User, Role, string, IdentityUserClaim<string>, UserRole,
                                                         IdentityUserLogin<string>, IdentityRoleClaim<string>, IdentityUserToken<string>>
    {
        public IdentityBaseDbContext(DbContextOptions options) : base(options) { }
    }
}
