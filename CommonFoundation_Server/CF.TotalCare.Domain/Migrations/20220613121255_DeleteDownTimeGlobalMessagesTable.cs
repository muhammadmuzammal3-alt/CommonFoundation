using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class DeleteDownTimeGlobalMessagesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF (OBJECT_ID('dbo.FK_DowntimeCategoryGlobalMessages_DowntimeCategorySetup_DowntimeCategorySetupId', 'F') IS NOT NULL)
BEGIN
    ALTER TABLE dbo.DowntimeCategoryGlobalMessages DROP CONSTRAINT FK_DowntimeCategoryGlobalMessages_DowntimeCategorySetup_DowntimeCategorySetupId
END

IF (OBJECT_ID('dbo.FK_DowntimeCategoryGlobalMessages_tblTCGlobalMessages_GlobalMessageId', 'F') IS NOT NULL)
BEGIN
    ALTER TABLE dbo.DowntimeCategoryGlobalMessages DROP CONSTRAINT FK_DowntimeCategoryGlobalMessages_tblTCGlobalMessages_GlobalMessageId
END

IF (OBJECT_ID('dbo.FK_tblTCGlobalMessages_DowntimeCategoryGlobalMessages_DowntimeCategoryGlobalMessagesEntityId', 'F') IS NOT NULL)
BEGIN
    ALTER TABLE dbo.tblTCGlobalMessages DROP CONSTRAINT FK_tblTCGlobalMessages_DowntimeCategoryGlobalMessages_DowntimeCategoryGlobalMessagesEntityId
END

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DowntimeCategoryGlobalMessages]') AND type in (N'U'))
	DROP TABLE [dbo].[DowntimeCategoryGlobalMessages]
GO
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DowntimeCategoryGlobalMessages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    DowntimeCategorySetupId = table.Column<long>(type: "bigint", nullable: false),
                    GlobalMessageId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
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
    }
}
