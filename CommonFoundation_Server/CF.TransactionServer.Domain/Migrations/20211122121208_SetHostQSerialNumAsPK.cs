using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TransactionServer.Domain.Migrations
{
    public partial class SetHostQSerialNumAsPK : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddPrimaryKey(
                name: "PK_HOSTQ",
                table: "HOSTQ",
                column: "SERIALNUM");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_HOSTQ",
                table: "HOSTQ");
        }
    }
}
