using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class ChangeFieldNameInDTGlobalMsgs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
        //    migrationBuilder.DropForeignKey(
        //        name: "FK_tblTCGlobalMessages_DowntimeCategoryGlobalMessages_DowntimeCategoryGlobalMessagesEntityId",
        //        table: "tblTCGlobalMessages");

        //    migrationBuilder.DropIndex(
        //        name: "IX_tblTCGlobalMessages_DowntimeCategoryGlobalMessagesEntityId",
        //        table: "tblTCGlobalMessages");

        //    migrationBuilder.DropColumn(
        //        name: "DowntimeCategoryGlobalMessagesEntityId",
        //        table: "tblTCGlobalMessages");

        //    migrationBuilder.CreateIndex(
        //        name: "IX_DowntimeCategoryGlobalMessages_GlobalMessageId",
        //        table: "DowntimeCategoryGlobalMessages",
        //        column: "GlobalMessageId");

        //    migrationBuilder.AddForeignKey(
        //        name: "FK_DowntimeCategoryGlobalMessages_tblTCGlobalMessages_GlobalMessageId",
        //        table: "DowntimeCategoryGlobalMessages",
        //        column: "GlobalMessageId",
        //        principalTable: "tblTCGlobalMessages",
        //        principalColumn: "Id",
        //        onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_DowntimeCategoryGlobalMessages_tblTCGlobalMessages_GlobalMessageId",
            //    table: "DowntimeCategoryGlobalMessages");

            //migrationBuilder.DropIndex(
            //    name: "IX_DowntimeCategoryGlobalMessages_GlobalMessageId",
            //    table: "DowntimeCategoryGlobalMessages");

            //migrationBuilder.AddColumn<long>(
            //    name: "DowntimeCategoryGlobalMessagesEntityId",
            //    table: "tblTCGlobalMessages",
            //    type: "bigint",
            //    nullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_tblTCGlobalMessages_DowntimeCategoryGlobalMessagesEntityId",
            //    table: "tblTCGlobalMessages",
            //    column: "DowntimeCategoryGlobalMessagesEntityId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_tblTCGlobalMessages_DowntimeCategoryGlobalMessages_DowntimeCategoryGlobalMessagesEntityId",
            //    table: "tblTCGlobalMessages",
            //    column: "DowntimeCategoryGlobalMessagesEntityId",
            //    principalTable: "DowntimeCategoryGlobalMessages",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);
        }
    }
}
