using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRMangment.Api.DataBase.Migrations
{
    /// <inheritdoc />
    public partial class AddEntityForWaletAndEditCandidate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeContracts_EmployeeDocuments_DocumentId",
                table: "EmployeeContracts");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeContracts_EmployeeId_CreatedAt",
                table: "EmployeeContracts");

            migrationBuilder.RenameColumn(
                name: "DocumentId",
                table: "EmployeeContracts",
                newName: "EmployeeDocumentId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeContracts_DocumentId",
                table: "EmployeeContracts",
                newName: "IX_EmployeeContracts_EmployeeDocumentId");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "EmployeeContracts",
                type: "date",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "EmployeeContracts",
                type: "date",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "EmployeeWalletTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BalanceAfter = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReferenceType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeWalletTransactions", x => x.Id);
                    table.CheckConstraint("CK_WalletTx_Amount", "[Amount] > 0");
                    table.ForeignKey(
                        name: "FK_EmployeeWalletTransactions_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeContracts_EmployeeId",
                table: "EmployeeContracts",
                column: "EmployeeId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EmployeeContracts_DateRange",
                table: "EmployeeContracts",
                sql: "[EndDate] >= [StartDate]");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeWalletTransactions_EmployeeId_CreatedAtUtc",
                table: "EmployeeWalletTransactions",
                columns: new[] { "EmployeeId", "CreatedAtUtc" });

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeContracts_EmployeeDocuments_EmployeeDocumentId",
                table: "EmployeeContracts",
                column: "EmployeeDocumentId",
                principalTable: "EmployeeDocuments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeContracts_EmployeeDocuments_EmployeeDocumentId",
                table: "EmployeeContracts");

            migrationBuilder.DropTable(
                name: "EmployeeWalletTransactions");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeContracts_EmployeeId",
                table: "EmployeeContracts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EmployeeContracts_DateRange",
                table: "EmployeeContracts");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "EmployeeContracts");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "EmployeeContracts");

            migrationBuilder.RenameColumn(
                name: "EmployeeDocumentId",
                table: "EmployeeContracts",
                newName: "DocumentId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeContracts_EmployeeDocumentId",
                table: "EmployeeContracts",
                newName: "IX_EmployeeContracts_DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeContracts_EmployeeId_CreatedAt",
                table: "EmployeeContracts",
                columns: new[] { "EmployeeId", "CreatedAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeContracts_EmployeeDocuments_DocumentId",
                table: "EmployeeContracts",
                column: "DocumentId",
                principalTable: "EmployeeDocuments",
                principalColumn: "Id");
        }
    }
}
