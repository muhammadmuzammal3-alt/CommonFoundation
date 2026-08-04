using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateLocalizationRecord : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    update [tblCommonLocalizations] set [English] = 'Provider Name' where [Id] = 2171
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
