using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingKeyEqualToEnglish : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE [dbo].[tblCommonLocalizations]
                SET    [Key] = [English];
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
