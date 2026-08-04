using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class AddingIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"

USE [CommonFoundation]

GO

 

SET ANSI_PADDING ON

GO

 

/***** Object:  Index [NonClusteredIndex-RoleDescription]    Script Date: 10/2/2022 10:32:40 πμ *****/

CREATE NONCLUSTERED INDEX [NonClusteredIndex-RoleDescription] ON [dbo].[Roles]

(

                [RoleDescription] ASC

)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

GO

 

/***** Object:  Index [NonClusteredIndex-UserId]    Script Date: 10/2/2022 9:54:48 πμ *****/

CREATE NONCLUSTERED INDEX [NonClusteredIndex-UserId] ON [dbo].[AspNetUserRoles]

(

                [UserId] ASC

)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

 

GO

/***** Object:  Index [NonClusteredIndex-Name]    Script Date: 10/2/2022 10:31:35 πμ *****/

CREATE NONCLUSTERED INDEX [NonClusteredIndex-Name] ON [dbo].[tblCommonUserTypes]

(

                [Name] ASC

)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

GO

 

 

 

/***** Object:  Index [NonClusteredIndex-Name]    Script Date: 10/2/2022 10:30:08 πμ *****/

CREATE NONCLUSTERED INDEX [NonClusteredIndex-Name] ON [dbo].[tblCommonOrganizations]

(

                [Name] ASC

)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

GO

 

/***** Object:  Index [NonClusteredIndex-IsActive]    Script Date: 10/2/2022 10:28:18 πμ *****/

CREATE NONCLUSTERED INDEX [NonClusteredIndex-IsActive] ON [dbo].[tblCommonUsers]

(

                [IsActive] ASC

)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

GO

 

/***** Object:  Index [NonClusteredIndex-NormalizedEmail]    Script Date: 10/2/2022 10:21:19 πμ *****/

CREATE NONCLUSTERED INDEX [NonClusteredIndex-NormalizedEmail] ON [dbo].[AspNetUsers]

(

                [NormalizedEmail] ASC

)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

GO

 

/***** Object:  Index [NonClusteredIndex-NormalizedUserName]    Script Date: 10/2/2022 10:20:51 πμ *****/

CREATE NONCLUSTERED INDEX [NonClusteredIndex-NormalizedUserName] ON [dbo].[AspNetUsers]

(

                [NormalizedUserName] ASC

)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

GO

 

/***** Object:  Index [NonClusteredIndex-Privilege]    Script Date: 10/2/2022 10:09:35 πμ *****/

CREATE NONCLUSTERED INDEX [NonClusteredIndex-Privilege] ON [dbo].[RoleScreen]

(

                [Privilege] ASC

)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

GO

 

/***** Object:  Index [NonClusteredIndex-RoleId]    Script Date: 10/2/2022 10:05:24 πμ *****/

CREATE NONCLUSTERED INDEX [NonClusteredIndex-RoleId] ON [dbo].[UserRoles]

(

                [RoleId] ASC

)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

GO
                ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
