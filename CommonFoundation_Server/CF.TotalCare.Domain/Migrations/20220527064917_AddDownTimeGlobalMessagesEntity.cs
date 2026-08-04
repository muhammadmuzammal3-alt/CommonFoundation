using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddDownTimeGlobalMessagesEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DowntimeCategoryGlobalMessages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DowntimeCategorySetupId = table.Column<long>(type: "bigint", nullable: false),
                    GlobalMessageId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DowntimeCategoryGlobalMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DowntimeCategoryGlobalMessages_DowntimeCategorySetup_DowntimeCategorySetupId",
                        column: x => x.DowntimeCategorySetupId,
                        principalTable: "DowntimeCategorySetup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DowntimeCategoryGlobalMessages_tblTCGlobalMessages_GlobalMessageId",
                        column: x => x.GlobalMessageId,
                        principalTable: "tblTCGlobalMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DowntimeCategoryGlobalMessages_DowntimeCategorySetupId",
                table: "DowntimeCategoryGlobalMessages",
                column: "DowntimeCategorySetupId");

            migrationBuilder.CreateIndex(
                name: "IX_DowntimeCategoryGlobalMessages_GlobalMessageId",
                table: "DowntimeCategoryGlobalMessages",
                column: "GlobalMessageId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DowntimeCategoryGlobalMessages");
        }
    }
}
