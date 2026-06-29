using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRMangment.Api.DataBase.Migrations
{
    /// <inheritdoc />
    public partial class UpdateExpiringDocumentEnums : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "ExpiringDocuments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Valid",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldDefaultValue: "Valid");

            migrationBuilder.AlterColumn<string>(
                name: "Priority",
                table: "ExpiringDocuments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Normal",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldDefaultValue: "Medium");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "ExpiringDocuments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Valid",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldDefaultValue: "Valid");

            migrationBuilder.AlterColumn<string>(
                name: "Priority",
                table: "ExpiringDocuments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Medium",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldDefaultValue: "Normal");
        }
    }
}
