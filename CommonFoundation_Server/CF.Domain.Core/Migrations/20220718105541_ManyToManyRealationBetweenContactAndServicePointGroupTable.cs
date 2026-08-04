using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class ManyToManyRealationBetweenContactAndServicePointGroupTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblCommonContactServicePointGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServicePointGroupId = table.Column<int>(type: "int", nullable: false),
                    ContactId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonContactServicePointGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonContactServicePointGroups_tblCommonContacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "tblCommonContacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonContactServicePointGroups_tblCommonServicePointGroups_ServicePointGroupId",
                        column: x => x.ServicePointGroupId,
                        principalTable: "tblCommonServicePointGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonContactServicePointGroups_ContactId",
                table: "tblCommonContactServicePointGroups",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonContactServicePointGroups_ServicePointGroupId",
                table: "tblCommonContactServicePointGroups",
                column: "ServicePointGroupId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblCommonContactServicePointGroups");
        }
    }
}
