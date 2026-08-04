using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class DroppingAlertsView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP VIEW [dbo].[AlertsView];");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
