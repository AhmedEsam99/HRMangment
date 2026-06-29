using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Abstractions.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class CertificateConfiguration : IEntityTypeConfiguration<Certificate>
    {
        public void Configure(EntityTypeBuilder<Certificate> builder)
        {
            builder.HasKey(c => c.Id);

            // تخزين Enum كـ string
            builder.Property(c => c.CertificateName)
                   .HasConversion<string>()
                   .IsRequired();

            builder.Property(c => c.Status)
                   .HasConversion<string>()
                   .HasDefaultValue(CertificateStatus.Active);

            builder.Property(c => c.StartDate)
                   .IsRequired();

            builder.Property(c => c.EndDate)
                   .IsRequired();

            builder.HasOne(c => c.TaxProfile)
                   .WithMany(t => t.Certificates)
                   .HasForeignKey(c => c.TaxProfileId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Files)
                   .WithOne(f => f.Certificate)
                   .HasForeignKey(f => f.CertificateId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}