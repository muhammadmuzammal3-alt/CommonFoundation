using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class ManyToManyRealationBetweenContactAndTypesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblCommonContactContactTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContactTypeId = table.Column<int>(type: "int", nullable: false),
                    ContactId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonContactContactTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonContactContactTypes_tblCommonContacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "tblCommonContacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonContactContactTypes_tblCommonContactTypes_ContactTypeId",
                        column: x => x.ContactTypeId,
                        principalTable: "tblCommonContactTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonContactContactTypes_ContactId",
                table: "tblCommonContactContactTypes",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonContactContactTypes_ContactTypeId",
                table: "tblCommonContactContactTypes",
                column: "ContactTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblCommonContactContactTypes");
        }
    }
}
