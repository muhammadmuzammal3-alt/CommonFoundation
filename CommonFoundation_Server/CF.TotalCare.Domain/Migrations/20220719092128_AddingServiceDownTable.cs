using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingServiceDownTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblTcServiceDowns",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServicePointId = table.Column<long>(type: "bigint", nullable: false),
                    ServicesId = table.Column<long>(type: "bigint", nullable: false),
                    ServiceWentDown = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ServiceRestored = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GlobalMessageId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTcServiceDowns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTcServiceDowns_tblTCGlobalMessages_GlobalMessageId",
                        column: x => x.GlobalMessageId,
                        principalTable: "tblTCGlobalMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTcServiceDowns_tblTCServices_ServicesId",
                        column: x => x.ServicesId,
                        principalTable: "tblTCServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTcServiceDowns_GlobalMessageId",
                table: "tblTcServiceDowns",
                column: "GlobalMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTcServiceDowns_ServicesId",
                table: "tblTcServiceDowns",
                column: "ServicesId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTcServiceDowns");
        }
    }
}
