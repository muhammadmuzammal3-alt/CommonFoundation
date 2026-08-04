using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Audit.Api.Migrations
{
    /// <summary>
    /// The initialstructure.
    /// </summary>
    public partial class initialstructure : Migration
    {
        /// <summary>
        /// Ups the.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder.</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Audits",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsActive = table.Column<bool>(nullable: false, defaultValue: true),
                    CreatedAt = table.Column<long>(nullable: false),
                    UpdatedAt = table.Column<long>(nullable: false),
                    AuditDateTimeUtc = table.Column<long>(nullable: false),
                    AuditType = table.Column<string>(maxLength: 30, nullable: false),
                    AuditUser = table.Column<string>(maxLength: 50, nullable: false),
                    TableName = table.Column<string>(nullable: false),
                    KeyValues = table.Column<string>(nullable: false),
                    OldValues = table.Column<string>(nullable: false),
                    NewValues = table.Column<string>(nullable: false),
                    ChangedColumns = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Audits", x => x.Id);
                });
        }

        /// <summary>
        /// Downs the.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder.</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Audits");
        }
    }
}
