using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreatingAlertGlobalCategoryTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblTcAlertGlobalCategories",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertId = table.Column<long>(type: "bigint", nullable: false),
                    GlobalCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTcAlertGlobalCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTcAlertGlobalCategories_tblTcAlerts_AlertId",
                        column: x => x.AlertId,
                        principalTable: "tblTcAlerts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTcAlertGlobalCategories_tblTCGlobalCategories_GlobalCategoryId",
                        column: x => x.GlobalCategoryId,
                        principalTable: "tblTCGlobalCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertGlobalCategories_AlertId",
                table: "tblTcAlertGlobalCategories",
                column: "AlertId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertGlobalCategories_GlobalCategoryId",
                table: "tblTcAlertGlobalCategories",
                column: "GlobalCategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTcAlertGlobalCategories");
        }
    }
}
