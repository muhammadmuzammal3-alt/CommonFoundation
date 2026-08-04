using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class DropingServicesView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP VIEW [dbo].[ServicesView];");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
