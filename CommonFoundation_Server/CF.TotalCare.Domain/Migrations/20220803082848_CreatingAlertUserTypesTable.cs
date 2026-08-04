using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreatingAlertUserTypesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblTcAlertUserTypes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertId = table.Column<long>(type: "bigint", nullable: false),
                    UserTypesId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTcAlertUserTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTcAlertUserTypes_tblTcAlerts_AlertId",
                        column: x => x.AlertId,
                        principalTable: "tblTcAlerts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTcAlertUserTypes_tblTcUserTypes_UserTypesId",
                        column: x => x.UserTypesId,
                        principalTable: "tblTcUserTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertUserTypes_AlertId",
                table: "tblTcAlertUserTypes",
                column: "AlertId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertUserTypes_UserTypesId",
                table: "tblTcAlertUserTypes",
                column: "UserTypesId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTcAlertUserTypes");
        }
    }
}
