using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingViewTypeTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ViewTypeId",
                table: "TblTconsoles",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TblTcviewTypes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblTcviewTypes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TblTconsoles_ViewTypeId",
                table: "TblTconsoles",
                column: "ViewTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_TblTconsoles_TblTcviewTypes_ViewTypeId",
                table: "TblTconsoles",
                column: "ViewTypeId",
                principalTable: "TblTcviewTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TblTconsoles_TblTcviewTypes_ViewTypeId",
                table: "TblTconsoles");

            migrationBuilder.DropTable(
                name: "TblTcviewTypes");

            migrationBuilder.DropIndex(
                name: "IX_TblTconsoles_ViewTypeId",
                table: "TblTconsoles");

            migrationBuilder.DropColumn(
                name: "ViewTypeId",
                table: "TblTconsoles");
        }
    }
}
