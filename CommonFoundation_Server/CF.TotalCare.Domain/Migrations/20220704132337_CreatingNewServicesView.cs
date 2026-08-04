using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreatingNewServicesView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF NOT EXISTS(SELECT 1 FROM sys.sysobjects WHERE id = OBJECT_ID(N'dbo.ServicesView')) 
BEGIN
EXEC sp_executesql N'CREATE View [dbo].[ServicesView] As
                                SELECT s.[Id]
									  ,s.[ServiceName]
									  ,s.[Description]
									  ,s.[IsActive]
                                      ,s.[WorkingScheduleId]
									  ,isNull((
                                select top 1 sSP.IsCritical from [TotalCare].[dbo].[tblTCServicesServicePoints] sSP
                                where s.Id = sSp.ServicesId
                                ),0) [IsCritical]
                                FROM [TotalCare].[dbo].[tblTCServices] s'
END
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
