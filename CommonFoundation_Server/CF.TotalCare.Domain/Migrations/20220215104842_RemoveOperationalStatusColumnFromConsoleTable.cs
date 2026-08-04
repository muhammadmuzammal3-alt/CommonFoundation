using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class RemoveOperationalStatusColumnFromConsoleTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TblTconsoles_TblTcoperationalStatuses_OperationalStatusId",
                table: "TblTconsoles");

            migrationBuilder.DropIndex(
                name: "IX_TblTconsoles_OperationalStatusId",
                table: "TblTconsoles");

            migrationBuilder.DropColumn(
                name: "OperationalStatusId",
                table: "TblTconsoles");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OperationalStatusId",
                table: "TblTconsoles",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TblTconsoles_OperationalStatusId",
                table: "TblTconsoles",
                column: "OperationalStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_TblTconsoles_TblTcoperationalStatuses_OperationalStatusId",
                table: "TblTconsoles",
                column: "OperationalStatusId",
                principalTable: "TblTcoperationalStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
