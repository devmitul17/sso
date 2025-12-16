using AuthApp.DBL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthApp.DBL.DbContextConfiguration.EntitiesConfiguration
{
    public class ClientAuthAppEntity : IEntityTypeConfiguration<ClientAuthApp>
    {
        public void Configure(EntityTypeBuilder<ClientAuthApp> builder)
        {
            builder.ToTable("AuthApps");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(x => x.ClinetId).IsRequired().HasColumnType("nvarchar(300)");
            builder.Property(x => x.DisplayName).HasColumnType("nvarchar(200)");
            builder.Property(x => x.RedirectUri).HasColumnType("nvarchar(300)");
            builder.Property(x => x.PostLogoutRedirectUri).HasColumnType("nvarchar(300)");
            builder.Property(x => x.Description).HasColumnType("nvarchar(500)");

        }
    }
}
