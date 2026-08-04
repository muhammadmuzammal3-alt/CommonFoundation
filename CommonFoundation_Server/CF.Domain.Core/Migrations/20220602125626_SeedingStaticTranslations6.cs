using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingStaticTranslations6 : Migration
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
            ('transaction_type','Transaction Type','Transaction Type',1,0,0,0),
            ('store','Store','Κατάστημα',1,0,0,0),
            ('pickup_terminal','Pickup Terminal','Τερματικό παραλαβής',1,0,0,0),
            ('payment_type','Payment Type','Τύπος πληρωμής',1,0,0,0),
            ('prepaid','Prepaid','Προπληρωμένο',1,0,0,0),
            ('payment','Payment','Πληρωμή',1,0,0,0),
            ('cash','Cash','Μετρητά',1,0,0,0),
            ('card','Card','Κάρτα',1,0,0,0),
            ('DATE_AFTER','DATE AFTER','ΗΜΕΡΟΜΗΝΙΑ ΜΕΤΑ',1,0,0,0),
            ('DATE_RANGE','DATE RANGE','Εύρος ΗΜΕΡΟΜΗΝΙΩΝ',1,0,0,0)
                            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
