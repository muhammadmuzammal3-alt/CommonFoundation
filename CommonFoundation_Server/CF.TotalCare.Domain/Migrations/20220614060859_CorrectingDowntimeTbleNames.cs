using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CorrectingDowntimeTbleNames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DowntimeCategorySetup_DowntimeCategorySetup_ParentId",
                table: "DowntimeCategorySetup");

            migrationBuilder.DropForeignKey(
                name: "FK_DowntimeCategorySetup_DowntimeMessageCategory_DowntimeMessageCategoryId",
                table: "DowntimeCategorySetup");

            migrationBuilder.DropForeignKey(
                name: "FK_DowntimeMessageOrganizations_DowntimeMessageCategory_DowntimeMessageCategoryId",
                table: "DowntimeMessageOrganizations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DowntimeMessageOrganizations",
                table: "DowntimeMessageOrganizations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DowntimeMessageCategory",
                table: "DowntimeMessageCategory");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DowntimeCategorySetup",
                table: "DowntimeCategorySetup");

            migrationBuilder.RenameTable(
                name: "DowntimeMessageOrganizations",
                newName: "tblTcDowntimeMessageOrganizations");

            migrationBuilder.RenameTable(
                name: "DowntimeMessageCategory",
                newName: "tblTcDowntimeMessageCategory");

            migrationBuilder.RenameTable(
                name: "DowntimeCategorySetup",
                newName: "tblTcDowntimeCategorySetup");

            migrationBuilder.RenameIndex(
                name: "IX_DowntimeMessageOrganizations_DowntimeMessageCategoryId",
                table: "tblTcDowntimeMessageOrganizations",
                newName: "IX_tblTcDowntimeMessageOrganizations_DowntimeMessageCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_DowntimeCategorySetup_ParentId",
                table: "tblTcDowntimeCategorySetup",
                newName: "IX_tblTcDowntimeCategorySetup_ParentId");

            migrationBuilder.RenameIndex(
                name: "IX_DowntimeCategorySetup_DowntimeMessageCategoryId",
                table: "tblTcDowntimeCategorySetup",
                newName: "IX_tblTcDowntimeCategorySetup_DowntimeMessageCategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblTcDowntimeMessageOrganizations",
                table: "tblTcDowntimeMessageOrganizations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblTcDowntimeMessageCategory",
                table: "tblTcDowntimeMessageCategory",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblTcDowntimeCategorySetup",
                table: "tblTcDowntimeCategorySetup",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcDowntimeCategorySetup_tblTcDowntimeCategorySetup_ParentId",
                table: "tblTcDowntimeCategorySetup",
                column: "ParentId",
                principalTable: "tblTcDowntimeCategorySetup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcDowntimeCategorySetup_tblTcDowntimeMessageCategory_DowntimeMessageCategoryId",
                table: "tblTcDowntimeCategorySetup",
                column: "DowntimeMessageCategoryId",
                principalTable: "tblTcDowntimeMessageCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcDowntimeMessageOrganizations_tblTcDowntimeMessageCategory_DowntimeMessageCategoryId",
                table: "tblTcDowntimeMessageOrganizations",
                column: "DowntimeMessageCategoryId",
                principalTable: "tblTcDowntimeMessageCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcDowntimeCategorySetup_tblTcDowntimeCategorySetup_ParentId",
                table: "tblTcDowntimeCategorySetup");

            migrationBuilder.DropForeignKey(
                name: "FK_tblTcDowntimeCategorySetup_tblTcDowntimeMessageCategory_DowntimeMessageCategoryId",
                table: "tblTcDowntimeCategorySetup");

            migrationBuilder.DropForeignKey(
                name: "FK_tblTcDowntimeMessageOrganizations_tblTcDowntimeMessageCategory_DowntimeMessageCategoryId",
                table: "tblTcDowntimeMessageOrganizations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblTcDowntimeMessageOrganizations",
                table: "tblTcDowntimeMessageOrganizations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblTcDowntimeMessageCategory",
                table: "tblTcDowntimeMessageCategory");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblTcDowntimeCategorySetup",
                table: "tblTcDowntimeCategorySetup");

            migrationBuilder.RenameTable(
                name: "tblTcDowntimeMessageOrganizations",
                newName: "DowntimeMessageOrganizations");

            migrationBuilder.RenameTable(
                name: "tblTcDowntimeMessageCategory",
                newName: "DowntimeMessageCategory");

            migrationBuilder.RenameTable(
                name: "tblTcDowntimeCategorySetup",
                newName: "DowntimeCategorySetup");

            migrationBuilder.RenameIndex(
                name: "IX_tblTcDowntimeMessageOrganizations_DowntimeMessageCategoryId",
                table: "DowntimeMessageOrganizations",
                newName: "IX_DowntimeMessageOrganizations_DowntimeMessageCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_tblTcDowntimeCategorySetup_ParentId",
                table: "DowntimeCategorySetup",
                newName: "IX_DowntimeCategorySetup_ParentId");

            migrationBuilder.RenameIndex(
                name: "IX_tblTcDowntimeCategorySetup_DowntimeMessageCategoryId",
                table: "DowntimeCategorySetup",
                newName: "IX_DowntimeCategorySetup_DowntimeMessageCategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DowntimeMessageOrganizations",
                table: "DowntimeMessageOrganizations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DowntimeMessageCategory",
                table: "DowntimeMessageCategory",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DowntimeCategorySetup",
                table: "DowntimeCategorySetup",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DowntimeCategorySetup_DowntimeCategorySetup_ParentId",
                table: "DowntimeCategorySetup",
                column: "ParentId",
                principalTable: "DowntimeCategorySetup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DowntimeCategorySetup_DowntimeMessageCategory_DowntimeMessageCategoryId",
                table: "DowntimeCategorySetup",
                column: "DowntimeMessageCategoryId",
                principalTable: "DowntimeMessageCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DowntimeMessageOrganizations_DowntimeMessageCategory_DowntimeMessageCategoryId",
                table: "DowntimeMessageOrganizations",
                column: "DowntimeMessageCategoryId",
                principalTable: "DowntimeMessageCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
