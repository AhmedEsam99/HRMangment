using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class TaxProfileFileConfiguration : IEntityTypeConfiguration<TaxProfileFile>
    {
        public void Configure(EntityTypeBuilder<TaxProfileFile> builder)
        {
            builder.HasKey(f => f.Id);

            builder.Property(f => f.FileName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(f => f.FilePath)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(f => f.ContentType)
                   .HasMaxLength(100);

            builder.Property(f => f.FileSize)
                   .IsRequired();

            builder.HasOne(f => f.TaxProfile)
                   .WithMany(t => t.Files)
                   .HasForeignKey(f => f.TaxProfileId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}