using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedLocalizationStaticKeys3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_card_network','Network','','',1,0,0,0,35)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_card_delivered_transactions','Delivered Transactions','','',1,0,0,0,35)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_card_collected_by_card_in_total','Collected By Card In Total','','',1,0,0,0,35)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_transactions','Daily Requested Transactions','','',1,0,0,0,36)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_network','Network','','',1,0,0,0,36)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_not_processed','Not Processed','','',1,0,0,0,36)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_in_process','In Process','','',1,0,0,0,36)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_canceled_by_user','Canceled By User','','',1,0,0,0,36)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_canceled_by_timeout','Canceled By Timeout','','',1,0,0,0,36)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_wait_for_delivery','Wait For Delivery','','',1,0,0,0,36)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_completed','Completed','','',1,0,0,0,36)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_refused','Refused','','',1,0,0,0,36)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_unknown','Unknown','','',1,0,0,0,36)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('order_status','Order Status','','',1,0,0,0,null)


            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
