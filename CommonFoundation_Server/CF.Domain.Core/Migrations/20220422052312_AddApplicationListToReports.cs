using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class AddApplicationListToReports : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportUILabel_Applications_ApplicationId",
                table: "ReportUILabel");

            migrationBuilder.DropIndex(
                name: "IX_ReportUILabel_ApplicationId",
                table: "ReportUILabel");

            migrationBuilder.DropColumn(
                name: "ApplicationId",
                table: "ReportUILabel");

            migrationBuilder.AddColumn<int>(
                name: "ApplicationEntityId",
                table: "ReportUILabel",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ApplicationReportEntity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ApplicationId = table.Column<int>(type: "int", nullable: false),
                    ReportId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationReportEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationReportEntity_Applications_ReportId",
                        column: x => x.ReportId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicationReportEntity_ReportUILabel_RoleId",
                        column: x => x.RoleId,
                        principalTable: "ReportUILabel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportUILabel_ApplicationEntityId",
                table: "ReportUILabel",
                column: "ApplicationEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationReportEntity_ReportId",
                table: "ApplicationReportEntity",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationReportEntity_RoleId",
                table: "ApplicationReportEntity",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportUILabel_Applications_ApplicationEntityId",
                table: "ReportUILabel",
                column: "ApplicationEntityId",
                principalTable: "Applications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportUILabel_Applications_ApplicationEntityId",
                table: "ReportUILabel");

            migrationBuilder.DropTable(
                name: "ApplicationReportEntity");

            migrationBuilder.DropIndex(
                name: "IX_ReportUILabel_ApplicationEntityId",
                table: "ReportUILabel");

            migrationBuilder.DropColumn(
                name: "ApplicationEntityId",
                table: "ReportUILabel");

            migrationBuilder.AddColumn<int>(
                name: "ApplicationId",
                table: "ReportUILabel",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ReportUILabel_ApplicationId",
                table: "ReportUILabel",
                column: "ApplicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportUILabel_Applications_ApplicationId",
                table: "ReportUILabel",
                column: "ApplicationId",
                principalTable: "Applications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
