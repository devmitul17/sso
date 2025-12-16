using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthApp.DBL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateColumnName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "UserApps",
                newName: "RecordStatus");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "UserAppGroups",
                newName: "RecordStatus");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "SystemFlags",
                newName: "RecordStatus");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "EmailTemplate",
                newName: "RecordStatus");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RecordStatus",
                table: "UserApps",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "RecordStatus",
                table: "UserAppGroups",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "RecordStatus",
                table: "SystemFlags",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "RecordStatus",
                table: "EmailTemplate",
                newName: "IsActive");
        }
    }
}
