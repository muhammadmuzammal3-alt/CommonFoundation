
USE [TotalCare]
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628140836_CreateAllowDuplicateMsg')
BEGIN
    CREATE TABLE [tblTcAllowDuplicateMsgs] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        CONSTRAINT [PK_tblTcAllowDuplicateMsgs] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628140836_CreateAllowDuplicateMsg')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220628140836_CreateAllowDuplicateMsg', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628141145_SeedDataInAllowDuplicateMsg')
BEGIN

                            SET IDENTITY_INSERT [dbo].[tblTcAllowDuplicateMsgs]  ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628141145_SeedDataInAllowDuplicateMsg')
BEGIN
    INSERT [dbo].[tblTcAllowDuplicateMsgs] ([Id], [Name]) VALUES 
                            (0,N'No'),
                            (1,N'Only if description is deferent'),
                            (2,N'Always')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628141145_SeedDataInAllowDuplicateMsg')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblTcAllowDuplicateMsgs] OFF
                            
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628141145_SeedDataInAllowDuplicateMsg')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220628141145_SeedDataInAllowDuplicateMsg', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628145452_MakingManyToManyRelationAllowDuplicateMsg')
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCMessageCatalogueMapping]') AND [c].[name] = N'AllowDuplicateMsg');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [tblTCMessageCatalogueMapping] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [tblTCMessageCatalogueMapping] DROP COLUMN [AllowDuplicateMsg];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628145452_MakingManyToManyRelationAllowDuplicateMsg')
BEGIN
    ALTER TABLE [tblTCMessageCatalogueMapping] ADD [AllowDuplicateMsgId] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628145452_MakingManyToManyRelationAllowDuplicateMsg')
BEGIN

                    UPDATE tblTCMessageCatalogueMapping SET AllowDuplicateMsgId = 1;

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628145452_MakingManyToManyRelationAllowDuplicateMsg')
BEGIN
    CREATE INDEX [IX_tblTCMessageCatalogueMapping_AllowDuplicateMsgId] ON [tblTCMessageCatalogueMapping] ([AllowDuplicateMsgId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628145452_MakingManyToManyRelationAllowDuplicateMsg')
BEGIN
    ALTER TABLE [tblTCMessageCatalogueMapping] ADD CONSTRAINT [FK_tblTCMessageCatalogueMapping_tblTcAllowDuplicateMsgs_AllowDuplicateMsgId] FOREIGN KEY ([AllowDuplicateMsgId]) REFERENCES [tblTcAllowDuplicateMsgs] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220628145452_MakingManyToManyRelationAllowDuplicateMsg')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220628145452_MakingManyToManyRelationAllowDuplicateMsg', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220629075607_InsertDegrateAvailabilityInOperationalStatus')
BEGIN

    SET IDENTITY_INSERT [dbo].[TblTcoperationalStatuses] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220629075607_InsertDegrateAvailabilityInOperationalStatus')
BEGIN
    INSERT [dbo].[TblTcoperationalStatuses] ([Id], [Name]) VALUES 
    (5, N'Degrade Availability')
    SET IDENTITY_INSERT [dbo].[TblTcoperationalStatuses] OFF

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220629075607_InsertDegrateAvailabilityInOperationalStatus')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220629075607_InsertDegrateAvailabilityInOperationalStatus', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220704122755_AddWorkingScheduleAssociationWithServices')
BEGIN
    ALTER TABLE [tblTCServices] ADD [WorkingScheduleId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220704122755_AddWorkingScheduleAssociationWithServices')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220704122755_AddWorkingScheduleAssociationWithServices', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220704132126_DropingServicesView')
BEGIN
    DROP VIEW [dbo].[ServicesView];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220704132126_DropingServicesView')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220704132126_DropingServicesView', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220704132337_CreatingNewServicesView')
BEGIN

    IF NOT EXISTS(SELECT 1 FROM sys.sysobjects WHERE id = OBJECT_ID(N'dbo.ServicesView')) 
    BEGIN
    EXEC sp_executesql N'CREATE View [dbo].[ServicesView] As
                                    SELECT s.[Id]
    									  ,s.[ServiceName]
    									  ,s.[Description]
    									  ,s.[IsActive]
                                          ,s.[WorkingScheduleId]
    									  ,isNull((
                                    select top 1 sSP.IsCritical from [TotalCare].[dbo].[tblTCServicesServicePoints] sSP
                                    where s.Id = sSp.ServicesId
                                    ),0) [IsCritical]
                                    FROM [TotalCare].[dbo].[tblTCServices] s'
    END
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220704132337_CreatingNewServicesView')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220704132337_CreatingNewServicesView', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220719092128_AddingServiceDownTable')
BEGIN
    CREATE TABLE [tblTcServiceDowns] (
        [Id] bigint NOT NULL IDENTITY,
        [ServicePointId] bigint NOT NULL,
        [ServicesId] bigint NOT NULL,
        [ServiceWentDown] datetime2 NOT NULL,
        [ServiceRestored] datetime2 NULL,
        [GlobalMessageId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcServiceDowns] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcServiceDowns_tblTCGlobalMessages_GlobalMessageId] FOREIGN KEY ([GlobalMessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcServiceDowns_tblTCServices_ServicesId] FOREIGN KEY ([ServicesId]) REFERENCES [tblTCServices] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220719092128_AddingServiceDownTable')
BEGIN
    CREATE INDEX [IX_tblTcServiceDowns_GlobalMessageId] ON [tblTcServiceDowns] ([GlobalMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220719092128_AddingServiceDownTable')
BEGIN
    CREATE INDEX [IX_tblTcServiceDowns_ServicesId] ON [tblTcServiceDowns] ([ServicesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220719092128_AddingServiceDownTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220719092128_AddingServiceDownTable', N'5.0.1');
END;
GO

COMMIT;
GO

