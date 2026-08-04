using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingEmptyColorInColorTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [dbo].[tblTCColours] ON
                GO
                INSERT [dbo].[tblTCColours] ([Id],[ColourB],[ColourF],[Description],[CreatedAt],[IsActive],[UpdatedAt]) VALUES 
                (-1, N'', N'', N'', 0, 1, 0)

                GO
                SET IDENTITY_INSERT [dbo].[tblTCColours] OFF
                GO

            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
