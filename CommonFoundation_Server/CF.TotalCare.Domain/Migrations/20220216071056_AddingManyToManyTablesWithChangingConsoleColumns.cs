using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingManyToManyTablesWithChangingConsoleColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "TblTconsoles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "TblTconsoles",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<long>(
                name: "NoOfServicePointsApplied",
                table: "TblTconsoles",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "tblTCConsoleGlobalCategoryMapping",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConsoleId = table.Column<long>(type: "bigint", nullable: false),
                    GlobalCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCConsoleGlobalCategoryMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTCConsoleGlobalCategoryMapping_tblTCGlobalCategories_GlobalCategoryId",
                        column: x => x.GlobalCategoryId,
                        principalTable: "tblTCGlobalCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTCConsoleGlobalCategoryMapping_TblTconsoles_ConsoleId",
                        column: x => x.ConsoleId,
                        principalTable: "TblTconsoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblTCConsoleGlobalMessageMapping",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConsoleId = table.Column<long>(type: "bigint", nullable: false),
                    GlobalMessageId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCConsoleGlobalMessageMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTCConsoleGlobalMessageMapping_tblTCGlobalMessages_GlobalMessageId",
                        column: x => x.GlobalMessageId,
                        principalTable: "tblTCGlobalMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTCConsoleGlobalMessageMapping_TblTconsoles_ConsoleId",
                        column: x => x.ConsoleId,
                        principalTable: "TblTconsoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblTCConsoleLocation",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConsoleId = table.Column<long>(type: "bigint", nullable: false),
                    LocationId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCConsoleLocation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTCConsoleLocation_TblTconsoles_ConsoleId",
                        column: x => x.ConsoleId,
                        principalTable: "TblTconsoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblTCConsoleOperationalStatusMapping",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConsoleId = table.Column<long>(type: "bigint", nullable: false),
                    OperationalStatusId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCConsoleOperationalStatusMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTCConsoleOperationalStatusMapping_TblTconsoles_ConsoleId",
                        column: x => x.ConsoleId,
                        principalTable: "TblTconsoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTCConsoleOperationalStatusMapping_TblTcoperationalStatuses_OperationalStatusId",
                        column: x => x.OperationalStatusId,
                        principalTable: "TblTcoperationalStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblTCConsoleServicePoint",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConsoleId = table.Column<long>(type: "bigint", nullable: false),
                    ServicePointId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCConsoleServicePoint", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTCConsoleServicePoint_TblTconsoles_ConsoleId",
                        column: x => x.ConsoleId,
                        principalTable: "TblTconsoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblTCConsoleServicePointGroup",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConsoleId = table.Column<long>(type: "bigint", nullable: false),
                    ServicePointGroupId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCConsoleServicePointGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTCConsoleServicePointGroup_TblTconsoles_ConsoleId",
                        column: x => x.ConsoleId,
                        principalTable: "TblTconsoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTCConsoleGlobalCategoryMapping_ConsoleId",
                table: "tblTCConsoleGlobalCategoryMapping",
                column: "ConsoleId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCConsoleGlobalCategoryMapping_GlobalCategoryId",
                table: "tblTCConsoleGlobalCategoryMapping",
                column: "GlobalCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCConsoleGlobalMessageMapping_ConsoleId",
                table: "tblTCConsoleGlobalMessageMapping",
                column: "ConsoleId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCConsoleGlobalMessageMapping_GlobalMessageId",
                table: "tblTCConsoleGlobalMessageMapping",
                column: "GlobalMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCConsoleLocation_ConsoleId",
                table: "tblTCConsoleLocation",
                column: "ConsoleId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCConsoleOperationalStatusMapping_ConsoleId",
                table: "tblTCConsoleOperationalStatusMapping",
                column: "ConsoleId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCConsoleOperationalStatusMapping_OperationalStatusId",
                table: "tblTCConsoleOperationalStatusMapping",
                column: "OperationalStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCConsoleServicePoint_ConsoleId",
                table: "tblTCConsoleServicePoint",
                column: "ConsoleId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCConsoleServicePointGroup_ConsoleId",
                table: "tblTCConsoleServicePointGroup",
                column: "ConsoleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTCConsoleGlobalCategoryMapping");

            migrationBuilder.DropTable(
                name: "tblTCConsoleGlobalMessageMapping");

            migrationBuilder.DropTable(
                name: "tblTCConsoleLocation");

            migrationBuilder.DropTable(
                name: "tblTCConsoleOperationalStatusMapping");

            migrationBuilder.DropTable(
                name: "tblTCConsoleServicePoint");

            migrationBuilder.DropTable(
                name: "tblTCConsoleServicePointGroup");

            migrationBuilder.DropColumn(
                name: "NoOfServicePointsApplied",
                table: "TblTconsoles");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "TblTconsoles",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "TblTconsoles",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);
        }
    }
}
