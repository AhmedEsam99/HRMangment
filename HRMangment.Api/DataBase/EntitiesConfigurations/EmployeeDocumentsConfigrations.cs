using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class EmployeeDocumentsConfigrations : IEntityTypeConfiguration<EmployeeDocument>
    {
        public void Configure(EntityTypeBuilder<EmployeeDocument> b)
        {
            b.HasKey(x => x.Id);

            b.HasOne(x => x.Employee)
                .WithMany(e => e.EmployeeDocuments)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Property(x => x.FileType).HasConversion<int>();

            b.Property(x => x.FilePath).HasMaxLength(500).IsRequired();
            b.Property(x => x.OriginalFileName).HasMaxLength(255);
            b.Property(x => x.ContentType).HasMaxLength(100);
            b.Property(x => x.FileType)
             .HasConversion<string>();

            b.HasIndex(x => new { x.EmployeeId, x.FileType });
        }
    }
}