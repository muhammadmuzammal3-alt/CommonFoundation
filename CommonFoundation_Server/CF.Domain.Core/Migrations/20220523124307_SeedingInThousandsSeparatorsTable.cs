using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingInThousandsSeparatorsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[tblCommonThousandSeparators] ON
GO
INSERT [dbo].[tblCommonThousandSeparators] ([Id]
      ,[Name]
      ,[Separator]
      ,[IsActive]
      ,[CreatedAt]
      ,[UpdatedAt]) VALUES 
(1, N'dot',N'.', 1, 0, 0),
(2, N'comma',N',', 1, 0, 0)

GO
SET IDENTITY_INSERT [dbo].[tblCommonThousandSeparators] OFF
GO

");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
