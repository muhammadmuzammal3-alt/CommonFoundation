using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class RemovingFieldsFromNotificationQueueTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEmail",
                table: "tblTcNotificationQueue");

            migrationBuilder.DropColumn(
                name: "MessageBody",
                table: "tblTcNotificationQueue");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEmail",
                table: "tblTcNotificationQueue",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MessageBody",
                table: "tblTcNotificationQueue",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
