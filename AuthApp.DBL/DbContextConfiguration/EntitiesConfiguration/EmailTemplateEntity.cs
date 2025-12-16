using AuthApp.DBL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthApp.DBL.DbContextConfiguration.EntitiesConfiguration
{
    public class EmailTemplateEntity : IEntityTypeConfiguration<EmailTemplate>
    {
        public void Configure(EntityTypeBuilder<EmailTemplate> builder)
        {
            builder.ToTable("EmailTemplate");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(x => x.Type).HasColumnName("Type");
            builder.Property(x => x.Body).HasColumnName("Body");
            builder.Property(x => x.Subject).HasColumnName("Subject");
            builder.Property(x => x.RecordStatus).HasColumnName("RecordStatus");
            builder.Property(x => x.CreatedDateTimeUtc).HasColumnName("CreatedDate");
            builder.Property(x => x.UpdatedDateTimeUtc).HasColumnName("ModifiedDate");
        }
    }
}
