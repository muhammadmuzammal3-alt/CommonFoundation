
USE [CommonFoundation]
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220621134638_SeedLocalizationStaticKeys8')
BEGIN

    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) 
    values('downtime_message_lists_global_category', 'Global Category', '', '',1,0,0,0,38)


END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220621134638_SeedLocalizationStaticKeys8')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220621134638_SeedLocalizationStaticKeys8', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220623051329_SeedingSpUptimeScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220623051329_SeedingSpUptimeScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (185, 39, N'workingSchedule.name', 1, 0, 0, 0, 1),
    (186, 39, N'location.name', 1, 0, 0, 0, 1),
    (187, 39, N'name', 1, 0, 0, 0, 1),
    (188, 39, N'code', 1, 0, 0, 0, 1),
    (189, 39, N'organization.name', 1, 0, 0, 0, 1),
    (190, 39, N'expectedOperationTime', 1, 0, 0, 0, 1),
    (191, 39, N'actualOperationTime', 1, 0, 0, 0, 1),
    (192, 39, N'uptime', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220623051329_SeedingSpUptimeScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220623051329_SeedingSpUptimeScreenColumns')
BEGIN
    INSERT INTO [ColumnPreferences] ([UserId], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt])
    SELECT 1, sc.ScreenId, sc.ColumnName, sc.IsActive, 0, 0
    FROM [ScreenColumns] sc
    where cast(sc.ScreenId as varchar) + '-' + sc.ColumnName not in (
    	select cast(cp.ScreenId as varchar) + '-' + cp.ColumnName 
    	from ColumnPreferences cp where cp.UserId = 1
    ) 
    order by sc.ScreenId, sc.DefaultOrder
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220623051329_SeedingSpUptimeScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220623051329_SeedingSpUptimeScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628151551_SeedingAllowDuplicateMsgScreenColumn')
BEGIN

                SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628151551_SeedingAllowDuplicateMsgScreenColumn')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
                (193, 28, N'allowDuplicateMsg.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628151551_SeedingAllowDuplicateMsgScreenColumn')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628151551_SeedingAllowDuplicateMsgScreenColumn')
BEGIN
    INSERT INTO [ColumnPreferences] ([UserId], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt])
                                SELECT 1, sc.ScreenId, sc.ColumnName, sc.IsActive, 0, 0
                                FROM [ScreenColumns] sc
                                where cast(sc.ScreenId as varchar) + '-' + sc.ColumnName not in (
    	                            select cast(cp.ScreenId as varchar) + '-' + cp.ColumnName 
    	                            from ColumnPreferences cp where cp.UserId = 1
                                ) 
                                order by sc.ScreenId, sc.DefaultOrder
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628151551_SeedingAllowDuplicateMsgScreenColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220628151551_SeedingAllowDuplicateMsgScreenColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220629052114_SeedLocalizationStaticKeys9')
BEGIN

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_availability','Service Availability','','',1,0,0,0,40)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_uptime_per_day','Service Uptime Per Day','','',1,0,0,0,40)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_point_service_uptime_per_day','SP Service Uptime Per Day','','',1,0,0,0,40)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_availability_service','Service','','',1,0,0,0,40)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_availability_service_working_schedule','Working Schedule','','',1,0,0,0,40)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_availability_expected_operation_time','Expected Operation Time','','',1,0,0,0,40)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_availability_actual_operation_time','Actual Operation Time','','',1,0,0,0,40)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_availability_service_points','Service Points','','',1,0,0,0,40)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_availability_uptime','Uptime','','',1,0,0,0,40)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_availability_date','Date','','',1,0,0,0,40)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('catalogue_message_configuration_allow_duplicate_message','Allow Duplicate Message','','',1,0,0,0,28)




