using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingConsoleAndOperationalStatusTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "tblCommonServicePoints");

            migrationBuilder.CreateTable(
                name: "TblTcoperationalStatuses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblTcoperationalStatuses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TblTconsoles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddToDashboard = table.Column<bool>(type: "bit", nullable: false),
                    OperationalStatusId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblTconsoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TblTconsoles_TblTcoperationalStatuses_OperationalStatusId",
                        column: x => x.OperationalStatusId,
                        principalTable: "TblTcoperationalStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TblTconsoles_OperationalStatusId",
                table: "TblTconsoles",
                column: "OperationalStatusId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblTconsoles");

            migrationBuilder.DropTable(
                name: "TblTcoperationalStatuses");

            //migrationBuilder.CreateTable(
            //    name: "tblCommonServicePoints",
            //    columns: table => new
            //    {
            //        Id = table.Column<int>(type: "int", nullable: false),
            //        Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
            //        CreatedAt = table.Column<long>(type: "bigint", nullable: false),
            //        IsActive = table.Column<bool>(type: "bit", nullable: true),
            //        Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
            //        UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_tblCommonServicePoints", x => x.Id);
            //    });
        }
    }
}
