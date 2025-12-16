using Microsoft.EntityFrameworkCore;
using System;
using System.Reflection;
using System.Threading.Tasks;
using System.Threading;
using AuthApp.Core.Utilities.Auth;
using AuthApp.Core.Consts;
using AuthApp.DBL.Entities;
using AuthApp.DBL.Configuration;

namespace AuthApp.DBL.DbContextConfiguration
{
    public class SSODbContext : IdentityBaseDbContext
    {
        private readonly IUserContextAccessor _userContextAccessor;

        public SSODbContext(DbContextOptions<SSODbContext> options, IUserContextAccessor userContextAccessor) : base(options)
        {
            _userContextAccessor = userContextAccessor;
        }

        public virtual DbSet<ActivityLog> ActivityLogs { get; set; }
        public virtual DbSet<UserApp> UserApps { get; set; }
        public virtual DbSet<UserAppGroup> UserAppGroups { get; set; }
        public virtual DbSet<SystemFlag> SystemFlags { get; set; }
        public virtual DbSet<EmailTemplate> EmailTemplates { get; set; }
        public virtual DbSet<ClientAuthApp> ClientAuthApps { get; set; }
        public virtual DbSet<UserDetail> UserDetails { get; set; }
        public virtual DbSet<UserInApp> UserInApps { get; set; }
        public virtual DbSet<UserInGroup> UserInGroups { get; set; }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            foreach (var entry in ChangeTracker.Entries<TrackableEntity>())
            {
                if (!string.IsNullOrEmpty(_userContextAccessor?.UserId))
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            entry.Entity.RecordStatus = RecordStatus.Active;
                            entry.Entity.CreatedByUserId = _userContextAccessor.UserId;
                            entry.Entity.CreatedDateTimeUtc = DateTime.UtcNow;
                            break;
                        case EntityState.Modified:
                            entry.Entity.UpdatedByUserId = _userContextAccessor.UserId;
                            entry.Entity.UpdatedDateTimeUtc = DateTime.UtcNow;
                            break;
                    }
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // 🛠️ Required for Identity
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
