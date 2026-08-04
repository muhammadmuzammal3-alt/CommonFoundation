using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class ManyToManyRealationBetweenContactAndLocationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblCommonContactLocations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    ContactId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonContactLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonContactLocations_tblCommonContacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "tblCommonContacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonContactLocations_tblCommonLocations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "tblCommonLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonContactLocations_ContactId",
                table: "tblCommonContactLocations",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonContactLocations_LocationId",
                table: "tblCommonContactLocations",
                column: "LocationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblCommonContactLocations");
        }
    }
}
