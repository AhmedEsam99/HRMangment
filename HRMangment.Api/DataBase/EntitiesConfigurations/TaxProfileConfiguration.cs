using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Abstractions.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class TaxProfileConfiguration : IEntityTypeConfiguration<TaxProfile>
    {
        public void Configure(EntityTypeBuilder<TaxProfile> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.ProfileNumber)
                   .IsRequired()
                   .HasMaxLength(50); // طول رقم السجل

            builder.Property(t => t.ProfileName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(t => t.StartDate)
                   .IsRequired();

            builder.Property(t => t.EndDate)
                   .IsRequired();

            builder.Property(t => t.Status)
                   .HasConversion<string>() // Enum -> string
                   .HasDefaultValue(CertificateStatus.Active);

            // علاقة TaxProfile مع Certificates
            builder.HasMany(t => t.Certificates)
                   .WithOne(c => c.TaxProfile)
                   .HasForeignKey(c => c.TaxProfileId)
                   .OnDelete(DeleteBehavior.Cascade);

            // علاقة TaxProfile مع Files
            builder.HasMany(t => t.Files)
                   .WithOne(f => f.TaxProfile)
                   .HasForeignKey(f => f.TaxProfileId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}