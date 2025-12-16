using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthApp.DBL.Migrations
{
    /// <inheritdoc />
    public partial class UserAppFixFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserInGroups_UserId",
                table: "UserInGroups");

            migrationBuilder.DropIndex(
                name: "IX_UserInApps_UserId",
                table: "UserInApps");

            migrationBuilder.CreateIndex(
                name: "IX_UserInGroups_UserId",
                table: "UserInGroups",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserInApps_UserId",
                table: "UserInApps",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserInGroups_UserId",
                table: "UserInGroups");

            migrationBuilder.DropIndex(
                name: "IX_UserInApps_UserId",
                table: "UserInApps");

            migrationBuilder.CreateIndex(
                name: "IX_UserInGroups_UserId",
                table: "UserInGroups",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserInApps_UserId",
                table: "UserInApps",
                column: "UserId",
                unique: true);
        }
    }
}
