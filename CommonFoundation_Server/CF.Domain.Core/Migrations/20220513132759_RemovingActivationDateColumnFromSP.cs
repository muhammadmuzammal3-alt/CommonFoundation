using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class RemovingActivationDateColumnFromSP : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivationDate",
                table: "tblCommonServicePoints");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ActivationDate",
                table: "tblCommonServicePoints",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
