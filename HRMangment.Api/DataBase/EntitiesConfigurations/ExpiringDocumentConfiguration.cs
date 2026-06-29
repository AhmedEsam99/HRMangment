using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Abstractions.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class ExpiringDocumentConfiguration : IEntityTypeConfiguration<ExpiringDocument>
    {
        public void Configure(EntityTypeBuilder<ExpiringDocument> builder)
        {
            builder.ToTable("ExpiringDocuments");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.DocumentType)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(d => d.DocumentNumber)
                   .HasMaxLength(100);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasDefaultValue(DocumentStatus.Valid);

            builder.Property(x => x.Priority)
                .HasConversion<string>()
                .HasDefaultValue(DocumentPriority.Normal);

            builder.Property(d => d.ExpiryDate)
                   .HasColumnType("date")
                   .IsRequired();

            builder.Property(d => d.IssueDate)
                   .HasColumnType("date");

            builder.Property(d => d.Notes)
                   .HasMaxLength(1000);

            builder.Property(d => d.FilePath)
                   .HasMaxLength(500);

            builder.HasOne(d => d.Employee)
                   .WithMany(e => e.Documents)
                   .HasForeignKey(d => d.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(d => d.Company)
                   .WithMany(c => c.Documents)
                   .HasForeignKey(d => d.CompanyId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}