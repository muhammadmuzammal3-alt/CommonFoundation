using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddedAutoIncrementInGlobalMessages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCGlobalMessages_tblTCColours_ColourId",
                table: "tblTCGlobalMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_tblTCGlobalMessages_tblTCGlobalCategories_GlobalCategoryId",
                table: "tblTCGlobalMessages");

            migrationBuilder.DropColumn(
                name: "GlobalMessageId",
                table: "tblTCGlobalMessages");

            migrationBuilder.AddColumn<long>(
                name: "Id",
                table: "tblTCGlobalMessages",
                type: "bigint",
                nullable: false,
                defaultValue: 0L)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCGlobalMessages",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCGlobalMessages",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCGlobalMessages",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblTCGlobalMessages",
                table: "tblTCGlobalMessages",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCOutOfOrderRulesDetails_GlobalMessageId",
                table: "tblTCOutOfOrderRulesDetails",
                column: "GlobalMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCMessageCatalogueMapping_GlobalMessageId",
                table: "tblTCMessageCatalogueMapping",
                column: "GlobalMessageId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonGlobalMessages_tblCommonColours",
                table: "tblTCGlobalMessages",
                column: "ColourId",
                principalTable: "tblTCColours",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonGlobalMessages_tblCommonGlobalCategories_GlobalCategoryId",
                table: "tblTCGlobalMessages",
                column: "GlobalCategoryId",
                principalTable: "tblTCGlobalCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonMessageCatalogueMapping_tblCommonGlobalMessages",
                table: "tblTCMessageCatalogueMapping",
                column: "GlobalMessageId",
                principalTable: "tblTCGlobalMessages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonOutOfOrderRulesDetails_tblCommonGlobalMessages",
                table: "tblTCOutOfOrderRulesDetails",
                column: "GlobalMessageId",
                principalTable: "tblTCGlobalMessages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonGlobalMessages_tblCommonColours",
                table: "tblTCGlobalMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonGlobalMessages_tblCommonGlobalCategories_GlobalCategoryId",
                table: "tblTCGlobalMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonMessageCatalogueMapping_tblCommonGlobalMessages",
                table: "tblTCMessageCatalogueMapping");

            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonOutOfOrderRulesDetails_tblCommonGlobalMessages",
                table: "tblTCOutOfOrderRulesDetails");

            migrationBuilder.DropIndex(
                name: "IX_tblTCOutOfOrderRulesDetails_GlobalMessageId",
                table: "tblTCOutOfOrderRulesDetails");

            migrationBuilder.DropIndex(
                name: "IX_tblTCMessageCatalogueMapping_GlobalMessageId",
                table: "tblTCMessageCatalogueMapping");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblTCGlobalMessages",
                table: "tblTCGlobalMessages");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "tblTCGlobalMessages");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCGlobalMessages");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCGlobalMessages");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCGlobalMessages");

            migrationBuilder.AddColumn<int>(
                name: "GlobalMessageId",
                table: "tblTCGlobalMessages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCGlobalMessages_tblTCColours_ColourId",
                table: "tblTCGlobalMessages",
                column: "ColourId",
                principalTable: "tblTCColours",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCGlobalMessages_tblTCGlobalCategories_GlobalCategoryId",
                table: "tblTCGlobalMessages",
                column: "GlobalCategoryId",
                principalTable: "tblTCGlobalCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
