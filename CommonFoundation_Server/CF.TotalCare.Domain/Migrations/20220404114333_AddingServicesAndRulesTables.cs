using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingServicesAndRulesTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblTCServices",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCServices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblTCServicesRules",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RuleName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServiceId = table.Column<long>(type: "bigint", nullable: false),
                    MessageRelation = table.Column<short>(type: "smallint", nullable: false),
                    ServicesId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCServicesRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTCServicesRules_tblTCServices_ServicesId",
                        column: x => x.ServicesId,
                        principalTable: "tblTCServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCServicesServicePointGroups",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceId = table.Column<long>(type: "bigint", nullable: false),
                    ServicePointGroupId = table.Column<long>(type: "bigint", nullable: false),
                    IsCritical = table.Column<short>(type: "smallint", nullable: false),
                    ServicesId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCServicesServicePointGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTCServicesServicePointGroups_tblTCServices_ServicesId",
                        column: x => x.ServicesId,
                        principalTable: "tblTCServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCServicesServicePoints",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceId = table.Column<long>(type: "bigint", nullable: false),
                    ServicePointId = table.Column<long>(type: "bigint", nullable: false),
                    IsCritical = table.Column<short>(type: "smallint", nullable: false),
                    ServicesId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCServicesServicePoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTCServicesServicePoints_tblTCServices_ServicesId",
                        column: x => x.ServicesId,
                        principalTable: "tblTCServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCServicesRulesMessageCategories",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RuleId = table.Column<long>(type: "bigint", nullable: false),
                    ServicesRulesId = table.Column<long>(type: "bigint", nullable: true),
                    MessageCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    GlobalCategoryId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCServicesRulesMessageCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTCServicesRulesMessageCategories_tblTCGlobalCategories_GlobalCategoryId",
                        column: x => x.GlobalCategoryId,
                        principalTable: "tblTCGlobalCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblTCServicesRulesMessageCategories_tblTCServicesRules_ServicesRulesId",
                        column: x => x.ServicesRulesId,
                        principalTable: "tblTCServicesRules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCServicesRulesMessages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RuleId = table.Column<long>(type: "bigint", nullable: false),
                    ServicesRulesId = table.Column<long>(type: "bigint", nullable: true),
                    MessageId = table.Column<long>(type: "bigint", nullable: false),
                    GlobalMessageId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCServicesRulesMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTCServicesRulesMessages_tblTCGlobalMessages_GlobalMessageId",
                        column: x => x.GlobalMessageId,
                        principalTable: "tblTCGlobalMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblTCServicesRulesMessages_tblTCServicesRules_ServicesRulesId",
                        column: x => x.ServicesRulesId,
                        principalTable: "tblTCServicesRules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesRules_ServicesId",
                table: "tblTCServicesRules",
                column: "ServicesId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesRulesMessageCategories_GlobalCategoryId",
                table: "tblTCServicesRulesMessageCategories",
                column: "GlobalCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesRulesMessageCategories_ServicesRulesId",
                table: "tblTCServicesRulesMessageCategories",
                column: "ServicesRulesId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesRulesMessages_GlobalMessageId",
                table: "tblTCServicesRulesMessages",
                column: "GlobalMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesRulesMessages_ServicesRulesId",
                table: "tblTCServicesRulesMessages",
                column: "ServicesRulesId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesServicePointGroups_ServicesId",
                table: "tblTCServicesServicePointGroups",
                column: "ServicesId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesServicePoints_ServicesId",
                table: "tblTCServicesServicePoints",
                column: "ServicesId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTCServicesRulesMessageCategories");

            migrationBuilder.DropTable(
                name: "tblTCServicesRulesMessages");

            migrationBuilder.DropTable(
                name: "tblTCServicesServicePointGroups");

            migrationBuilder.DropTable(
                name: "tblTCServicesServicePoints");

            migrationBuilder.DropTable(
                name: "tblTCServicesRules");

            migrationBuilder.DropTable(
                name: "tblTCServices");
        }
    }
}
