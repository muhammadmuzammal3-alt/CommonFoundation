using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingStaticTranslations2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
    INSERT [CommonFoundation].[dbo].[tblCommonLocalizations] ([Key]
                              ,[English]
                              ,[Greek]
                              ,[IsActive]
                              ,[CreatedAt]
                              ,[UpdatedAt]
                              ,[IsConfigurationalData]) VALUES 
            ('daily_transactions','Daily Transactions','',1,0,0,0),
            ('daily_card_payment_transactions','Daily Card Payment Transactions','',1,0,0,0),
            ('daily_requested_transactions', 'Daily Requested Transactions', '', 1, 0, 0, 0),
            ('daily_dispensed_pieces_per_denomination', 'Daily Dispensed Pieces per denomination', '', 1, 0, 0, 0),
            ('total_delivered_transactions','Total Delivered Transactions','',1,0,0,0),
            ('prepaid_transactions','Prepaid Transactions','',1,0,0,0),
            ('payment_transactions', 'Payment Transactions', '', 1, 0, 0, 0),
            ('cash_transactions', 'Cash Transactions', '', 1, 0, 0, 0),

            ('collected_by_cash','Collected By Cash','',1,0,0,0),
            ('card_transactions','Card Transactions','',1,0,0,0),
            ('collected_by_card', 'Collected By Card', '', 1, 0, 0, 0),
            ('network', 'Network', '', 1, 0, 0, 0)
                            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
