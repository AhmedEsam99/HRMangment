using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class CashFundTransactionConfiguration : IEntityTypeConfiguration<CashFundTransaction>
    {
        public void Configure(EntityTypeBuilder<CashFundTransaction> builder)
        {
            builder.ToTable("CashFundTransactions");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Type)
                   .HasMaxLength(30)
                   .IsRequired();

            builder.Property(x => x.Amount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(x => x.BalanceAfter)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(x => x.Reason)
                   .HasMaxLength(500)
                   .IsRequired();

            builder.Property(x => x.TransactionDate)
                   .HasColumnType("datetime2")
                   .HasDefaultValueSql("GETUTCDATE()")
                   .IsRequired();

            builder.Property(x => x.CreatedByUserId)
                   .IsRequired();

            builder.HasOne(x => x.CashFund)
                   .WithMany(f => f.Transactions)
                   .HasForeignKey(x => x.CashFundId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ✅ Beneficiary optional
            builder.HasOne(x => x.BeneficiaryEmployee)
                   .WithMany(e => e.CashFundTransactionsBeneficiary)
                   .HasForeignKey(x => x.BeneficiaryEmployeeId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => new { x.CashFundId, x.TransactionDate });

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_CashFundTx_Amount", "[Amount] > 0");
                t.HasCheckConstraint("CK_CashFundTx_Type",
                  "[Type] IN ('Credit','Debit')");

                t.HasCheckConstraint("CK_CashFundTx_BeneficiaryRequiredForExpense",
                    "([Type] <> 'EmployeeDebit') OR ([BeneficiaryEmployeeId] IS NOT NULL)");

                t.HasCheckConstraint("CK_CashFundTx_BeneficiaryNullForTopUp",
                    "([Type] <> 'FundCredit') OR ([BeneficiaryEmployeeId] IS NULL)");
            });
        }
    }
}