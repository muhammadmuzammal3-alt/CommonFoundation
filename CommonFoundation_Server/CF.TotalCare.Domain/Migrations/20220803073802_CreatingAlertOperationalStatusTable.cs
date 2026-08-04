using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreatingAlertOperationalStatusTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblTcAlertOperationalStatuses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertId = table.Column<long>(type: "bigint", nullable: false),
                    OperationalStatusId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTcAlertOperationalStatuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTcAlertOperationalStatuses_tblTcAlerts_AlertId",
                        column: x => x.AlertId,
                        principalTable: "tblTcAlerts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTcAlertOperationalStatuses_TblTcoperationalStatuses_OperationalStatusId",
                        column: x => x.OperationalStatusId,
                        principalTable: "TblTcoperationalStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertOperationalStatuses_AlertId",
                table: "tblTcAlertOperationalStatuses",
                column: "AlertId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertOperationalStatuses_OperationalStatusId",
                table: "tblTcAlertOperationalStatuses",
                column: "OperationalStatusId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTcAlertOperationalStatuses");
        }
    }
}