END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220629052114_SeedLocalizationStaticKeys9')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220629052114_SeedLocalizationStaticKeys9', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220629073627_SeedLocalizationStaticKeys10')
BEGIN

    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('service_points_or_sp_groups', 'SPs or SP Group(s)', '', '',1,0,0,0)

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220629073627_SeedLocalizationStaticKeys10')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220629073627_SeedLocalizationStaticKeys10', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220703134556_SeedingServiceAvailabilityScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220703134556_SeedingServiceAvailabilityScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (194, 40, N'workingSchedule.name', 1, 0, 0, 0, 1),
    (195, 40, N'serviceName', 1, 0, 0, 0, 1),
    (196, 40, N'name', 1, 0, 0, 0, 1),
    (197, 40, N'expectedOperationTime', 1, 0, 0, 0, 1),
    (198, 40, N'actualOperationTime', 1, 0, 0, 0, 1),
    (199, 40, N'uptime', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220703134556_SeedingServiceAvailabilityScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220703134556_SeedingServiceAvailabilityScreenColumns')
BEGIN
    INSERT INTO [ColumnPreferences] ([UserId], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt])
    SELECT 1, sc.ScreenId, sc.ColumnName, sc.IsActive, 0, 0
    FROM [ScreenColumns] sc
    where cast(sc.ScreenId as varchar) + '-' + sc.ColumnName not in (
    	select cast(cp.ScreenId as varchar) + '-' + cp.ColumnName 
    	from ColumnPreferences cp where cp.UserId = 1
    ) 
    order by sc.ScreenId, sc.DefaultOrder
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220703134556_SeedingServiceAvailabilityScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220703134556_SeedingServiceAvailabilityScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220706055604_SeedLocalizationStaticKeys11')
BEGIN

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_availability','Service Point Availability','','',1,0,0,0,41)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_availability_sp_code','SP Code','','',1,0,0,0,41)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_availability_sp_description','SP Description','','',1,0,0,0,41)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_availability_service','Service','','',1,0,0,0,41)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_availability_date','Date','','',1,0,0,0,41)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_availability_message_code','Message Code','','',1,0,0,0,41)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_availability_message_description','Message Description','','',1,0,0,0,41)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_availability_downtime_category','Downtime Category','','',1,0,0,0,41)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_availability_service_went_down','Service Went Down','','',1,0,0,0,41)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_availability_service_restored','Service Restored','','',1,0,0,0,41)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_availability_duration','Duration','','',1,0,0,0,41)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_availability_availability','Availability','','',1,0,0,0,41)

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('services','Services','','',1,0,0,0)


