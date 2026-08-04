using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class SeedingDataInCommunicationChannel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                        SET IDENTITY_INSERT [dbo].[tblTcCommunicationChannels]  ON
                        GO
                        INSERT [dbo].[tblTcCommunicationChannels] ([Id], [Name]) VALUES 
                        (1,N'Email'),
                        (2,N'SMS'),
                        (3,N'VIBER')
                        GO
                        SET IDENTITY_INSERT [dbo].[tblTcCommunicationChannels] OFF
                        
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
