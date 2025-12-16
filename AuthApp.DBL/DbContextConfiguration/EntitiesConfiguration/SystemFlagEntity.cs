using AuthApp.DBL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthApp.DBL.DbContextConfiguration.EntitiesConfiguration
{
    public class SystemFlagEntity : IEntityTypeConfiguration<SystemFlag>
    {
        public void Configure(EntityTypeBuilder<SystemFlag> builder)
        {
            builder.ToTable("SystemFlags");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(x => x.FlagName).HasColumnName("FlagName");
            builder.Property(x => x.Description).HasColumnName("Description");
            builder.Property(x => x.Value).HasColumnName("Value");
        }
    }
}
