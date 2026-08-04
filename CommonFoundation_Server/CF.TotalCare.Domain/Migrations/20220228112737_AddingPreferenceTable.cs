using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingPreferenceTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TblTPreference",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    ConsoleId = table.Column<long>(type: "bigint", nullable: true),
                    ViewTypeId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblTPreference", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TblTPreference_TblTconsoles_ConsoleId",
                        column: x => x.ConsoleId,
                        principalTable: "TblTconsoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TblTPreference_TblTcviewTypes_ViewTypeId",
                        column: x => x.ViewTypeId,
                        principalTable: "TblTcviewTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TblTPreference_ConsoleId",
                table: "TblTPreference",
                column: "ConsoleId");

            migrationBuilder.CreateIndex(
                name: "IX_TblTPreference_ViewTypeId",
                table: "TblTPreference",
                column: "ViewTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblTPreference");
        }
    }
}
