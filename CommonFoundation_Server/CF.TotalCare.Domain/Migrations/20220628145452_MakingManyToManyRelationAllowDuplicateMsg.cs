using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class MakingManyToManyRelationAllowDuplicateMsg : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllowDuplicateMsg",
                table: "tblTCMessageCatalogueMapping");

            migrationBuilder.AddColumn<long>(
                name: "AllowDuplicateMsgId",
                table: "tblTCMessageCatalogueMapping",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.Sql(@"
                UPDATE tblTCMessageCatalogueMapping SET AllowDuplicateMsgId = 1;

            ");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCMessageCatalogueMapping_AllowDuplicateMsgId",
                table: "tblTCMessageCatalogueMapping",
                column: "AllowDuplicateMsgId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCMessageCatalogueMapping_tblTcAllowDuplicateMsgs_AllowDuplicateMsgId",
                table: "tblTCMessageCatalogueMapping",
                column: "AllowDuplicateMsgId",
                principalTable: "tblTcAllowDuplicateMsgs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCMessageCatalogueMapping_tblTcAllowDuplicateMsgs_AllowDuplicateMsgId",
                table: "tblTCMessageCatalogueMapping");

            migrationBuilder.DropIndex(
                name: "IX_tblTCMessageCatalogueMapping_AllowDuplicateMsgId",
                table: "tblTCMessageCatalogueMapping");

            migrationBuilder.DropColumn(
                name: "AllowDuplicateMsgId",
                table: "tblTCMessageCatalogueMapping");

            migrationBuilder.AddColumn<byte>(
                name: "AllowDuplicateMsg",
                table: "tblTCMessageCatalogueMapping",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0,
                comment: "0: never, 1: only if description is deferent, 2: allways");
        }
    }
}
