using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class CreatingUserScreenPageSizeTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblCommonUserScreenPageSizePreferences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ScreenId = table.Column<int>(type: "int", nullable: false),
                    PageSize = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonUserScreenPageSizePreferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonUserScreenPageSizePreferences_Screens_ScreenId",
                        column: x => x.ScreenId,
                        principalTable: "Screens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonUserScreenPageSizePreferences_tblCommonUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "tblCommonUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonUserScreenPageSizePreferences_ScreenId",
                table: "tblCommonUserScreenPageSizePreferences",
                column: "ScreenId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonUserScreenPageSizePreferences_UserId",
                table: "tblCommonUserScreenPageSizePreferences",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblCommonUserScreenPageSizePreferences");
        }
    }
}
