using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRMangment.Api.DataBase.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEntityAttendanceRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Guid",
                table: "CommercialRegisters");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AttendanceRecords",
                newName: "Id");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "CommercialRegisters",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Id",
                table: "CommercialRegisters");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "AttendanceRecords",
                newName: "id");

            migrationBuilder.AddColumn<int>(
                name: "Guid",
                table: "CommercialRegisters",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
