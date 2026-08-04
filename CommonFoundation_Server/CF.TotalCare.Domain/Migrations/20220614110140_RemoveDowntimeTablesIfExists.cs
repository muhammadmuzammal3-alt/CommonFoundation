using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class RemoveDowntimeTablesIfExists : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ConsoleGlobalCategoryMapping]') AND type in (N'U'))
DROP TABLE [dbo].[ConsoleGlobalCategoryMapping]
GO

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ConsoleGlobalMessageMapping]') AND type in (N'U'))
DROP TABLE [dbo].[ConsoleGlobalMessageMapping]
GO

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ConsoleOperationalStatusMapping]') AND type in (N'U'))
DROP TABLE [dbo].[ConsoleOperationalStatusMapping]
GO               
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
