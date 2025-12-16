using AuthApp.Core.Models.User;
using AuthApp.DBL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthApp.DBL.DbContextConfiguration.EntitiesConfiguration
{
    public class UserInAppEntity : IEntityTypeConfiguration<UserInApp>
    {
        public void Configure(EntityTypeBuilder<UserInApp> builder)
        {

            builder.ToTable("UserInApps");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(x => x.UserAppId).IsRequired().HasColumnName("UserAppId");
            builder.Property(x => x.UserId).IsRequired().HasColumnName("UserId");

            builder.HasOne(uig => uig.Users)
                 .WithMany(u => u.UserInApps)
                 .HasForeignKey(uig => uig.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(uig => uig.UserApps)
              .WithMany(g => g.UserInApps)
              .HasForeignKey(uig => uig.UserAppId)
              .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
