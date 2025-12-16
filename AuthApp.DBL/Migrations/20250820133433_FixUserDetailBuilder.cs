using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthApp.DBL.Migrations
{
    /// <inheritdoc />
    public partial class FixUserDetailBuilder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ModifiedDate",
                table: "UserDetails",
                newName: "UpdatedDateTimeUtc");

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "UserDetails",
                newName: "CreatedDateTimeUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedDateTimeUtc",
                table: "UserDetails",
                newName: "ModifiedDate");

            migrationBuilder.RenameColumn(
                name: "CreatedDateTimeUtc",
                table: "UserDetails",
                newName: "CreatedDate");
        }
    }
}
