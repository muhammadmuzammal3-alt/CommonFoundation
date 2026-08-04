using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    /// <summary>
    /// The seed auth data.
    /// </summary>
    public partial class SeedAuthData : Migration
    {
        /// <summary>
        /// Ups the.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder.</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"

--Database
USE [CommonFoundation]
GO

--Applications
SET IDENTITY_INSERT [dbo].[Applications] ON 
GO
INSERT [dbo].[Applications] ([Id], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'common_foundation', 1, 0, 0)
GO
INSERT [dbo].[Applications] ([Id], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, N'transaction_server', 1, 0, 0)
GO
SET IDENTITY_INSERT [dbo].[Applications] OFF
GO

--Modules
SET IDENTITY_INSERT [dbo].[Modules] ON 
GO
INSERT [dbo].[Modules] ([Id], [Name], [ApplicationId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'common_foundation', 1, 1, 0, 0)
GO
INSERT [dbo].[Modules] ([Id], [Name], [ApplicationId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, N'suspect_transactions', 2, 1, 0, 0)
GO
SET IDENTITY_INSERT [dbo].[Modules] OFF
GO

--Screens
SET IDENTITY_INSERT [dbo].[Screens] ON 
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (2, N'users', 1, 0, 1612166858, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (3, N'role', 1, 0, 1612166877, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (5, N'user_groups', 1, 0, 1612166987, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (6, N'organizations', 1, 0, 1612167013, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (7, N'peripherals', 1, 1612169191, 1612169191, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (8, N'peripherals_types', 1, 1612169191, 1612169191, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (9, N'machine_families', 1, 1612169191, 1612169191, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (10, N'machine_models', 1, 1612169191, 1612169191, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (11, N'machines', 1, 1612169191, 1612169191, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (12, N'holiday_profiles', 1, 1612169191, 1612169191, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (13, N'working_schedules', 1, 1612169191, 1612169191, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (14, N'organization_types', 1, 1612169191, 1612169191, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (15, N'user_types', 1, 1612169191, 1612169191, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (16, N'audit', 1, 1612169191, 1612169191, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (17, N'machine_configuration', 1, 0, 0, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (18, N'locations', 1, 0, 0, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (19, N'service_point_groups', 1, 0, 0, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (20, N'service_points', 1, 0, 0, 1)
GO
INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (21, N'suspect_transactions', 1, 0, 0, 2)
GO
SET IDENTITY_INSERT [dbo].[Screens] OFF
GO

--User Types
SET IDENTITY_INSERT [dbo].[tblCommonUserTypes] ON 
GO
INSERT [dbo].[tblCommonUserTypes] ([Id], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'Web App', 1, 0, 0)
GO
INSERT [dbo].[tblCommonUserTypes] ([Id], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, N'Kiosk', 1, 0, 0)
GO
INSERT [dbo].[tblCommonUserTypes] ([Id], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (3, N'Notification recipients', 1, 0, 0)
GO
SET IDENTITY_INSERT [dbo].[tblCommonUserTypes] OFF
GO

--Unixfor Addresse
SET IDENTITY_INSERT [dbo].[tblCommonAddresses] ON 
GO
INSERT [dbo].[tblCommonAddresses] ([Id], [StreetName], [StreetNumber], [PostCode], [AreaId], [CityId], [Longitude], [Latitude], [IsActive], [CreatedAt], [UpdatedAt], [StateProvinceRegion]) VALUES (1, N'Κυθήρων ', N'12', N'18876', NULL, NULL, NULL, NULL, 1, 0, 0, NULL)
GO
SET IDENTITY_INSERT [dbo].[tblCommonAddresses] OFF
GO

--Organization Types
SET IDENTITY_INSERT [dbo].[tblCommonOrganizationType] ON 
GO
INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'Unixfor', N'Unixfor', 1, 0, 0)
GO
INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, N'Location Owner', N'Location Owner', 1, 0, 0)
GO
INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (3, N'Solution Provider', N'Solution Provider', 1, 0, 0)
GO
INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (4, N'Field Service Provider', N'Field Service Provider', 1, 0, 0)
GO
INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (5, N'Help Desk & Monitoring', N'Help Desk & Monitoring', 1, 0, 0)
GO
INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (6, N'Cash Management', N'Cash Management', 1, 0, 0)
GO
INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (7, N'Kiosk Manufacturer', N'Kiosk Manufacturer', 1, 0, 0)
GO
INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (8, N'3rd Party Provider', N'3rd Party Provider', 1, 0, 0)
GO
SET IDENTITY_INSERT [dbo].[tblCommonOrganizationType] OFF
GO

--Unixfor Organization
SET IDENTITY_INSERT [dbo].[tblCommonOrganizations] ON 
GO
INSERT [dbo].[tblCommonOrganizations] ([Id], [OrganizationTypeId], [Name], [AddressId], [Phone], [Email], [Fax], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, 1, N'Unixfor', 1, N'2109987500', N'unixfor@unixfor.gr', N'78787', 1, 0, 0)
GO
SET IDENTITY_INSERT [dbo].[tblCommonOrganizations] OFF
GO

--Admin User
SET IDENTITY_INSERT [dbo].[tblCommonUsers] ON 
GO
INSERT [dbo].[tblCommonUsers] ([Id], [UserName], [UserTypeId], [OrganizationId], [IsActive], [CreatedAt], [UpdatedAt], [Email]) VALUES (1, N'admin', 1, 1, 1, 0, 0, N'cfadmin@mailinator.com')
GO
SET IDENTITY_INSERT [dbo].[tblCommonUsers] OFF
GO

--AspNet User
INSERT [dbo].[AspNetUsers] ([Id], [UserId], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount]) VALUES (N'738bca4c-78c8-4d90-9308-cacff9b48490', 1, N'admin', N'ADMIN', N'cfadmin@mailinator.com', N'CFADMIN@MAILINATOR.COM', 1, N'AQAAAAEAACcQAAAAENhD7/MWLbVJp2jKyCd/4nz9xJAq0V0w4L5zRVN4KIOt8N9F+fa6UqbGL/gu+7Dvow==', N'Z4NCVHASAKZ3YQX2C4TADF2TCX6DV4BI', N'5d4a900f-680b-49e0-bf41-b26a674c649c', NULL, 0, 0, NULL, 1, 0)
GO

--Roles
SET IDENTITY_INSERT [dbo].[Roles] ON 
GO
INSERT [dbo].[Roles] ([Id], [RoleDescription], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'Administrator', 1, 0, 0)
GO
SET IDENTITY_INSERT [dbo].[Roles] OFF
GO

--Assign admin role to admin
INSERT [dbo].[UserRoles] ([UserId], [RoleId], [Id], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, 1, 0, 1, 0, 0)
GO

--Assign screens with admin privilege to admin role
SET IDENTITY_INSERT [dbo].[RoleScreen] ON 
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, 1, 2, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, 1, 3, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (3, 1, 5, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (4, 1, 6, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (5, 1, 7, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (6, 1, 8, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (7, 1, 9, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (8, 1, 10, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (9, 1, 11, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (10, 1, 12, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (11, 1, 13, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (12, 1, 14, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (13, 1, 15, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (14, 1, 16, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (15, 1, 17, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (16, 1, 18, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (17, 1, 19, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (18, 1, 20, 1, 1, 0, 0)
GO
INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (19, 1, 21, 1, 1, 0, 0)
GO
SET IDENTITY_INSERT [dbo].[RoleScreen] OFF
GO

--Seed screen elements

SET IDENTITY_INSERT [dbo].[ScreenElements] ON 
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (31, N'grid', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (32, N'grid_edit', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (33, N'grid_delete', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (34, N'grid_export_pdf', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (35, N'grid_export_excel', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (36, N'btn_add', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (37, N'btn_filter', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (38, N'btn_submit', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (39, N'dropdown_edit', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (40, N'btn_resend_email', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (41, N'field_userName', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (42, N'field_email', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (43, N'field_userGroupId', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (44, N'field_userTypeId', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (45, N'field_organizationId', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (46, N'field_isActive', 2, 1, 1612275836, 1612275836)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (47, N'grid', 3, 1, 1612275924, 1612275924)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (48, N'grid_edit', 3, 1, 1612275924, 1612275924)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (49, N'grid_delete', 3, 1, 1612275924, 1612275924)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (50, N'grid_export_pdf', 3, 1, 1612275924, 1612275924)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (51, N'grid_export_excel', 3, 1, 1612275924, 1612275924)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (52, N'btn_add', 3, 1, 1612275924, 1612275924)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (53, N'btn_filter', 3, 1, 1612275924, 1612275924)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (54, N'btn_submit', 3, 1, 1612275924, 1612275924)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (57, N'field_roleDescription', 3, 1, 1612275924, 1612275924)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (58, N'field_isActive', 3, 1, 1612275924, 1612275924)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (70, N'grid', 5, 1, 1612276026, 1612276026)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (71, N'grid_edit', 5, 1, 1612276026, 1612276026)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (72, N'grid_delete', 5, 1, 1612276026, 1612276026)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (73, N'grid_export_pdf', 5, 1, 1612276026, 1612276026)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (74, N'grid_export_excel', 5, 1, 1612276026, 1612276026)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (75, N'btn_add', 5, 1, 1612276026, 1612276026)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (76, N'btn_filter', 5, 1, 1612276026, 1612276026)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (77, N'btn_submit', 5, 1, 1612276026, 1612276026)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (79, N'field_name', 5, 1, 1612276026, 1612276026)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (81, N'field_isActive', 5, 1, 1612276026, 1612276026)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (82, N'grid', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (84, N'field_isActive', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (85, N'field_fax', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (86, N'field_email', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (87, N'field_phone', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (89, N'field_name', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (90, N'field_organizationTypeId', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (93, N'btn_submit', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (94, N'btn_filter', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (95, N'btn_add', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (96, N'grid_export_excel', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (97, N'grid_export_pdf', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (98, N'grid_delete', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (99, N'grid_edit', 6, 1, 1612276073, 1612276073)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (102, N'grid', 7, 1, 1612276121, 1612276121)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (103, N'grid_edit', 7, 1, 1612276121, 1612276121)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (104, N'grid_delete', 7, 1, 1612276121, 1612276121)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (105, N'grid_export_pdf', 7, 1, 1612276121, 1612276121)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (106, N'grid_export_excel', 7, 1, 1612276121, 1612276121)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (107, N'btn_add', 7, 1, 1612276121, 1612276121)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (108, N'btn_filter', 7, 1, 1612276121, 1612276121)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (109, N'btn_submit', 7, 1, 1612276121, 1612276121)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (110, N'field_name', 7, 1, 1612276121, 1612276121)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (111, N'field_code', 7, 1, 1612276121, 1612276121)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (112, N'field_peripheralTypeId', 7, 1, 1612276121, 1612276121)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (113, N'field_isActive', 7, 1, 1612276121, 1612276121)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (126, N'grid', 8, 1, 1612276226, 1612276226)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (127, N'grid_edit', 8, 1, 1612276226, 1612276226)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (128, N'grid_delete', 8, 1, 1612276226, 1612276226)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (129, N'grid_export_pdf', 8, 1, 1612276226, 1612276226)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (130, N'grid_export_excel', 8, 1, 1612276226, 1612276226)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (131, N'btn_add', 8, 1, 1612276226, 1612276226)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (132, N'btn_filter', 8, 1, 1612276226, 1612276226)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (133, N'btn_submit', 8, 1, 1612276226, 1612276226)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (134, N'field_name', 8, 1, 1612276226, 1612276226)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (135, N'field_code', 8, 1, 1612276226, 1612276226)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (136, N'field_isActive', 8, 1, 1612276226, 1612276226)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (137, N'grid', 9, 1, 1612276266, 1612276266)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (138, N'grid_edit', 9, 1, 1612276266, 1612276266)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (139, N'grid_delete', 9, 1, 1612276266, 1612276266)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (140, N'grid_export_pdf', 9, 1, 1612276266, 1612276266)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (141, N'grid_export_excel', 9, 1, 1612276266, 1612276266)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (142, N'btn_add', 9, 1, 1612276266, 1612276266)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (143, N'btn_filter', 9, 1, 1612276266, 1612276266)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (144, N'btn_submit', 9, 1, 1612276266, 1612276266)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (145, N'field_name', 9, 1, 1612276266, 1612276266)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (146, N'field_code', 9, 1, 1612276266, 1612276266)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (147, N'field_isActive', 9, 1, 1612276266, 1612276266)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (148, N'grid', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (149, N'btn_deleteImage', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (150, N'field_isActive', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (151, N'field_machineFamilyId', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (152, N'field_code', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (153, N'field_name', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (156, N'btn_addPeripheral', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (158, N'btn_submit', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (159, N'btn_filter', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (160, N'btn_add', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (161, N'grid_export_excel', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (162, N'grid_export_pdf', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (163, N'grid_delete', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (164, N'grid_edit', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (165, N'btn_uploadImage', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (166, N'btn_deletePeripheral', 10, 1, 1612276304, 1612276304)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (167, N'grid', 11, 1, 1612276342, 1612276342)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (174, N'field_productionDate', 11, 1, 1612276342, 1612276342)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (176, N'field_isActive', 11, 1, 1612276342, 1612276342)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (177, N'field_serialNumber', 11, 1, 1612276342, 1612276342)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (178, N'field_code', 11, 1, 1612276342, 1612276342)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (179, N'field_name', 11, 1, 1612276342, 1612276342)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (186, N'btn_submit', 11, 1, 1612276342, 1612276342)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (187, N'btn_filter', 11, 1, 1612276342, 1612276342)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (188, N'btn_add', 11, 1, 1612276342, 1612276342)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (189, N'grid_export_excel', 11, 1, 1612276342, 1612276342)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (190, N'grid_export_pdf', 11, 1, 1612276342, 1612276342)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (191, N'grid_delete', 11, 1, 1612276342, 1612276342)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (192, N'grid_edit', 11, 1, 1612276342, 1612276342)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (195, N'grid', 12, 1, 1612276384, 1612276384)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (196, N'grid_edit', 12, 1, 1612276384, 1612276384)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (197, N'grid_delete', 12, 1, 1612276384, 1612276384)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (198, N'grid_export_pdf', 12, 1, 1612276384, 1612276384)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (199, N'grid_export_excel', 12, 1, 1612276384, 1612276384)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (200, N'btn_add', 12, 1, 1612276384, 1612276384)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (201, N'btn_filter', 12, 1, 1612276384, 1612276384)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (202, N'btn_submit', 12, 1, 1612276384, 1612276384)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (203, N'field_organizationId', 12, 1, 1612276384, 1612276384)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (204, N'field_name', 12, 1, 1612276384, 1612276384)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (205, N'field_description', 12, 1, 1612276384, 1612276384)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (207, N'field_isActive', 12, 1, 1612276384, 1612276384)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (208, N'grid', 13, 1, 1612276425, 1612276425)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (209, N'grid_edit', 13, 1, 1612276425, 1612276425)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (210, N'grid_delete', 13, 1, 1612276425, 1612276425)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (211, N'grid_export_pdf', 13, 1, 1612276425, 1612276425)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (212, N'grid_export_excel', 13, 1, 1612276425, 1612276425)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (213, N'btn_add', 13, 1, 1612276425, 1612276425)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (214, N'btn_filter', 13, 1, 1612276425, 1612276425)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (215, N'btn_submit', 13, 1, 1612276425, 1612276425)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (216, N'field_organizationId', 13, 1, 1612276425, 1612276425)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (217, N'field_name', 13, 1, 1612276425, 1612276425)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (218, N'field_code', 13, 1, 1612276425, 1612276425)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (222, N'field_isActive', 13, 1, 1612276425, 1612276425)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (223, N'grid', 14, 1, 1612276469, 1612276469)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (224, N'grid_export_pdf', 14, 1, 1612276469, 1612276469)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (225, N'grid_export_excel', 14, 1, 1612276469, 1612276469)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (226, N'btn_filter', 14, 1, 1612276469, 1612276469)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (227, N'grid', 15, 1, 1612276490, 1612276490)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (228, N'grid_export_pdf', 15, 1, 1612276490, 1612276490)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (229, N'grid_export_excel', 15, 1, 1612276490, 1612276490)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (230, N'btn_filter', 15, 1, 1612276490, 1612276490)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (231, N'grid', 16, 1, 1612276509, 1612276509)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (232, N'grid_export_pdf', 16, 1, 1612276509, 1612276509)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (233, N'grid_export_excel', 16, 1, 1612276509, 1612276509)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (234, N'btn_filter', 16, 1, 1612276509, 1612276509)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (237, N'field_roles', 2, 1, 1612349020, 1612349020)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (239, N'field_screen', 3, 1, 1612349676, 1612349676)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (240, N'btn_screen_element', 3, 1, 1612349676, 1612349676)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (241, N'btn_screen_submit', 3, 1, 1612349676, 1612349676)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (242, N'field_element', 3, 1, 1612349676, 1612349676)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (243, N'btn_element_submit', 3, 1, 1612349676, 1612349676)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (265, N'field_images', 10, 1, 1612356210, 1612356210)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (270, N'grid_machineModelPeripheral', 10, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (271, N'btn_machineModelImageDelete', 10, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (273, N'serviceGroupTab_grid', 5, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (274, N'usersTab_grid', 5, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (275, N'field_configuration', 11, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (276, N'grid_duplicate', 12, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (277, N'holidayProfileDetail_add', 12, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (278, N'holidayProfileDetail_delete', 12, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (279, N'grid_duplicate', 13, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (280, N'btn_add', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (281, N'btn_filter', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (282, N'btn_submit', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (283, N'field_name', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (284, N'field_code', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (285, N'field_isActive', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (286, N'field_machineModelId', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (287, N'grid', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (288, N'grid_delete', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (289, N'grid_edit', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (290, N'grid_export_excel', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (291, N'grid_export_pdf', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (292, N'machineConfigurationPeripherals_add', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (293, N'machineConfigurationPeripherals_delete', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (294, N'grid_machineConfigurationPeripherals', 17, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (295, N'btn_add', 18, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (296, N'btn_filter', 18, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (297, N'btn_submit', 18, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (298, N'field_isActive', 18, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (299, N'grid', 18, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (300, N'grid_delete', 18, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (301, N'grid_edit', 18, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (302, N'grid_export_excel', 18, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (303, N'grid_export_pdf', 18, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (304, N'field_organizationId', 18, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (305, N'field_holidayProfileId', 18, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (306, N'field_workingSchdeuleId', 18, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (307, N'btn_add', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (308, N'btn_filter', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (309, N'btn_submit', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (310, N'field_name', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (311, N'field_code', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (312, N'field_isActive', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (313, N'field_userGroupId', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (314, N'grid', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (315, N'grid_delete', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (316, N'grid_edit', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (317, N'grid_export_excel', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (318, N'grid_export_pdf', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (319, N'btn_deleteServicePoints', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (320, N'btn_addServicePoints', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (321, N'grid_servicePoints', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (322, N'btn_add', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (323, N'btn_filter', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (324, N'btn_submit', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (325, N'field_name', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (326, N'field_code', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (327, N'field_ipAddress', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (328, N'field_computerName', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (329, N'field_activationDate', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (330, N'field_locationId', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (331, N'field_workingScheduleId', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (332, N'field_inactivationDate', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (333, N'field_holidayProfileId', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (334, N'field_isActive', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (335, N'field_machineId', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (336, N'field_inactivationReasonId', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (337, N'grid', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (338, N'grid_delete', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (339, N'grid_edit', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (340, N'grid_export_excel', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (341, N'grid_export_pdf', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (342, N'btn_addServiceGroup', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (343, N'btn_deleteServiceGroup', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (344, N'grid_serviceGroup', 20, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (345, N'grid_detail', 12, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (346, N'btn_screen_column', 3, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (347, N'btn_screen_column_submit', 3, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (348, N'btn_deleteUserGroups', 2, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (349, N'btn_addUserGroups', 2, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (350, N'grid_userGroup', 2, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (351, N'btn_addUser', 5, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (352, N'btn_deleteUser', 5, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (353, N'btn_addServiceGroup', 5, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (354, N'btn_deleteServiceGroup', 5, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (355, N'btn_deleteUserGroups', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (356, N'btn_addUserGroups', 19, 1, 0, 0)
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (357, N'grid_userGroup', 19, 1, 0, 0)
GO
SET IDENTITY_INSERT [dbo].[ScreenElements] OFF
GO

--Seed screen columns
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (1, 2, N'userName', 1, 0, 0, 1, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (2, 2, N'userType_name', 1, 0, 0, 2, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (4, 2, N'organization_name', 1, 0, 0, 4, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (5, 2, N'email', 1, 0, 0, 5, 0)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (6, 3, N'roleDescription', 1, 0, 0, 6, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (9, 5, N'name', 1, 0, 0, 9, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (11, 6, N'name', 1, 0, 0, 11, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (12, 6, N'phone', 1, 0, 0, 12, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (13, 6, N'email', 1, 0, 0, 13, 0)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (14, 6, N'organizationType_name', 1, 0, 0, 14, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (15, 6, N'fax', 1, 0, 0, 15, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (16, 7, N'name', 1, 0, 0, 16, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (17, 7, N'code', 1, 0, 0, 17, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (18, 7, N'peripheralType_name', 1, 0, 0, 18, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (19, 8, N'name', 1, 0, 0, 19, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (20, 8, N'code', 1, 0, 0, 20, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (21, 9, N'name', 1, 0, 0, 21, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (22, 9, N'code', 1, 0, 0, 22, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (23, 10, N'name', 1, 0, 0, 23, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (24, 10, N'code', 1, 0, 0, 24, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (25, 10, N'machineFamily_name', 1, 0, 0, 25, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (26, 11, N'name', 1, 0, 0, 26, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (27, 11, N'code', 1, 0, 0, 27, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (28, 11, N'serialNumber', 1, 0, 0, 28, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (29, 11, N'productionDate', 1, 0, 0, 29, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (30, 11, N'machineConfiguration_name', 1, 0, 0, 30, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (31, 12, N'name', 1, 0, 0, 31, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (32, 12, N'description', 1, 0, 0, 32, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (33, 12, N'organization_name', 1, 0, 0, 33, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (34, 13, N'name', 1, 0, 0, 34, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (35, 13, N'code', 1, 0, 0, 35, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (36, 13, N'organization_name', 1, 0, 0, 36, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (37, 14, N'name', 1, 0, 0, 37, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (38, 14, N'code', 1, 0, 0, 38, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (39, 15, N'name', 1, 0, 0, 39, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (40, 16, N'auditUser', 1, 0, 0, 40, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (41, 16, N'tableName', 1, 0, 0, 41, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (42, 16, N'auditType', 1, 0, 0, 42, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (43, 16, N'auditDateTimeUtc', 1, 0, 0, 43, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (44, 16, N'oldValues', 1, 0, 0, 44, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (45, 16, N'newValues', 1, 0, 0, 45, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (46, 17, N'name', 1, 0, 0, 46, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (47, 17, N'code', 1, 0, 0, 47, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (48, 17, N'machineModel_name', 1, 0, 0, 48, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (49, 18, N'address_countryName', 1, 0, 0, 49, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (50, 18, N'address_cityName', 1, 0, 0, 50, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (51, 18, N'address_streetName', 1, 0, 0, 51, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (52, 18, N'address_streetNumber', 1, 0, 0, 52, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (53, 18, N'address_postCode', 1, 0, 0, 53, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (54, 18, N'organization_name', 1, 0, 1624886529, 54, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (55, 19, N'name', 1, 0, 0, 55, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (56, 19, N'code', 1, 0, 0, 56, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (58, 20, N'name', 1, 0, 0, 58, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (59, 20, N'code', 1, 0, 0, 59, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (60, 20, N'ipAddress', 1, 0, 0, 60, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (61, 20, N'computerName', 1, 0, 0, 61, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (62, 20, N'activationDate', 1, 0, 0, 62, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (63, 20, N'inactivationDate', 1, 0, 0, 63, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (64, 5, N'description', 1, 0, 0, 64, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (65, 21, N'branch', 1, 0, 0, 1, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (66, 21, N'apsNumber', 1, 0, 0, 1, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (67, 21, N'terminalName', 1, 0, 0, 1, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (68, 21, N'dateAndTime', 1, 0, 0, 1, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (69, 21, N'product', 1, 0, 0, 1, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (70, 21, N'amount', 1, 0, 0, 1, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (71, 21, N'phoneNumber', 1, 0, 0, 1, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (72, 21, N'accountNumber', 1, 0, 0, 1, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (73, 21, N'serialNumber', 1, 0, 0, 1, 0)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (74, 21, N'filler2', 1, 0, 0, 1, 0)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (75, 16, N'keyValues', 1, 0, 0, 0, 1)
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (76, 16, N'changedColumns', 1, 0, 0, 0, 1)
GO
SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
GO

--Seed column preferences for admin
insert into [dbo].[ColumnPreferences]
select 1, sc.ScreenId, sc.ColumnName, sc.IsActive, sc.CreatedAt, sc.UpdatedAt
from [dbo].[ScreenColumns] sc

--Seed inactivation reasons
SET IDENTITY_INSERT [dbo].[tblCommonInactivationReasons] ON 
GO
INSERT [dbo].[tblCommonInactivationReasons] ([Id], [Name], [Code], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'Permanently Shut Down', N'CLOS', 1, 0, 0)
GO
INSERT [dbo].[tblCommonInactivationReasons] ([Id], [Name], [Code], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, N'Under Renovation', N'RENO', 1, 0, 0)
GO
INSERT [dbo].[tblCommonInactivationReasons] ([Id], [Name], [Code], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (3, N'Relocated', N'RELO', 1, 0, 0)
GO
INSERT [dbo].[tblCommonInactivationReasons] ([Id], [Name], [Code], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (4, N'Vandalised', N'VAND', 1, 0, 0)
GO
INSERT [dbo].[tblCommonInactivationReasons] ([Id], [Name], [Code], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (5, N'Under Construction', N'CONS', 1, 0, 0)
GO
SET IDENTITY_INSERT [dbo].[tblCommonInactivationReasons] OFF
GO

");
        }

        /// <summary>
        /// Downs the.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder.</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
