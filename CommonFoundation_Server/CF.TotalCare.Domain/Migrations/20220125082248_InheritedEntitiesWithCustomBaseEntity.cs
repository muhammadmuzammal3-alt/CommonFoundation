using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class InheritedEntitiesWithCustomBaseEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCServicePoints",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCServicePoints",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCServicePoints",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCOutOfOrderSummary",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCOutOfOrderSummary",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCOutOfOrderSummary",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCOutOfOrderRulesHeaders",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCOutOfOrderRulesHeaders",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCOutOfOrderRulesHeaders",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCOutOfOrderRulesGroups",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCOutOfOrderRulesGroups",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCOutOfOrderRulesGroups",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCOutOfOrderRulesDetails",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCOutOfOrderRulesDetails",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCOutOfOrderRulesDetails",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCOutOfOrderDetails",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCOutOfOrderDetails",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCOutOfOrderDetails",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCNotificationsTemplates",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCNotificationsTemplates",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCNotificationsTemplates",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCNotificationsRules",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCNotificationsRules",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCNotificationsRules",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCNotificationHistory",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCNotificationHistory",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCNotificationHistory",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCMessagesReceived",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCMessagesReceived",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCMessagesReceived",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCMessageCustom",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCMessageCustom",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCMessageCustom",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCMessageComments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCMessageComments",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCMessageComments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "Id",
                table: "tblTCMessageCloseBy",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCIncommingMessages",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCIncommingMessages",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCIncommingMessages",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "CreatedAt",
                table: "tblTCColours",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tblTCColours",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedAt",
                table: "tblTCColours",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCServicePoints");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCServicePoints");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCServicePoints");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCOutOfOrderSummary");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCOutOfOrderSummary");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCOutOfOrderSummary");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCOutOfOrderRulesHeaders");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCOutOfOrderRulesHeaders");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCOutOfOrderRulesHeaders");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCOutOfOrderRulesGroups");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCOutOfOrderRulesGroups");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCOutOfOrderRulesGroups");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCOutOfOrderRulesDetails");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCOutOfOrderRulesDetails");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCOutOfOrderRulesDetails");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCOutOfOrderDetails");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCOutOfOrderDetails");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCOutOfOrderDetails");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCNotificationsTemplates");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCNotificationsTemplates");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCNotificationsTemplates");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCNotificationsRules");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCNotificationsRules");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCNotificationsRules");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCNotificationHistory");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCNotificationHistory");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCNotificationHistory");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCMessagesReceived");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCMessagesReceived");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCMessagesReceived");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCMessageCustom");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCMessageCustom");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCMessageCustom");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCMessageComments");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCMessageComments");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCMessageComments");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "tblTCMessageCloseBy");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCIncommingMessages");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCIncommingMessages");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCIncommingMessages");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tblTCColours");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tblTCColours");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tblTCColours");
        }
    }
}
