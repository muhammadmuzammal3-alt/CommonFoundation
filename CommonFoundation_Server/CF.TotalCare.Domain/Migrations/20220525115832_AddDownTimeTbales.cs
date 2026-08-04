using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddDownTimeTbales : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DowntimeMessageCategory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShortDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LongDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DowntimeMessageCategory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DowntimeCategorySetup",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    DowntimeMessageCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DowntimeCategorySetup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DowntimeCategorySetup_DowntimeCategorySetup_ParentId",
                        column: x => x.ParentId,
                        principalTable: "DowntimeCategorySetup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DowntimeCategorySetup_DowntimeMessageCategory_DowntimeMessageCategoryId",
                        column: x => x.DowntimeMessageCategoryId,
                        principalTable: "DowntimeMessageCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DowntimeMessageOrganizations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DowntimeMessageCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    OrganizationId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DowntimeMessageOrganizations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DowntimeMessageOrganizations_DowntimeMessageCategory_DowntimeMessageCategoryId",
                        column: x => x.DowntimeMessageCategoryId,
                        principalTable: "DowntimeMessageCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DowntimeCategorySetup_DowntimeMessageCategoryId",
                table: "DowntimeCategorySetup",
                column: "DowntimeMessageCategoryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DowntimeCategorySetup_ParentId",
                table: "DowntimeCategorySetup",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_DowntimeMessageOrganizations_DowntimeMessageCategoryId",
                table: "DowntimeMessageOrganizations",
                column: "DowntimeMessageCategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DowntimeCategorySetup");

            migrationBuilder.DropTable(
                name: "DowntimeMessageOrganizations");

            migrationBuilder.DropTable(
                name: "DowntimeMessageCategory");
        }
    }
}
