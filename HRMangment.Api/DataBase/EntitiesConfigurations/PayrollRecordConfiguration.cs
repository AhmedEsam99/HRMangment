using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class PayrollRecordConfiguration : IEntityTypeConfiguration<PayrollRecord>
    {
        public void Configure(EntityTypeBuilder<PayrollRecord> builder)
        {
            builder.ToTable("PayrollRecords");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Year)
                   .IsRequired();

            builder.Property(p => p.Month)
                   .IsRequired();

            builder.Property(p => p.BasicSalary)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(p => p.Allowances)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(p => p.Deductions)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Ignore(p => p.NetSalary);

            builder.Property(p => p.IsPaid)
                   .HasDefaultValue(false);

            builder.Property(p => p.PaymentDate)
                   .HasColumnType("date");

            builder.Property(p => p.Notes)
                   .HasMaxLength(1000);

            builder.HasOne(p => p.Employee)
                   .WithMany(e => e.PayrollRecords)
                   .HasForeignKey(p => p.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}