using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class CertificateFileConfiguration : IEntityTypeConfiguration<CertificateFile>
    {
        public void Configure(EntityTypeBuilder<CertificateFile> builder)
        {
            builder.HasKey(f => f.Id);

            // اسم الملف
            builder.Property(f => f.FileName)
                   .IsRequired()
                   .HasMaxLength(200);

            // المسار على السيرفر
            builder.Property(f => f.FilePath)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(f => f.ContentType)
                   .HasMaxLength(100);

            builder.Property(f => f.FileSize)
                   .IsRequired();

            // علاقة الملفات بالشهادة
            builder.HasOne(f => f.Certificate)
                   .WithMany(c => c.Files)
                   .HasForeignKey(f => f.CertificateId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}