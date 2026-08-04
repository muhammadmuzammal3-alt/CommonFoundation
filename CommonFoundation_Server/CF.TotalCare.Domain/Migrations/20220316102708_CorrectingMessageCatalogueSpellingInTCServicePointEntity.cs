using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CorrectingMessageCatalogueSpellingInTCServicePointEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MessageCatalogeId",
                table: "tblTCServicePoints",
                newName: "MessageCatalogueId");

            migrationBuilder.RenameIndex(
                name: "IX_tblTCServicePoints_MessageCatalogeId",
                table: "tblTCServicePoints",
                newName: "IX_tblTCServicePoints_MessageCatalogueId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MessageCatalogueId",
                table: "tblTCServicePoints",
                newName: "MessageCatalogeId");

            migrationBuilder.RenameIndex(
                name: "IX_tblTCServicePoints_MessageCatalogueId",
                table: "tblTCServicePoints",
                newName: "IX_tblTCServicePoints_MessageCatalogeId");
        }
    }
}
