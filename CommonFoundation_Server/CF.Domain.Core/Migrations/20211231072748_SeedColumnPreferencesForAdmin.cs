using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedColumnPreferencesForAdmin : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO [ColumnPreferences] ([UserId], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt])
                SELECT 1, sc.ScreenId, sc.ColumnName, sc.IsActive, 0, 0
                FROM [ScreenColumns] sc
                where cast(sc.ScreenId as varchar) + '-' + sc.ColumnName not in (
	                select cast(cp.ScreenId as varchar) + '-' + cp.ColumnName 
	                from ColumnPreferences cp where cp.UserId = 1
                ) 
                order by sc.ScreenId, sc.DefaultOrder
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
