using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class TaxRecordConfiguration : IEntityTypeConfiguration<TaxRecord>
    {
        public void Configure(EntityTypeBuilder<TaxRecord> builder)
        {
            builder.ToTable("TaxRecords");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.TaxNumber)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(t => t.IssueDate)
                   .HasColumnType("date")
                   .IsRequired();

            builder.Property(t => t.ExpiryDate)
                   .HasColumnType("date")
                   .IsRequired();

            builder.Property(t => t.Status)
                   .HasMaxLength(50)
                   .HasDefaultValue("Active");

            builder.Property(t => t.FilePath)
                   .HasMaxLength(500);

            builder.Property(t => t.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(t => t.UpdatedAt)
                   .IsRequired(false);

            builder.HasOne(t => t.Company)
                   .WithMany(c => c.TaxRecords)
                   .HasForeignKey(t => t.CompanyId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}