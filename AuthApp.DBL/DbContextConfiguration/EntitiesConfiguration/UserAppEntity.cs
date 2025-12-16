using AuthApp.DBL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthApp.DBL.DbContextConfiguration.EntitiesConfiguration
{
    public class UserAppEntity : IEntityTypeConfiguration<UserApp>
    {
        public void Configure(EntityTypeBuilder<UserApp> builder)
        {
            builder.ToTable("UserApps");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(x => x.Name).HasColumnName("Name").HasColumnType("nvarchar(50)");
            builder.Property(x => x.Description).HasColumnName("Description");
            builder.Property(x => x.RecordStatus).HasColumnName("RecordStatus");
            builder.Property(x => x.CreatedDateTimeUtc).HasColumnName("CreatedDate");
            builder.Property(x => x.UpdatedDateTimeUtc).HasColumnName("ModifiedDate");
        }
    }
}
