using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddColourColumnInConsoleTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ColourId",
                table: "TblTconsoles",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TblTconsoles_ColourId",
                table: "TblTconsoles",
                column: "ColourId");

            migrationBuilder.AddForeignKey(
                name: "FK_TblTconsoles_tblTCColours_ColourId",
                table: "TblTconsoles",
                column: "ColourId",
                principalTable: "tblTCColours",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TblTconsoles_tblTCColours_ColourId",
                table: "TblTconsoles");

            migrationBuilder.DropIndex(
                name: "IX_TblTconsoles_ColourId",
                table: "TblTconsoles");

            migrationBuilder.DropColumn(
                name: "ColourId",
                table: "TblTconsoles");
        }
    }
}
