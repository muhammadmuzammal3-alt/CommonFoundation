using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreatingAlertsViewWithIsAlertActive : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF NOT EXISTS(SELECT 1 FROM sys.sysobjects WHERE id = OBJECT_ID(N'dbo.AlertsView')) 
BEGIN
EXEC sp_executesql N'CREATE View [dbo].[AlertsView] As
                                SELECT a.[Id]
									  ,a.[Code]
									  ,a.[Description]
									  ,a.[IsActive]
                                      ,a.[IsAlertActive]
									  ,
									  case when 1 in (select aR.EnableReminder from [TotalCare].[dbo].[tblTcAlertReminders] aR where ar.Id in (select rA.AlertReminderId from [TotalCare].[dbo].[tblTcReminderAlerts] rA
											where a.Id = rA.AlertId))
											then
											CAST(1 AS BIT)
											ELse CAST(0 AS BIT)
									  END [EnableReminder]
									  ,isNull((
                                select top 1 aN.SendNotification from [TotalCare].[dbo].[tblTcAlertNotifications] aN
                                where a.AlertNotificationId = aN.Id
                                ),0) [SendNotification]
                                FROM [TotalCare].[dbo].[tblTcAlerts] a'
END
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
