using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreatingNotificationAlertTemplateTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblTcNotificationAlertTemplates",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertTemplateId = table.Column<long>(type: "bigint", nullable: false),
                    AlertNotificationId = table.Column<long>(type: "bigint", nullable: false),
                    IsResolution = table.Column<bool>(type: "bit", nullable: false),
                    IsEnable = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTcNotificationAlertTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTcNotificationAlertTemplates_tblTcAlertNotifications_AlertNotificationId",
                        column: x => x.AlertNotificationId,
                        principalTable: "tblTcAlertNotifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTcNotificationAlertTemplates_tblTcAlertTemplates_AlertTemplateId",
                        column: x => x.AlertTemplateId,
                        principalTable: "tblTcAlertTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTcNotificationAlertTemplates_AlertNotificationId",
                table: "tblTcNotificationAlertTemplates",
                column: "AlertNotificationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTcNotificationAlertTemplates_AlertTemplateId",
                table: "tblTcNotificationAlertTemplates",
                column: "AlertTemplateId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTcNotificationAlertTemplates");
        }
    }
}
