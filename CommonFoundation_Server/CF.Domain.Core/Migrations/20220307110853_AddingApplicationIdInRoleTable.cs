using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class AddingApplicationIdInRoleTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DefaultApplicationId",
                table: "Roles",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_DefaultApplicationId",
                table: "Roles",
                column: "DefaultApplicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Roles_Applications_DefaultApplicationId",
                table: "Roles",
                column: "DefaultApplicationId",
                principalTable: "Applications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql(@"
                UPDATE Roles SET DefaultApplicationId = 1;

            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Roles_Applications_DefaultApplicationId",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Roles_DefaultApplicationId",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "DefaultApplicationId",
                table: "Roles");
        }
    }
}
