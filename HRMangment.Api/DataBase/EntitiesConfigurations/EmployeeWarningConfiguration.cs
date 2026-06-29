using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class EmployeeWarningConfiguration : IEntityTypeConfiguration<EmployeeWarning>
    {
        public void Configure(EntityTypeBuilder<EmployeeWarning> builder)
        {
            builder.ToTable("EmployeeWarnings");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.EmployeeId).IsRequired();

            builder.Property(x => x.Reason)
                   .HasMaxLength(500)
                   .IsRequired();

            builder.Property(x => x.ActionTaken)
                   .HasMaxLength(500)
                   .IsRequired();

            builder.Property(x => x.DeductionAmount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired(false);

            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(x => x.Employee)
                   .WithMany(e => e.EmployeeWarnings) // لو مش موجودة عندك في Employee شيلها وخليها WithMany()
                   .HasForeignKey(x => x.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ✅ Constraint: الخصم ماينفعش يبقى سالب
            builder.HasCheckConstraint("CK_EmployeeWarnings_DeductionAmount", "[DeductionAmount] IS NULL OR [DeductionAmount] >= 0");

            builder.HasIndex(x => new { x.EmployeeId, x.CreatedAt });
        }
    }
}