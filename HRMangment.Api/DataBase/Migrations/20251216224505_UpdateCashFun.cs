using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRMangment.Api.DataBase.Migrations
{
    /// <inheritdoc/>
    public partial class UpdateCashFun : Migration
    {
        /// <inheritdoc/>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) Drop old check constraint
            migrationBuilder.DropCheckConstraint(
                name: "CK_CashFundTx_Type",
                table: "CashFundTransactions");

            // 2) Fix existing rows to match new allowed values
            migrationBuilder.Sql(@"
                UPDATE dbo.CashFundTransactions
                SET [Type] = 'Credit'
                WHERE [Type] = 'FundCredit';

                UPDATE dbo.CashFundTransactions
                SET [Type] = 'Debit'
                WHERE [Type] = 'EmployeeDebit';
            ");

            // 3) Add new check constraint
            migrationBuilder.AddCheckConstraint(
                name: "CK_CashFundTx_Type",
                table: "CashFundTransactions",
                sql: "[Type] IN ('Credit','Debit')");
        }

        /// <inheritdoc/>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 1) Drop new check constraint
            migrationBuilder.DropCheckConstraint(
                name: "CK_CashFundTx_Type",
                table: "CashFundTransactions");

            // 2) Revert data back to old values (optional but correct)
            migrationBuilder.Sql(@"
                UPDATE dbo.CashFundTransactions
                SET [Type] = 'FundCredit'
                WHERE [Type] = 'Credit';

                UPDATE dbo.CashFundTransactions
                SET [Type] = 'EmployeeDebit'
                WHERE [Type] = 'Debit';
            ");

            // 3) Add old check constraint
            migrationBuilder.AddCheckConstraint(
                name: "CK_CashFundTx_Type",
                table: "CashFundTransactions",
                sql: "[Type] IN ('FundCredit','EmployeeDebit')");
        }
    }
}