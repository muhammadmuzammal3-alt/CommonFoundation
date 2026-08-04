using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class ManyToManyRealationBetweenContactAndOrganizationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblCommonContactOrganizations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    ContactId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonContactOrganizations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonContactOrganizations_tblCommonContacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "tblCommonContacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonContactOrganizations_tblCommonOrganizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "tblCommonOrganizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonContactOrganizations_ContactId",
                table: "tblCommonContactOrganizations",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonContactOrganizations_OrganizationId",
                table: "tblCommonContactOrganizations",
                column: "OrganizationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblCommonContactOrganizations");
        }
    }
}
