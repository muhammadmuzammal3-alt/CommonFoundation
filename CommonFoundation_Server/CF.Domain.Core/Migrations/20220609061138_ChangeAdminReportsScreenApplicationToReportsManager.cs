using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class ChangeAdminReportsScreenApplicationToReportsManager : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    update [Screens] set [ApplicationId] = 4 where [ScreenName] = 'adminReports'

            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
