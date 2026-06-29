using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRMangment.Api.DataBase.Migrations
{
    /// <inheritdoc />
    public partial class AddCashFunEntity2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CashFundTransactions_Employees_EmployeeId",
                table: "CashFundTransactions");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CashFundTx_Type",
                table: "CashFundTransactions");

            migrationBuilder.RenameColumn(
                name: "EmployeeId",
                table: "CashFundTransactions",
                newName: "CreatedByEmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_CashFundTransactions_EmployeeId",
                table: "CashFundTransactions",
                newName: "IX_CashFundTransactions_CreatedByEmployeeId");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "CashFundTransactions",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<Guid>(
                name: "BeneficiaryEmployeeId",
                table: "CashFundTransactions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashFundTransactions_BeneficiaryEmployeeId",
                table: "CashFundTransactions",
                column: "BeneficiaryEmployeeId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CashFundTx_BeneficiaryNullForTopUp",
                table: "CashFundTransactions",
                sql: "([Type] <> 'FundCredit') OR ([BeneficiaryEmployeeId] IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CashFundTx_BeneficiaryRequiredForExpense",
                table: "CashFundTransactions",
                sql: "([Type] <> 'EmployeeDebit') OR ([BeneficiaryEmployeeId] IS NOT NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CashFundTx_Type",
                table: "CashFundTransactions",
                sql: "[Type] IN ('FundCredit','EmployeeDebit')");

            migrationBuilder.AddForeignKey(
                name: "FK_CashFundTransactions_Employees_BeneficiaryEmployeeId",
                table: "CashFundTransactions",
                column: "BeneficiaryEmployeeId",
                principalTable: "Employees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CashFundTransactions_Employees_CreatedByEmployeeId",
                table: "CashFundTransactions",
                column: "CreatedByEmployeeId",
                principalTable: "Employees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CashFundTransactions_Employees_BeneficiaryEmployeeId",
                table: "CashFundTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_CashFundTransactions_Employees_CreatedByEmployeeId",
                table: "CashFundTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CashFundTransactions_BeneficiaryEmployeeId",
                table: "CashFundTransactions");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CashFundTx_BeneficiaryNullForTopUp",
                table: "CashFundTransactions");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CashFundTx_BeneficiaryRequiredForExpense",
                table: "CashFundTransactions");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CashFundTx_Type",
                table: "CashFundTransactions");

            migrationBuilder.DropColumn(
                name: "BeneficiaryEmployeeId",
                table: "CashFundTransactions");

            migrationBuilder.RenameColumn(
                name: "CreatedByEmployeeId",
                table: "CashFundTransactions",
                newName: "EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_CashFundTransactions_CreatedByEmployeeId",
                table: "CashFundTransactions",
                newName: "IX_CashFundTransactions_EmployeeId");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "CashFundTransactions",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AddCheckConstraint(
                name: "CK_CashFundTx_Type",
                table: "CashFundTransactions",
                sql: "[Type] IN ('Credit','Debit')");

            migrationBuilder.AddForeignKey(
                name: "FK_CashFundTransactions_Employees_EmployeeId",
                table: "CashFundTransactions",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id");
        }
    }
}
