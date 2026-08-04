using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class SeedingDataInViewTypeTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TblTcviewTypes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1L, "Condensed" },
                    { 2L, "Detailed" },
                    { 3L, "Icon" },
                    { 4L, "Google" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TblTcviewTypes",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "TblTcviewTypes",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "TblTcviewTypes",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "TblTcviewTypes",
                keyColumn: "Id",
                keyValue: 4L);
        }
    }
}
