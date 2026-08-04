using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class SeedColorInConsolesAndGlobalMesagesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE [dbo].[TblTconsoles]
                SET    [ColourId] = 1;

                UPDATE [dbo].[tblTCGlobalMessages]
                SET    [ColourId] = 1;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
