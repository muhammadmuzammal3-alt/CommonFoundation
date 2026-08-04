using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class UpdateFirstColor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE [dbo].[tblTCColours]
                SET    [ColourB] = N'4ce1b6', [ColourF] = N'4ce1b6', [Description] = N'4ce1b6'
                where [Id] = 1;

            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
