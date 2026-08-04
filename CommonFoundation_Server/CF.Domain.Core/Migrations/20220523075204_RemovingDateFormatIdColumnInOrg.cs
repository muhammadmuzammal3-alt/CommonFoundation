using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class RemovingDateFormatIdColumnInOrg : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateFormatId",
                table: "tblCommonOrganizations");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DateFormatId",
                table: "tblCommonOrganizations",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
