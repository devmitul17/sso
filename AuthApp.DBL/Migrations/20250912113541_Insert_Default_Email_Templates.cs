using AuthApp.DBL.Db;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthApp.DBL.Migrations
{
    /// <inheritdoc />
    public partial class Insert_Default_Email_Templates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(SqlHelper.GetSqlFromFile("InlineSql", "EmailTemplate", "V0"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM EmailTemplate");
        }
    }
}
