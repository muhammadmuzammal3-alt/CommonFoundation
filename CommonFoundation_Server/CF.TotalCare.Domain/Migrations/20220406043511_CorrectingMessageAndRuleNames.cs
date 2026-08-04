using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CorrectingMessageAndRuleNames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesRulesMessageCategories_tblTCServicesRules_ServicesRulesId",
                table: "tblTCServicesRulesMessageCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesRulesMessages_tblTCGlobalMessages_GlobalMessageId",
                table: "tblTCServicesRulesMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesRulesMessages_tblTCServicesRules_ServicesRulesId",
                table: "tblTCServicesRulesMessages");

            migrationBuilder.DropIndex(
                name: "IX_tblTCServicesRulesMessages_GlobalMessageId",
                table: "tblTCServicesRulesMessages");

            migrationBuilder.DropIndex(
                name: "IX_tblTCServicesRulesMessages_ServicesRulesId",
                table: "tblTCServicesRulesMessages");

            migrationBuilder.DropIndex(
                name: "IX_tblTCServicesRulesMessageCategories_ServicesRulesId",
                table: "tblTCServicesRulesMessageCategories");

            migrationBuilder.DropColumn(
                name: "GlobalMessageId",
                table: "tblTCServicesRulesMessages");

            migrationBuilder.DropColumn(
                name: "ServicesRulesId",
                table: "tblTCServicesRulesMessages");

            migrationBuilder.DropColumn(
                name: "ServicesRulesId",
                table: "tblTCServicesRulesMessageCategories");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesRulesMessages_MessageId",
                table: "tblTCServicesRulesMessages",
                column: "MessageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesRulesMessages_RuleId",
                table: "tblTCServicesRulesMessages",
                column: "RuleId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesRulesMessageCategories_RuleId",
                table: "tblTCServicesRulesMessageCategories",
                column: "RuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesRulesMessageCategories_tblTCServicesRules_RuleId",
                table: "tblTCServicesRulesMessageCategories",
                column: "RuleId",
                principalTable: "tblTCServicesRules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesRulesMessages_tblTCGlobalMessages_MessageId",
                table: "tblTCServicesRulesMessages",
                column: "MessageId",
                principalTable: "tblTCGlobalMessages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesRulesMessages_tblTCServicesRules_RuleId",
                table: "tblTCServicesRulesMessages",
                column: "RuleId",
                principalTable: "tblTCServicesRules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesRulesMessageCategories_tblTCServicesRules_RuleId",
                table: "tblTCServicesRulesMessageCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesRulesMessages_tblTCGlobalMessages_MessageId",
                table: "tblTCServicesRulesMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesRulesMessages_tblTCServicesRules_RuleId",
                table: "tblTCServicesRulesMessages");

            migrationBuilder.DropIndex(
                name: "IX_tblTCServicesRulesMessages_MessageId",
                table: "tblTCServicesRulesMessages");

            migrationBuilder.DropIndex(
                name: "IX_tblTCServicesRulesMessages_RuleId",
                table: "tblTCServicesRulesMessages");

            migrationBuilder.DropIndex(
                name: "IX_tblTCServicesRulesMessageCategories_RuleId",
                table: "tblTCServicesRulesMessageCategories");

            migrationBuilder.AddColumn<long>(
                name: "GlobalMessageId",
                table: "tblTCServicesRulesMessages",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ServicesRulesId",
                table: "tblTCServicesRulesMessages",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ServicesRulesId",
                table: "tblTCServicesRulesMessageCategories",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesRulesMessages_GlobalMessageId",
                table: "tblTCServicesRulesMessages",
                column: "GlobalMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesRulesMessages_ServicesRulesId",
                table: "tblTCServicesRulesMessages",
                column: "ServicesRulesId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesRulesMessageCategories_ServicesRulesId",
                table: "tblTCServicesRulesMessageCategories",
                column: "ServicesRulesId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesRulesMessageCategories_tblTCServicesRules_ServicesRulesId",
                table: "tblTCServicesRulesMessageCategories",
                column: "ServicesRulesId",
                principalTable: "tblTCServicesRules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesRulesMessages_tblTCGlobalMessages_GlobalMessageId",
                table: "tblTCServicesRulesMessages",
                column: "GlobalMessageId",
                principalTable: "tblTCGlobalMessages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesRulesMessages_tblTCServicesRules_ServicesRulesId",
                table: "tblTCServicesRulesMessages",
                column: "ServicesRulesId",
                principalTable: "tblTCServicesRules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
