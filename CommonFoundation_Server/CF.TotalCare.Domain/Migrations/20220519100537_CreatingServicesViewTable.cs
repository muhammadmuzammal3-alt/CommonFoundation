using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreatingServicesViewTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
               CREATE View [dbo].[ServicesView] As
                                SELECT s.[Id]
									  ,s.[ServiceName]
									  ,s.[Description]
									  ,s.[IsActive]
									  ,isNull((
                                select top 1 sSP.IsCritical from [tblTCServicesServicePoints] sSP
                                where s.Id = sSp.ServicesId
                                ),0) [IsCritical]
                                FROM [TotalCare].[dbo].[tblTCServices] s

            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
