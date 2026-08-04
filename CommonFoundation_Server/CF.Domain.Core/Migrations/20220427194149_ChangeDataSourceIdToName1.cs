using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class ChangeDataSourceIdToName1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_ReportUILabel_Applications_ApplicationId",
            //    table: "ReportUILabel");

            //migrationBuilder.DropIndex(
            //    name: "IX_ReportUILabel_ApplicationId",
            //    table: "ReportUILabel");

            //migrationBuilder.DropColumn(
            //    name: "DataSource",
            //    table: "ReportUILabel");

            //migrationBuilder.RenameColumn(
            //    name: "ApplicationId",
            //    table: "ReportUILabel",
            //    newName: "DataSourceId");

            //migrationBuilder.AddColumn<int>(
            //    name: "ApplicationEntityId",
            //    table: "ReportUILabel",
            //    type: "int",
            //    nullable: true);

            //migrationBuilder.CreateTable(
            //    name: "ApplicationReportEntity",
            //    columns: table => new
            //    {
            //        Id = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        ReportId = table.Column<int>(type: "int", nullable: false),
            //        ApplicationId = table.Column<int>(type: "int", nullable: false),
            //        IsActive = table.Column<bool>(type: "bit", nullable: true),
            //        CreatedAt = table.Column<long>(type: "bigint", nullable: false),
            //        UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_ApplicationReportEntity", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_ApplicationReportEntity_Applications_ApplicationId",
            //            column: x => x.ApplicationId,
            //            principalTable: "Applications",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //        table.ForeignKey(
            //            name: "FK_ApplicationReportEntity_ReportUILabel_ReportId",
            //            column: x => x.ReportId,
            //            principalTable: "ReportUILabel",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateIndex(
            //    name: "IX_ReportUILabel_ApplicationEntityId",
            //    table: "ReportUILabel",
            //    column: "ApplicationEntityId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_ApplicationReportEntity_ApplicationId",
            //    table: "ApplicationReportEntity",
            //    column: "ApplicationId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_ApplicationReportEntity_ReportId",
            //    table: "ApplicationReportEntity",
            //    column: "ReportId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_ReportUILabel_Applications_ApplicationEntityId",
            //    table: "ReportUILabel",
            //    column: "ApplicationEntityId",
            //    principalTable: "Applications",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_ReportUILabel_Applications_ApplicationEntityId",
            //    table: "ReportUILabel");

            //migrationBuilder.DropTable(
            //    name: "ApplicationReportEntity");

            //migrationBuilder.DropIndex(
            //    name: "IX_ReportUILabel_ApplicationEntityId",
            //    table: "ReportUILabel");

            //migrationBuilder.DropColumn(
            //    name: "ApplicationEntityId",
            //    table: "ReportUILabel");

            //migrationBuilder.RenameColumn(
            //    name: "DataSourceId",
            //    table: "ReportUILabel",
            //    newName: "ApplicationId");

            //migrationBuilder.AddColumn<string>(
            //    name: "DataSource",
            //    table: "ReportUILabel",
            //    type: "nvarchar(max)",
            //    nullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_ReportUILabel_ApplicationId",
            //    table: "ReportUILabel",
            //    column: "ApplicationId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_ReportUILabel_Applications_ApplicationId",
            //    table: "ReportUILabel",
            //    column: "ApplicationId",
            //    principalTable: "Applications",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);
        }
    }
}