END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220706055604_SeedLocalizationStaticKeys11')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220706055604_SeedLocalizationStaticKeys11', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220707055350_SeedLocalizationStaticKeys12')
BEGIN

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData])
    values('contacts','Contacts','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData])
    values('location_details','Location Details','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData])
    values('service_group_details','Service Group Details','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData])
    values('service_point_details','Service Point Details','','',1,0,0,0)


END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220707055350_SeedLocalizationStaticKeys12')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220707055350_SeedLocalizationStaticKeys12', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220712144028_SeedingServicePointAvailabilityScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220712144028_SeedingServicePointAvailabilityScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (200, 41, N'code', 1, 0, 0, 0, 1),
    (201, 41, N'name', 1, 0, 0, 0, 1),
    (202, 41, N'serviceName', 1, 0, 0, 0, 1),
    (203, 41, N'date', 1, 0, 0, 0, 1),
    (204, 41, N'globalMessageCode', 1, 0, 0, 0, 1),
    (205, 41, N'globalMessageDescription', 1, 0, 0, 0, 1),
    (206, 41, N'downtimeCategory', 1, 0, 0, 0, 1),
    (207, 41, N'expectedOperationTime', 1, 0, 0, 0, 1),
    (208, 41, N'actualOperationTime', 1, 0, 0, 0, 1),
    (209, 41, N'uptime', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220712144028_SeedingServicePointAvailabilityScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220712144028_SeedingServicePointAvailabilityScreenColumns')
BEGIN
    INSERT INTO [ColumnPreferences] ([UserId], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt])
    SELECT 1, sc.ScreenId, sc.ColumnName, sc.IsActive, 0, 0
    FROM [ScreenColumns] sc
    where cast(sc.ScreenId as varchar) + '-' + sc.ColumnName not in (
    	select cast(cp.ScreenId as varchar) + '-' + cp.ColumnName 
    	from ColumnPreferences cp where cp.UserId = 1
    ) 
    order by sc.ScreenId, sc.DefaultOrder
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220712144028_SeedingServicePointAvailabilityScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220712144028_SeedingServicePointAvailabilityScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220713115409_UpdateServicePointAvailabilityScreenColumns')
BEGIN

    update [screenColumns] set ColumnName = 'serviceWentDown' where ColumnName = 'expectedOperationTime' and [ScreenId] = 41
    update [screenColumns] set ColumnName = 'serviceRestored' where ColumnName = 'actualOperationTime' and [ScreenId] = 41
    update [screenColumns] set ColumnName = 'availability' where ColumnName = 'uptime' and [ScreenId] = 41
                 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220713115409_UpdateServicePointAvailabilityScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220713115409_UpdateServicePointAvailabilityScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220713120034_SeedServicePointAvailabilityScreenColumn')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220713120034_SeedServicePointAvailabilityScreenColumn')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (210, 41, N'duration', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220713120034_SeedServicePointAvailabilityScreenColumn')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220713120034_SeedServicePointAvailabilityScreenColumn')
BEGIN
    INSERT INTO [ColumnPreferences] ([UserId], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt])
    SELECT 1, sc.ScreenId, sc.ColumnName, sc.IsActive, 0, 0
    FROM [ScreenColumns] sc
    where cast(sc.ScreenId as varchar) + '-' + sc.ColumnName not in (
    	select cast(cp.ScreenId as varchar) + '-' + cp.ColumnName 
    	from ColumnPreferences cp where cp.UserId = 1
    ) 
    order by sc.ScreenId, sc.DefaultOrder
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220713120034_SeedServicePointAvailabilityScreenColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220713120034_SeedServicePointAvailabilityScreenColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714063300_ConvertPeripheralCodeFromIntToString')
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonPeripherals]') AND [c].[name] = N'Code');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonPeripherals] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [tblCommonPeripherals] ALTER COLUMN [Code] nvarchar(50) NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714063300_ConvertPeripheralCodeFromIntToString')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220714063300_ConvertPeripheralCodeFromIntToString', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714064007_ConvertPeripheralTypesCodeFromIntToString')
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonPeripheralsTypes]') AND [c].[name] = N'Code');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonPeripheralsTypes] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [tblCommonPeripheralsTypes] ALTER COLUMN [Code] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714064007_ConvertPeripheralTypesCodeFromIntToString')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220714064007_ConvertPeripheralTypesCodeFromIntToString', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714092533_CreatingContactAndContactTypeEntities')
BEGIN
    CREATE TABLE [tblCommonContacts] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        [Surname] nvarchar(50) NULL,
        [Email] nvarchar(50) NULL,
        [Telephone] nvarchar(50) NULL,
        [Mobile] nvarchar(50) NULL,
        [Status] bit NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonContacts] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714092533_CreatingContactAndContactTypeEntities')
BEGIN
    CREATE TABLE [tblCommonContactTypes] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonContactTypes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714092533_CreatingContactAndContactTypeEntities')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220714092533_CreatingContactAndContactTypeEntities', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714093112_SeedingDataInContactTypes')
BEGIN

    SET IDENTITY_INSERT [dbo].[tblCommonContactTypes] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714093112_SeedingDataInContactTypes')
