using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateAlertScreenColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    update [screenColumns] set ColumnName = 'AlertNotification.sendNotification' where ColumnName = 'sendNotification' and [ScreenId] = 44
             ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
