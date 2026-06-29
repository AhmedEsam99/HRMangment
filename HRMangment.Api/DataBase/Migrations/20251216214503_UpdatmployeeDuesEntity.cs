using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRMangment.Api.DataBase.Migrations
{
    /// <inheritdoc />
    public partial class UpdatmployeeDuesEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EmployeeDues_EmployeeId_Date",
                table: "EmployeeDues");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeDues_Type",
                table: "EmployeeDues");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EmployeeDues_Amount",
                table: "EmployeeDues");

            migrationBuilder.DropColumn(
                name: "Date",
                table: "EmployeeDues");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "EmployeeDues");

            migrationBuilder.RenameColumn(
                name: "Reason",
                table: "EmployeeDues",
                newName: "Description");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "EmployeeDues",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "EmployeeDues",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "EmployeeDues",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeId1",
                table: "EmployeeDues",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "EmployeeDues",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "EmployeeDues",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDues_DueDate",
                table: "EmployeeDues",
                column: "DueDate");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDues_EmployeeId_Status",
                table: "EmployeeDues",
                columns: new[] { "EmployeeId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDues_EmployeeId1",
                table: "EmployeeDues",
                column: "EmployeeId1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EmployeeDueRequest_Amount",
                table: "EmployeeDues",
                sql: "[Amount] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EmployeeDueRequest_Status",
                table: "EmployeeDues",
                sql: "[Status] IN ('Pending','Paid','Rejected')");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeDues_Employees_EmployeeId1",
                table: "EmployeeDues",
                column: "EmployeeId1",
                principalTable: "Employees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeDues_Employees_EmployeeId1",
                table: "EmployeeDues");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeDues_DueDate",
                table: "EmployeeDues");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeDues_EmployeeId_Status",
                table: "EmployeeDues");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeDues_EmployeeId1",
                table: "EmployeeDues");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EmployeeDueRequest_Amount",
                table: "EmployeeDues");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EmployeeDueRequest_Status",
                table: "EmployeeDues");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "EmployeeDues");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "EmployeeDues");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "EmployeeDues");

            migrationBuilder.DropColumn(
                name: "EmployeeId1",
                table: "EmployeeDues");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "EmployeeDues");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "EmployeeDues");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "EmployeeDues",
                newName: "Reason");

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "EmployeeDues",
                type: "date",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "EmployeeDues",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDues_EmployeeId_Date",
                table: "EmployeeDues",
                columns: new[] { "EmployeeId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDues_Type",
                table: "EmployeeDues",
                column: "Type");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EmployeeDues_Amount",
                table: "EmployeeDues",
                sql: "[Amount] > 0");
        }
    }
}
