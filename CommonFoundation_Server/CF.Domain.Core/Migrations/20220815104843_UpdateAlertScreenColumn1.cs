using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateAlertScreenColumn1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    update [screenColumns] set ColumnName = 'sendNotification' where ColumnName = 'AlertNotification.sendNotification' and [ScreenId] = 44
             ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
