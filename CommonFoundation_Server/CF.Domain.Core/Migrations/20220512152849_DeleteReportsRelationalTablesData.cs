using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class DeleteReportsRelationalTablesData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Moved to ChangedReportUILabelTableNameWithoutAppsMigration
            // No required here

            //migrationBuilder.Sql(@"
            //    delete from ApplicationReportEntity

            //    delete from RolesReport
            //");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
