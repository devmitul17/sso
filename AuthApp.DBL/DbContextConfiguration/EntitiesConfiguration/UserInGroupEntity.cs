using AuthApp.Core.Models.User;
using AuthApp.DBL.Entities;
using AuthApp.DBL.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthApp.DBL.DbContextConfiguration.EntitiesConfiguration
{
    public class UserInGroupEntity : IEntityTypeConfiguration<UserInGroup>
    {
        public void Configure(EntityTypeBuilder<UserInGroup> builder)
        {

            builder.ToTable("UserInGroups");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(x => x.UserAppGroupId).IsRequired().HasColumnName("UserAppGroupId");
            builder.Property(x => x.UserId).IsRequired().HasColumnName("UserId");

            builder.HasOne(uig => uig.Users)
                 .WithMany(u => u.UserInGroups)
                 .HasForeignKey(uig => uig.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(uig => uig.UserAppGroups)
               .WithMany(g => g.UserInGroups)
               .HasForeignKey(uig => uig.UserAppGroupId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
