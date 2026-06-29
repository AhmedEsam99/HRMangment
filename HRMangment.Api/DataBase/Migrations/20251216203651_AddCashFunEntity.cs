using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRMangment.Api.DataBase.Migrations
{
    /// <inheritdoc />
    public partial class AddCashFunEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeCustodies");

            migrationBuilder.CreateTable(
                name: "CashFunds",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrentBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    TotalIn = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    TotalOut = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashFunds", x => x.Id);
                    table.CheckConstraint("CK_CashFund_Balances", "[CurrentBalance] >= 0");
                    table.CheckConstraint("CK_CashFund_Totals", "[TotalIn] >= 0 AND [TotalOut] >= 0");
                });

            migrationBuilder.CreateTable(
                name: "CashFundTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CashFundId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    BalanceAfter = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashFundTransactions", x => x.Id);
                    table.CheckConstraint("CK_CashFundTx_Amount", "[Amount] > 0");
                    table.CheckConstraint("CK_CashFundTx_Type", "[Type] IN ('Credit','Debit')");
                    table.ForeignKey(
                        name: "FK_CashFundTransactions_CashFunds_CashFundId",
                        column: x => x.CashFundId,
                        principalTable: "CashFunds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CashFundTransactions_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CashFundTransactions_CashFundId_TransactionDate",
                table: "CashFundTransactions",
                columns: new[] { "CashFundId", "TransactionDate" });

            migrationBuilder.CreateIndex(
                name: "IX_CashFundTransactions_EmployeeId",
                table: "CashFundTransactions",
                column: "EmployeeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CashFundTransactions");

            migrationBuilder.DropTable(
                name: "CashFunds");

            migrationBuilder.CreateTable(
                name: "EmployeeCustodies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GivenDate = table.Column<DateTime>(type: "date", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    ReturnDate = table.Column<DateTime>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Given")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeCustodies", x => x.Id);
                    table.CheckConstraint("CK_EmployeeCustodies_Quantity", "[Quantity] > 0");
                    table.CheckConstraint("CK_EmployeeCustodies_ReturnDate", "[ReturnDate] IS NULL OR [ReturnDate] >= [GivenDate]");
                    table.ForeignKey(
                        name: "FK_EmployeeCustodies_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeCustodies_EmployeeId_Status",
                table: "EmployeeCustodies",
                columns: new[] { "EmployeeId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeCustodies_GivenDate",
                table: "EmployeeCustodies",
                column: "GivenDate");
        }
    }
}
