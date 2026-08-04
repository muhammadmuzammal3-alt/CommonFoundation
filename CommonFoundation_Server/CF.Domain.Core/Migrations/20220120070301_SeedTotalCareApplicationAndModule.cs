using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedTotalCareApplicationAndModule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [dbo].[Applications] ON 
                GO
                insert into [dbo].[Applications] ([Id], [Name], [IsActive], [CreatedAt], [UpdatedAt])
                    values(3, 'total_care', 1, 0, 0)
                GO
                SET IDENTITY_INSERT [dbo].[Applications] OFF 
                GO
                SET IDENTITY_INSERT [dbo].[Modules] ON 
                GO
                insert into [dbo].[Modules] ([Id], [Name], [ApplicationId], [IsActive], [CreatedAt], [UpdatedAt])
                    values(3, 'total_care', 3, 1, 0, 0)
                GO
                SET IDENTITY_INSERT [dbo].[Modules] OFF
                GO
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