BEGIN
    INSERT [dbo].[tblCommonContactTypes] ([Id]
          ,[Name]
          ,[IsActive]
          ,[CreatedAt]
          ,[UpdatedAt]) VALUES 
    (1, N'SP operator', 1, 0, 0),
    (2, N'Project Manager', 1, 0, 0),
    (3, N'Location Manager', 1, 0, 0),
    (4, N'Helpdesk', 1, 0, 0),
    (5, N'CIT operator', 1, 0, 0),
    (6, N'Field engineer', 1, 0, 0),
    (7, N'CIT manager', 1, 0, 0)

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714093112_SeedingDataInContactTypes')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220714093112_SeedingDataInContactTypes', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714095933_OneToManyRealationBetweenContactAndTypes')
BEGIN
    ALTER TABLE [tblCommonContacts] ADD [ContactTypeId] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714095933_OneToManyRealationBetweenContactAndTypes')
BEGIN
    CREATE INDEX [IX_tblCommonContacts_ContactTypeId] ON [tblCommonContacts] ([ContactTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714095933_OneToManyRealationBetweenContactAndTypes')
BEGIN
    ALTER TABLE [tblCommonContacts] ADD CONSTRAINT [FK_tblCommonContacts_tblCommonContactTypes_ContactTypeId] FOREIGN KEY ([ContactTypeId]) REFERENCES [tblCommonContactTypes] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714095933_OneToManyRealationBetweenContactAndTypes')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220714095933_OneToManyRealationBetweenContactAndTypes', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714134159_ManyToManyRealationBetweenContactAndTypesTable')
BEGIN
    CREATE TABLE [tblCommonContactContactTypes] (
        [Id] int NOT NULL IDENTITY,
        [ContactTypeId] int NOT NULL,
        [ContactId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonContactContactTypes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonContactContactTypes_tblCommonContacts_ContactId] FOREIGN KEY ([ContactId]) REFERENCES [tblCommonContacts] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonContactContactTypes_tblCommonContactTypes_ContactTypeId] FOREIGN KEY ([ContactTypeId]) REFERENCES [tblCommonContactTypes] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714134159_ManyToManyRealationBetweenContactAndTypesTable')
BEGIN
    CREATE INDEX [IX_tblCommonContactContactTypes_ContactId] ON [tblCommonContactContactTypes] ([ContactId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714134159_ManyToManyRealationBetweenContactAndTypesTable')
BEGIN
    CREATE INDEX [IX_tblCommonContactContactTypes_ContactTypeId] ON [tblCommonContactContactTypes] ([ContactTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714134159_ManyToManyRealationBetweenContactAndTypesTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220714134159_ManyToManyRealationBetweenContactAndTypesTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714135944_ManyToManyRealationBetweenContactAndOrganizationTable')
BEGIN
    CREATE TABLE [tblCommonContactOrganizations] (
        [Id] int NOT NULL IDENTITY,
        [OrganizationId] int NOT NULL,
        [ContactId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonContactOrganizations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonContactOrganizations_tblCommonContacts_ContactId] FOREIGN KEY ([ContactId]) REFERENCES [tblCommonContacts] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonContactOrganizations_tblCommonOrganizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [tblCommonOrganizations] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714135944_ManyToManyRealationBetweenContactAndOrganizationTable')
BEGIN
    CREATE INDEX [IX_tblCommonContactOrganizations_ContactId] ON [tblCommonContactOrganizations] ([ContactId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714135944_ManyToManyRealationBetweenContactAndOrganizationTable')
BEGIN
    CREATE INDEX [IX_tblCommonContactOrganizations_OrganizationId] ON [tblCommonContactOrganizations] ([OrganizationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714135944_ManyToManyRealationBetweenContactAndOrganizationTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220714135944_ManyToManyRealationBetweenContactAndOrganizationTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714140246_SeedingContactScreenName')
BEGIN

 SET IDENTITY_INSERT [dbo].[tblCommonContactTypes] OFF
                    SET IDENTITY_INSERT [dbo].[Screens] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714140246_SeedingContactScreenName')
BEGIN
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ApplicationId]) 
                    VALUES 
                    (42, N'contacts', 1, 0, 0, 1)
                    SET IDENTITY_INSERT [dbo].[Screens] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220714140246_SeedingContactScreenName')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220714140246_SeedingContactScreenName', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718051815_RemovingOneToManyRelationOfContactWithType')
BEGIN
    ALTER TABLE [tblCommonContacts] DROP CONSTRAINT [FK_tblCommonContacts_tblCommonContactTypes_ContactTypeId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718051815_RemovingOneToManyRelationOfContactWithType')
BEGIN
    DROP INDEX [IX_tblCommonContacts_ContactTypeId] ON [tblCommonContacts];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718051815_RemovingOneToManyRelationOfContactWithType')
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonContacts]') AND [c].[name] = N'ContactTypeId');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonContacts] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [tblCommonContacts] DROP COLUMN [ContactTypeId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718051815_RemovingOneToManyRelationOfContactWithType')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220718051815_RemovingOneToManyRelationOfContactWithType', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718063501_SeedLocalizationStaticKeys13')
BEGIN

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('contacts','Contacts','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('contacts_name','Name','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('contacts_surname','Surname','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('contacts_telephone','Telephone','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('contacts_phoneNumber','Phone Number','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('contacts_email','Email','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('contacts_contact_type','Contact Type','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('contacts_user_status','User Status','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('contacts_fixed_line','Fixed Line','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('contact_details','Contact Details','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_operator','SP Operator','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('project_manager','Project Manager','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('location_manager','Location Manager','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('helpdesk','Helpdesk','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('cit_operator','CIT Operator','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('field_engineer','Field Engineer','','',1,0,0,0,42)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('cit_manager','CIT Manager','','',1,0,0,0,42)



END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718063501_SeedLocalizationStaticKeys13')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220718063501_SeedLocalizationStaticKeys13', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718065613_SeedContactsScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718065613_SeedContactsScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (211, 42, N'name', 1, 0, 0, 0, 1),
    (212, 42, N'surname', 1, 0, 0, 0, 1),
    (213, 42, N'email', 1, 0, 0, 0, 1),
    (214, 42, N'telephone', 1, 0, 0, 0, 1),
    (215, 42, N'mobile', 1, 0, 0, 0, 1),
    (216, 42, N'status', 1, 0, 0, 0, 1),
    (217, 42, N'contactTypes.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718065613_SeedContactsScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718065613_SeedContactsScreenColumns')
BEGIN
    INSERT INTO [ColumnPreferences] ([UserId], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt])
    SELECT 1, sc.ScreenId, sc.ColumnName, sc.IsActive, 0, 0
    FROM [ScreenColumns] sc
    where cast(sc.ScreenId as varchar) + '-' + sc.ColumnName not in (
    	select cast(cp.ScreenId as varchar) + '-' + cp.ColumnName 
    	from ColumnPreferences cp where cp.UserId = 1
    ) 
    order by sc.ScreenId, sc.DefaultOrder
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718065613_SeedContactsScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220718065613_SeedContactsScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718094953_ManyToManyRealationBetweenContactAndServicePointTable')
BEGIN
    CREATE TABLE [tblCommonContactServicePoints] (
        [Id] int NOT NULL IDENTITY,
        [ServicePointId] int NOT NULL,
        [ContactId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonContactServicePoints] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonContactServicePoints_tblCommonContacts_ContactId] FOREIGN KEY ([ContactId]) REFERENCES [tblCommonContacts] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonContactServicePoints_tblCommonServicePoints_ServicePointId] FOREIGN KEY ([ServicePointId]) REFERENCES [tblCommonServicePoints] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718094953_ManyToManyRealationBetweenContactAndServicePointTable')
BEGIN
    CREATE INDEX [IX_tblCommonContactServicePoints_ContactId] ON [tblCommonContactServicePoints] ([ContactId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718094953_ManyToManyRealationBetweenContactAndServicePointTable')
BEGIN
    CREATE INDEX [IX_tblCommonContactServicePoints_ServicePointId] ON [tblCommonContactServicePoints] ([ServicePointId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718094953_ManyToManyRealationBetweenContactAndServicePointTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220718094953_ManyToManyRealationBetweenContactAndServicePointTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718105105_ManyToManyRealationBetweenContactAndLocationTable')
BEGIN
    CREATE TABLE [tblCommonContactLocations] (
        [Id] int NOT NULL IDENTITY,
        [LocationId] int NOT NULL,
        [ContactId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonContactLocations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonContactLocations_tblCommonContacts_ContactId] FOREIGN KEY ([ContactId]) REFERENCES [tblCommonContacts] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonContactLocations_tblCommonLocations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [tblCommonLocations] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718105105_ManyToManyRealationBetweenContactAndLocationTable')
BEGIN
    CREATE INDEX [IX_tblCommonContactLocations_ContactId] ON [tblCommonContactLocations] ([ContactId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718105105_ManyToManyRealationBetweenContactAndLocationTable')
BEGIN
    CREATE INDEX [IX_tblCommonContactLocations_LocationId] ON [tblCommonContactLocations] ([LocationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718105105_ManyToManyRealationBetweenContactAndLocationTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220718105105_ManyToManyRealationBetweenContactAndLocationTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718105541_ManyToManyRealationBetweenContactAndServicePointGroupTable')
BEGIN
    CREATE TABLE [tblCommonContactServicePointGroups] (
        [Id] int NOT NULL IDENTITY,
        [ServicePointGroupId] int NOT NULL,
        [ContactId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonContactServicePointGroups] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonContactServicePointGroups_tblCommonContacts_ContactId] FOREIGN KEY ([ContactId]) REFERENCES [tblCommonContacts] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonContactServicePointGroups_tblCommonServicePointGroups_ServicePointGroupId] FOREIGN KEY ([ServicePointGroupId]) REFERENCES [tblCommonServicePointGroups] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718105541_ManyToManyRealationBetweenContactAndServicePointGroupTable')
BEGIN
    CREATE INDEX [IX_tblCommonContactServicePointGroups_ContactId] ON [tblCommonContactServicePointGroups] ([ContactId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718105541_ManyToManyRealationBetweenContactAndServicePointGroupTable')
BEGIN
    CREATE INDEX [IX_tblCommonContactServicePointGroups_ServicePointGroupId] ON [tblCommonContactServicePointGroups] ([ServicePointGroupId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220718105541_ManyToManyRealationBetweenContactAndServicePointGroupTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220718105541_ManyToManyRealationBetweenContactAndServicePointGroupTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220719092444_SeedLocalizationStaticKeys14')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organization_details','Organization Details','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organizations_allowed_domains','Allowed Domains','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('contactTypes','Contact Types','','',1,0,0,0)


END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220719092444_SeedLocalizationStaticKeys14')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220719092444_SeedLocalizationStaticKeys14', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220721102550_SeedLocalizationStaticKeys15')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('remove','Remove','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData])
    values('contact','Contact','','',1,0,0,0)


END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220721102550_SeedLocalizationStaticKeys15')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220721102550_SeedLocalizationStaticKeys15', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220721104546_SeedLocalizationStaticKeys16')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('remove_msg','Are you sure to remove this item ?','','',1,0,0,0)


END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220721104546_SeedLocalizationStaticKeys16')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220721104546_SeedLocalizationStaticKeys16', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220721142725_AllowedDomainsColumnAddedInOrganization')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD [AllowedDomains] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220721142725_AllowedDomainsColumnAddedInOrganization')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220721142725_AllowedDomainsColumnAddedInOrganization', N'5.0.1');
END;
GO

COMMIT;
GO

