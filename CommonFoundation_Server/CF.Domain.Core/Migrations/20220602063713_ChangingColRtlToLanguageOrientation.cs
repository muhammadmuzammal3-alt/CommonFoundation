using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class ChangingColRtlToLanguageOrientation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Rtl",
                table: "UserPreferences");

            migrationBuilder.AddColumn<string>(
                name: "LanguageOrientation",
                table: "UserPreferences",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LanguageOrientation",
                table: "UserPreferences");

            migrationBuilder.AddColumn<string>(
                name: "Rtl",
                table: "UserPreferences",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }
    }
}
