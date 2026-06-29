using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class CashFundConfiguration : IEntityTypeConfiguration<CashFund>
    {
        public void Configure(EntityTypeBuilder<CashFund> builder)
        {
            builder.ToTable("CashFunds");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CurrentBalance)
                   .HasColumnType("decimal(18,2)")
                   .HasDefaultValue(0m)
                   .IsRequired();

            // ✅ لازم تضيفهم في Entity
            builder.Property(x => x.TotalIn)
                   .HasColumnType("decimal(18,2)")
                   .HasDefaultValue(0m)
                   .IsRequired();

            builder.Property(x => x.TotalOut)
                   .HasColumnType("decimal(18,2)")
                   .HasDefaultValue(0m)
                   .IsRequired();

            builder.Property(x => x.UpdatedAtUtc)
                   .HasDefaultValueSql("GETUTCDATE()")
                   .IsRequired();

            builder.HasMany(x => x.Transactions)
                   .WithOne(t => t.CashFund)
                   .HasForeignKey(t => t.CashFundId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ✅ (اختياري) Check constraints
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_CashFund_Balances", "[CurrentBalance] >= 0");
                t.HasCheckConstraint("CK_CashFund_Totals", "[TotalIn] >= 0 AND [TotalOut] >= 0");
            });
        }
    }
}