using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class SeedColorsInColorTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [dbo].[tblTCColours] ON
                GO
                INSERT [dbo].[tblTCColours] ([Id],[ColourB],[ColourF],[Description],[CreatedAt],[IsActive],[UpdatedAt]) VALUES 
                (2, N'70bbfd', N'70bbfd', N'70bbfd', 0, 1, 0),
                (3, N'fa4a86', N'fa4a86', N'fa4a86', 0, 1, 0),
                (4, N'f6da6e', N'f6da6e', N'f6da6e', 0, 1, 0),
                (5, N'7ed321', N'7ed321', N'7ed321', 0, 1, 0),
                (6, N'b635ba', N'b635ba', N'b635ba', 0, 1, 0),
                (7, N'ff4861', N'ff4861', N'ff4861', 0, 1, 0),
                (8, N'38c3d7', N'38c3d7', N'38c3d7', 0, 1, 0),
                (9, N'f98330', N'f98330', N'f98330', 0, 1, 0),
                (10, N'808080', N'808080', N'808080', 0, 1, 0)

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
