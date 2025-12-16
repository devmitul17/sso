using AuthApp.DBL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthApp.DBL.DbContextConfiguration.EntitiesConfiguration
{
    public class UserAppGroupEntity : IEntityTypeConfiguration<UserAppGroup>
    {
        public void Configure(EntityTypeBuilder<UserAppGroup> builder)
        {
            builder.ToTable("UserAppGroups");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(x => x.Name).HasColumnName("Name").HasColumnType("nvarchar(50)");
            builder.Property(x => x.Description).HasColumnName("Description");
            builder.Property(x => x.RecordStatus).HasColumnName("RecordStatus");
            builder.Property(x => x.CreatedDateTimeUtc).HasColumnName("CreatedDate");
            builder.Property(x => x.UpdatedDateTimeUtc).HasColumnName("ModifiedDate");

            builder
            .HasOne(g => g.UserApp)
            .WithMany(a => a.UserAppGroups)
            .HasForeignKey(g => g.UserAppId)
            .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
