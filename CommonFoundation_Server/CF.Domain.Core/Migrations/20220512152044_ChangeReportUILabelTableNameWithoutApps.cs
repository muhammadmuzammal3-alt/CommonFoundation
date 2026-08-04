using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class ChangeReportUILabelTableNameWithoutApps : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationReportEntity_ReportUILabel_ReportId",
                table: "ApplicationReportEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_RolesReport_ReportUILabel_ReportId",
                table: "RolesReport");

            migrationBuilder.DropForeignKey(
                name: "FK_RolesReport_Roles_RoleId",
                table: "RolesReport");

            migrationBuilder.DropTable(
                name: "ReportUILabel");

            migrationBuilder.DropIndex(
                name: "IX_RolesReport_ReportId",
                table: "RolesReport");

            migrationBuilder.DropIndex(
                name: "IX_RolesReport_RoleId",
                table: "RolesReport");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationReportEntity_ReportId",
                table: "ApplicationReportEntity");

            migrationBuilder.AddColumn<int>(
                name: "RoleEntityId",
                table: "RolesReport",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    XmlContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataSourceName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReportMenuName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActivated = table.Column<bool>(type: "bit", nullable: false),
                    ReportTypeId = table.Column<int>(type: "int", nullable: false),
                    ApplicationEntityId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reports_Applications_ApplicationEntityId",
                        column: x => x.ApplicationEntityId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reports_ReportType_ReportTypeId",
                        column: x => x.ReportTypeId,
                        principalTable: "ReportType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RolesReport_RoleEntityId",
                table: "RolesReport",
                column: "RoleEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ApplicationEntityId",
                table: "Reports",
                column: "ApplicationEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ReportTypeId",
                table: "Reports",
                column: "ReportTypeId",
                unique: false);

            migrationBuilder.AddForeignKey(
                name: "FK_RolesReport_Roles_RoleEntityId",
                table: "RolesReport",
                column: "RoleEntityId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RolesReport_Roles_RoleEntityId",
                table: "RolesReport");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropIndex(
                name: "IX_RolesReport_RoleEntityId",
                table: "RolesReport");

            migrationBuilder.DropColumn(
                name: "RoleEntityId",
                table: "RolesReport");

            migrationBuilder.CreateTable(
                name: "ReportUILabel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicationEntityId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    DataSourceName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActivated = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    ReportMenuName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReportName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReportTypeId = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false),
                    XmlContent = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportUILabel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportUILabel_Applications_ApplicationEntityId",
                        column: x => x.ApplicationEntityId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportUILabel_ReportType_ReportTypeId",
                        column: x => x.ReportTypeId,
                        principalTable: "ReportType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RolesReport_ReportId",
                table: "RolesReport",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_RolesReport_RoleId",
                table: "RolesReport",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationReportEntity_ReportId",
                table: "ApplicationReportEntity",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportUILabel_ApplicationEntityId",
                table: "ReportUILabel",
                column: "ApplicationEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportUILabel_ReportTypeId",
                table: "ReportUILabel",
                column: "ReportTypeId",
                unique: true,
                filter: "[ReportTypeId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationReportEntity_ReportUILabel_ReportId",
                table: "ApplicationReportEntity",
                column: "ReportId",
                principalTable: "ReportUILabel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RolesReport_ReportUILabel_ReportId",
                table: "RolesReport",
                column: "ReportId",
                principalTable: "ReportUILabel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RolesReport_Roles_RoleId",
                table: "RolesReport",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
