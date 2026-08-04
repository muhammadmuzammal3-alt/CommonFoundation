using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedLocalizationStaticKeys4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists', 'Downtime Messages Lists', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_message_lists', 'Downtime Message Lists', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_short_description', 'Short Description', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_long_description', 'Long Description', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_list_details', 'List Details', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_list_setup', 'List Setup', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_categories_setup', 'Categories Setup', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_messages_setup', 'Messages Setup', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_organizations', 'Organizations', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_message_lists_add_message', 'Add Messages', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_message_lists_change_category', 'Change Category', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_message_lists_category', 'Category', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_message_lists_message_code', 'Message Code', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_message_lists_message', 'Message', '', '',1,0,0,0,38)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('select_global_message', 'Select Global Message', '', '',1,0,0,0,38)
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
