using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class SeedingDataInCommunicationChannelDynamicFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                        SET IDENTITY_INSERT [dbo].[tblTcCommunicationChannelDynamicFields]  ON
                        GO
                        INSERT [dbo].[tblTcCommunicationChannelDynamicFields] (
                        [Id],[Label],[Value]) VALUES 
                        (1,N'Message Code',N'{MessageCode}'),
                        (2,N'Message Description',N'{MessageDescription}'),
                        (3,N'Message Details',N'{MessageDetails}'),
                        (4,N'SP Code',N'{SPCode}'),
                        (5,N'SP Description',N'{SPDescription}'),
                        (6,N'Message Occurred',N'{MessageOccurred}'),
                        (7,N'SP Status',N'{SPStatus}'),
                        (8,N'SP General Details',N'{SPGeneralDetails}'),
                        (9,N'SP Location',N'{SPLocation}')
                        GO
                        SET IDENTITY_INSERT [dbo].[tblTcCommunicationChannelDynamicFields] OFF
                        
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
