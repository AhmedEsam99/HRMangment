using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRMangment.Api.DataBase.Migrations
{
    /// <inheritdoc />
    public partial class AddCashFunEntity3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CashFundTransactions_Employees_CreatedByEmployeeId",
                table: "CashFundTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CashFundTransactions_CreatedByEmployeeId",
                table: "CashFundTransactions");

            migrationBuilder.RenameColumn(
                name: "CreatedByEmployeeId",
                table: "CashFundTransactions",
                newName: "CreatedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "CashFundTransactions",
                newName: "CreatedByEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_CashFundTransactions_CreatedByEmployeeId",
                table: "CashFundTransactions",
                column: "CreatedByEmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CashFundTransactions_Employees_CreatedByEmployeeId",
                table: "CashFundTransactions",
                column: "CreatedByEmployeeId",
                principalTable: "Employees",
                principalColumn: "Id");
        }
    }
}
