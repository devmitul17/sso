using AuthApp.DBL.Db;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthApp.DBL.Migrations
{
    /// <inheritdoc />
    public partial class InsertSeedUserGroupApp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(SqlHelper.GetSqlFromFile("InlineSql", "UserAppGroup", "V0"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM UserAppGroups");
        }
    }
}
