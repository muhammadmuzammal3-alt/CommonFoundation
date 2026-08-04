using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class CreateServicePointActivationHistoryTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblCommonServicePointActivationHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServicePointId = table.Column<int>(type: "int", nullable: false),
                    CurrentState = table.Column<bool>(type: "bit", nullable: false),
                    Since = table.Column<long>(type: "bigint", nullable: false),
                    Until = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonServicePointActivationHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonServicePointActivationHistories_tblCommonServicePoints_ServicePointId",
                        column: x => x.ServicePointId,
                        principalTable: "tblCommonServicePoints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonServicePointActivationHistories_ServicePointId",
                table: "tblCommonServicePointActivationHistories",
                column: "ServicePointId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblCommonServicePointActivationHistories");
        }
    }
}
