using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateScreenElementsNames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"

UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'btn_submit' WHERE [Id] = 360;

UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_service_points' WHERE [Id] = 386;

UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'btn_filter' WHERE [Id] = 387;

UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'btn_submit' WHERE [Id] = 388;

UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid' WHERE [Id] = 390;

UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_add_button' WHERE [Id] = 391;

UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_export_excel' WHERE [Id] = 392;

UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_export_pdf' WHERE [Id] = 393;

UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_export_csv' WHERE [Id] = 394;

UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_export_csv' WHERE [Id] = 417;

UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'action_manually_closed' WHERE [Id] = 465;

UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'action_repost' WHERE [Id] = 466;

UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_export_csv' WHERE [Id] = 468;


");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
