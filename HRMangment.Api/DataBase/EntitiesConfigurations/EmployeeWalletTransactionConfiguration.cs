using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class EmployeeWalletTransactionConfiguration : IEntityTypeConfiguration<EmployeeWalletTransaction>
    {
        public void Configure(EntityTypeBuilder<EmployeeWalletTransaction> builder)
        {
            builder.ToTable("EmployeeWalletTransactions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.EmployeeId).IsRequired();

            builder.Property(x => x.Type)
                   .HasMaxLength(20)
                   .IsRequired();

            builder.Property(x => x.Amount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(x => x.BalanceAfter)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(x => x.Reason)
                   .HasMaxLength(500)
                   .IsRequired(false);

            builder.Property(x => x.ReferenceType)
                   .HasMaxLength(100)
                   .IsRequired(false);

            builder.Property(x => x.ReferenceId)
                   .HasMaxLength(200)
                   .IsRequired(false);

            builder.Property(x => x.CreatedAtUtc)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(x => x.Employee)
                   .WithMany() // لو تحب تضيف Navigation في Employee بعدين
                   .HasForeignKey(x => x.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasCheckConstraint("CK_WalletTx_Amount", "[Amount] > 0");
            builder.HasIndex(x => new { x.EmployeeId, x.CreatedAtUtc });
        }
    }
}