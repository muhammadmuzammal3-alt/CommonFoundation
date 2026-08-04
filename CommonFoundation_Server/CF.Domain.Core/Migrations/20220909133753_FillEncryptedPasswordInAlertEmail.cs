using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class FillEncryptedPasswordInAlertEmail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    update [tblCommonEmailAlerts] set Password = ''
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
