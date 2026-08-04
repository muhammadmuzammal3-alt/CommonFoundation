
Use [TotalCare]
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525115832_AddDownTimeTbales')
BEGIN
    CREATE TABLE [DowntimeMessageCategory] (
        [Id] bigint NOT NULL IDENTITY,
        [ShortDescription] nvarchar(100) NULL,
        [LongDescription] nvarchar(500) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_DowntimeMessageCategory] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525115832_AddDownTimeTbales')
BEGIN
    CREATE TABLE [DowntimeCategorySetup] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        [ParentId] bigint NULL,
        [DowntimeMessageCategoryId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_DowntimeCategorySetup] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DowntimeCategorySetup_DowntimeCategorySetup_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [DowntimeCategorySetup] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DowntimeCategorySetup_DowntimeMessageCategory_DowntimeMessageCategoryId] FOREIGN KEY ([DowntimeMessageCategoryId]) REFERENCES [DowntimeMessageCategory] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525115832_AddDownTimeTbales')
BEGIN
    CREATE TABLE [DowntimeMessageOrganizations] (
        [Id] bigint NOT NULL IDENTITY,
        [DowntimeMessageCategoryId] bigint NOT NULL,
        [OrganizationId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_DowntimeMessageOrganizations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DowntimeMessageOrganizations_DowntimeMessageCategory_DowntimeMessageCategoryId] FOREIGN KEY ([DowntimeMessageCategoryId]) REFERENCES [DowntimeMessageCategory] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525115832_AddDownTimeTbales')
BEGIN
    CREATE UNIQUE INDEX [IX_DowntimeCategorySetup_DowntimeMessageCategoryId] ON [DowntimeCategorySetup] ([DowntimeMessageCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525115832_AddDownTimeTbales')
BEGIN
    CREATE INDEX [IX_DowntimeCategorySetup_ParentId] ON [DowntimeCategorySetup] ([ParentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525115832_AddDownTimeTbales')
BEGIN
    CREATE INDEX [IX_DowntimeMessageOrganizations_DowntimeMessageCategoryId] ON [DowntimeMessageOrganizations] ([DowntimeMessageCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525115832_AddDownTimeTbales')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220525115832_AddDownTimeTbales', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527064917_AddDownTimeGlobalMessagesEntity')
BEGIN
    CREATE TABLE [DowntimeCategoryGlobalMessages] (
        [Id] bigint NOT NULL IDENTITY,
        [DowntimeCategorySetupId] bigint NOT NULL,
        [GlobalMessageId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_DowntimeCategoryGlobalMessages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DowntimeCategoryGlobalMessages_DowntimeCategorySetup_DowntimeCategorySetupId] FOREIGN KEY ([DowntimeCategorySetupId]) REFERENCES [DowntimeCategorySetup] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_DowntimeCategoryGlobalMessages_tblTCGlobalMessages_GlobalMessageId] FOREIGN KEY ([GlobalMessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527064917_AddDownTimeGlobalMessagesEntity')
BEGIN
    CREATE INDEX [IX_DowntimeCategoryGlobalMessages_DowntimeCategorySetupId] ON [DowntimeCategoryGlobalMessages] ([DowntimeCategorySetupId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527064917_AddDownTimeGlobalMessagesEntity')
BEGIN
    CREATE INDEX [IX_DowntimeCategoryGlobalMessages_GlobalMessageId] ON [DowntimeCategoryGlobalMessages] ([GlobalMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527064917_AddDownTimeGlobalMessagesEntity')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220527064917_AddDownTimeGlobalMessagesEntity', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527071816_AddOneToManyRelationOfDownTimeGlobalMessages')
BEGIN
    DROP INDEX [IX_DowntimeCategorySetup_DowntimeMessageCategoryId] ON [DowntimeCategorySetup];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527071816_AddOneToManyRelationOfDownTimeGlobalMessages')
BEGIN
    CREATE INDEX [IX_DowntimeCategorySetup_DowntimeMessageCategoryId] ON [DowntimeCategorySetup] ([DowntimeMessageCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527071816_AddOneToManyRelationOfDownTimeGlobalMessages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220527071816_AddOneToManyRelationOfDownTimeGlobalMessages', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527074929_AddOneToManyRelationForCategorySetup')
BEGIN
    ALTER TABLE [DowntimeCategoryGlobalMessages] DROP CONSTRAINT [FK_DowntimeCategoryGlobalMessages_tblTCGlobalMessages_GlobalMessageId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527074929_AddOneToManyRelationForCategorySetup')
BEGIN
    DROP INDEX [IX_DowntimeCategoryGlobalMessages_GlobalMessageId] ON [DowntimeCategoryGlobalMessages];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527074929_AddOneToManyRelationForCategorySetup')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD [DowntimeCategoryGlobalMessagesEntityId] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527074929_AddOneToManyRelationForCategorySetup')
BEGIN
    CREATE INDEX [IX_tblTCGlobalMessages_DowntimeCategoryGlobalMessagesEntityId] ON [tblTCGlobalMessages] ([DowntimeCategoryGlobalMessagesEntityId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527074929_AddOneToManyRelationForCategorySetup')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD CONSTRAINT [FK_tblTCGlobalMessages_DowntimeCategoryGlobalMessages_DowntimeCategoryGlobalMessagesEntityId] FOREIGN KEY ([DowntimeCategoryGlobalMessagesEntityId]) REFERENCES [DowntimeCategoryGlobalMessages] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527074929_AddOneToManyRelationForCategorySetup')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220527074929_AddOneToManyRelationForCategorySetup', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220527084851_ChangeFieldNameInDTGlobalMsgs')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220527084851_ChangeFieldNameInDTGlobalMsgs', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220607113400_SeedServicesViewIfNotInDatabase')
BEGIN

    IF NOT EXISTS(SELECT 1 FROM sys.sysobjects WHERE id = OBJECT_ID(N'dbo.ServicesView')) 
    BEGIN
    EXEC sp_executesql N'CREATE View [dbo].[ServicesView] As
                                    SELECT s.[Id]
    									  ,s.[ServiceName]
    									  ,s.[Description]
    									  ,s.[IsActive]
    									  ,isNull((
                                    select top 1 sSP.IsCritical from [TotalCare].[dbo].[tblTCServicesServicePoints] sSP
                                    where s.Id = sSp.ServicesId
                                    ),0) [IsCritical]
                                    FROM [TotalCare].[dbo].[tblTCServices] s'
    END
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220607113400_SeedServicesViewIfNotInDatabase')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220607113400_SeedServicesViewIfNotInDatabase', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613121255_DeleteDownTimeGlobalMessagesTable')
BEGIN

    IF (OBJECT_ID('dbo.FK_DowntimeCategoryGlobalMessages_DowntimeCategorySetup_DowntimeCategorySetupId', 'F') IS NOT NULL)
    BEGIN
        ALTER TABLE dbo.DowntimeCategoryGlobalMessages DROP CONSTRAINT FK_DowntimeCategoryGlobalMessages_DowntimeCategorySetup_DowntimeCategorySetupId
    END

    IF (OBJECT_ID('dbo.FK_DowntimeCategoryGlobalMessages_tblTCGlobalMessages_GlobalMessageId', 'F') IS NOT NULL)
    BEGIN
        ALTER TABLE dbo.DowntimeCategoryGlobalMessages DROP CONSTRAINT FK_DowntimeCategoryGlobalMessages_tblTCGlobalMessages_GlobalMessageId
    END

    IF (OBJECT_ID('dbo.FK_tblTCGlobalMessages_DowntimeCategoryGlobalMessages_DowntimeCategoryGlobalMessagesEntityId', 'F') IS NOT NULL)
    BEGIN
        ALTER TABLE dbo.tblTCGlobalMessages DROP CONSTRAINT FK_tblTCGlobalMessages_DowntimeCategoryGlobalMessages_DowntimeCategoryGlobalMessagesEntityId
    END

    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DowntimeCategoryGlobalMessages]') AND type in (N'U'))
    	DROP TABLE [dbo].[DowntimeCategoryGlobalMessages]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613121255_DeleteDownTimeGlobalMessagesTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220613121255_DeleteDownTimeGlobalMessagesTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    ALTER TABLE [DowntimeCategorySetup] DROP CONSTRAINT [FK_DowntimeCategorySetup_DowntimeCategorySetup_ParentId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    ALTER TABLE [DowntimeCategorySetup] DROP CONSTRAINT [FK_DowntimeCategorySetup_DowntimeMessageCategory_DowntimeMessageCategoryId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    ALTER TABLE [DowntimeMessageOrganizations] DROP CONSTRAINT [FK_DowntimeMessageOrganizations_DowntimeMessageCategory_DowntimeMessageCategoryId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    ALTER TABLE [DowntimeMessageOrganizations] DROP CONSTRAINT [PK_DowntimeMessageOrganizations];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    ALTER TABLE [DowntimeMessageCategory] DROP CONSTRAINT [PK_DowntimeMessageCategory];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    ALTER TABLE [DowntimeCategorySetup] DROP CONSTRAINT [PK_DowntimeCategorySetup];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    EXEC sp_rename N'[DowntimeMessageOrganizations]', N'tblTcDowntimeMessageOrganizations';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    EXEC sp_rename N'[DowntimeMessageCategory]', N'tblTcDowntimeMessageCategory';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    EXEC sp_rename N'[DowntimeCategorySetup]', N'tblTcDowntimeCategorySetup';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    EXEC sp_rename N'[tblTcDowntimeMessageOrganizations].[IX_DowntimeMessageOrganizations_DowntimeMessageCategoryId]', N'IX_tblTcDowntimeMessageOrganizations_DowntimeMessageCategoryId', N'INDEX';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    EXEC sp_rename N'[tblTcDowntimeCategorySetup].[IX_DowntimeCategorySetup_ParentId]', N'IX_tblTcDowntimeCategorySetup_ParentId', N'INDEX';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    EXEC sp_rename N'[tblTcDowntimeCategorySetup].[IX_DowntimeCategorySetup_DowntimeMessageCategoryId]', N'IX_tblTcDowntimeCategorySetup_DowntimeMessageCategoryId', N'INDEX';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    ALTER TABLE [tblTcDowntimeMessageOrganizations] ADD CONSTRAINT [PK_tblTcDowntimeMessageOrganizations] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    ALTER TABLE [tblTcDowntimeMessageCategory] ADD CONSTRAINT [PK_tblTcDowntimeMessageCategory] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    ALTER TABLE [tblTcDowntimeCategorySetup] ADD CONSTRAINT [PK_tblTcDowntimeCategorySetup] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    ALTER TABLE [tblTcDowntimeCategorySetup] ADD CONSTRAINT [FK_tblTcDowntimeCategorySetup_tblTcDowntimeCategorySetup_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [tblTcDowntimeCategorySetup] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    ALTER TABLE [tblTcDowntimeCategorySetup] ADD CONSTRAINT [FK_tblTcDowntimeCategorySetup_tblTcDowntimeMessageCategory_DowntimeMessageCategoryId] FOREIGN KEY ([DowntimeMessageCategoryId]) REFERENCES [tblTcDowntimeMessageCategory] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    ALTER TABLE [tblTcDowntimeMessageOrganizations] ADD CONSTRAINT [FK_tblTcDowntimeMessageOrganizations_tblTcDowntimeMessageCategory_DowntimeMessageCategoryId] FOREIGN KEY ([DowntimeMessageCategoryId]) REFERENCES [tblTcDowntimeMessageCategory] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614060859_CorrectingDowntimeTbleNames')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220614060859_CorrectingDowntimeTbleNames', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614110140_RemoveDowntimeTablesIfExists')
BEGIN

    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ConsoleGlobalCategoryMapping]') AND type in (N'U'))
    DROP TABLE [dbo].[ConsoleGlobalCategoryMapping]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614110140_RemoveDowntimeTablesIfExists')
BEGIN
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ConsoleGlobalMessageMapping]') AND type in (N'U'))
    DROP TABLE [dbo].[ConsoleGlobalMessageMapping]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614110140_RemoveDowntimeTablesIfExists')
BEGIN
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ConsoleOperationalStatusMapping]') AND type in (N'U'))
    DROP TABLE [dbo].[ConsoleOperationalStatusMapping]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614110140_RemoveDowntimeTablesIfExists')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220614110140_RemoveDowntimeTablesIfExists', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614125044_CreateingOneToManyRelationOfDowntimeCategorySetupWithGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD [DowntimeCategorySetupId] bigint NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614125044_CreateingOneToManyRelationOfDowntimeCategorySetupWithGlobalMessages')
BEGIN

                    UPDATE tblTCGlobalMessages SET DowntimeCategorySetupId = (Select max(Id) from tblTcDowntimeCategorySetup);

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614125044_CreateingOneToManyRelationOfDowntimeCategorySetupWithGlobalMessages')
BEGIN
    CREATE INDEX [IX_tblTCGlobalMessages_DowntimeCategorySetupId] ON [tblTCGlobalMessages] ([DowntimeCategorySetupId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614125044_CreateingOneToManyRelationOfDowntimeCategorySetupWithGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD CONSTRAINT [FK_tblTCGlobalMessages_tblTcDowntimeCategorySetup_DowntimeCategorySetupId] FOREIGN KEY ([DowntimeCategorySetupId]) REFERENCES [tblTcDowntimeCategorySetup] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614125044_CreateingOneToManyRelationOfDowntimeCategorySetupWithGlobalMessages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220614125044_CreateingOneToManyRelationOfDowntimeCategorySetupWithGlobalMessages', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614132405_AddSequenceIdInDowntimeCategorySetupTbl')
BEGIN
    ALTER TABLE [tblTcDowntimeCategorySetup] ADD [SequenceId] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614132405_AddSequenceIdInDowntimeCategorySetupTbl')
BEGIN

                    UPDATE tblTcDowntimeCategorySetup SET SequenceId = Id;

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220614132405_AddSequenceIdInDowntimeCategorySetupTbl')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220614132405_AddSequenceIdInDowntimeCategorySetupTbl', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220615064212_MakingDowntimeCategorySetupIdNullable')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [FK_tblTCGlobalMessages_tblTcDowntimeCategorySetup_DowntimeCategorySetupId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220615064212_MakingDowntimeCategorySetupIdNullable')
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCGlobalMessages]') AND [c].[name] = N'DowntimeCategorySetupId');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [tblTCGlobalMessages] ALTER COLUMN [DowntimeCategorySetupId] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220615064212_MakingDowntimeCategorySetupIdNullable')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD CONSTRAINT [FK_tblTCGlobalMessages_tblTcDowntimeCategorySetup_DowntimeCategorySetupId] FOREIGN KEY ([DowntimeCategorySetupId]) REFERENCES [tblTcDowntimeCategorySetup] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220615064212_MakingDowntimeCategorySetupIdNullable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220615064212_MakingDowntimeCategorySetupIdNullable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220616112553_MakingOneToManyRelationBetweenSPandDowntimeCategoryList')
BEGIN
    ALTER TABLE [tblTCServicePoints] ADD [DowntimeMessageCategoryId] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220616112553_MakingOneToManyRelationBetweenSPandDowntimeCategoryList')
BEGIN
    CREATE INDEX [IX_tblTCServicePoints_DowntimeMessageCategoryId] ON [tblTCServicePoints] ([DowntimeMessageCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220616112553_MakingOneToManyRelationBetweenSPandDowntimeCategoryList')
BEGIN
    ALTER TABLE [tblTCServicePoints] ADD CONSTRAINT [FK_tblTCServicePoints_tblTcDowntimeMessageCategory_DowntimeMessageCategoryId] FOREIGN KEY ([DowntimeMessageCategoryId]) REFERENCES [tblTcDowntimeMessageCategory] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220616112553_MakingOneToManyRelationBetweenSPandDowntimeCategoryList')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220616112553_MakingOneToManyRelationBetweenSPandDowntimeCategoryList', N'5.0.1');
END;
GO

COMMIT;
GO

