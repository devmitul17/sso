using AuthApp.DBL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthApp.DBL.DbContextConfiguration.EntitiesConfiguration
{
    public class UserDetailsEntity : IEntityTypeConfiguration<UserDetail>
    {
        public void Configure(EntityTypeBuilder<UserDetail> builder)
        {

            builder.ToTable("UserDetails");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(x => x.UserId).IsRequired().HasColumnName("UserId");
            builder.Property(x => x.FirstName).HasColumnName("FirstName");
            builder.Property(x => x.MiddleName).HasColumnName("MiddleName");
            builder.Property(x => x.LastName).HasColumnName("LastName");
            builder.Property(x => x.FullName).HasColumnName("FullName");

            builder.HasOne(d => d.User)
           .WithOne(u => u.UserDetails) 
           .HasForeignKey<UserDetail>(d => d.UserId)
           .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
