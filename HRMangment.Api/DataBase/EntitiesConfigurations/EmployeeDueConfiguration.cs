using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class EmployeeDueConfiguration : IEntityTypeConfiguration<EmployeeDue>
    {
        public void Configure(EntityTypeBuilder<EmployeeDue> builder)
        {
            builder.ToTable("EmployeeDues");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.Status)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.CreatedByUserId)
                .HasMaxLength(450)
                .IsRequired();

            builder.Property(x => x.DueDate)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(x => x.CreatedAtUtc)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETUTCDATE()")
                .IsRequired();

            builder.Property(x => x.UpdatedAtUtc)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETUTCDATE()")
                .IsRequired();

            // 🔹 هنا ال FK مربوط بشكل صحيح
            builder.HasOne(x => x.Employee)
                   .WithMany(e => e.EmployeeDues) // واضح أن Employee عنده Collection
                   .HasForeignKey(x => x.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new { x.EmployeeId, x.Status });
            builder.HasIndex(x => x.DueDate);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_EmployeeDueRequest_Amount", "[Amount] > 0");
                t.HasCheckConstraint("CK_EmployeeDueRequest_Status", "[Status] IN ('Pending','Paid','Rejected')");
            });
        }
    }
}
