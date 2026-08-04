
USE [TotalCare]
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220725132606_CreatingAlertTemplateTable')
BEGIN
    CREATE TABLE [tblTcAlertTemplates] (
        [Id] bigint NOT NULL IDENTITY,
        [Code] nvarchar(50) NULL,
        [ShortDescription] nvarchar(100) NULL,
        [LongDescription] nvarchar(500) NULL,
        [OrganizationId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertTemplates] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220725132606_CreatingAlertTemplateTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220725132606_CreatingAlertTemplateTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220725134609_CreatingCommunicationChannelTable')
BEGIN
    CREATE TABLE [tblTcCommunicationChannels] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        CONSTRAINT [PK_tblTcCommunicationChannels] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220725134609_CreatingCommunicationChannelTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220725134609_CreatingCommunicationChannelTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220725134744_SeedingDataInCommunicationChannel')
BEGIN

                            SET IDENTITY_INSERT [dbo].[tblTcCommunicationChannels]  ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220725134744_SeedingDataInCommunicationChannel')
BEGIN
    INSERT [dbo].[tblTcCommunicationChannels] ([Id], [Name]) VALUES 
                            (1,N'Email'),
                            (2,N'SMS'),
                            (3,N'VIBER')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220725134744_SeedingDataInCommunicationChannel')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblTcCommunicationChannels] OFF
                            
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220725134744_SeedingDataInCommunicationChannel')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220725134744_SeedingDataInCommunicationChannel', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727061652_CreatingEmailTable')
BEGIN
    CREATE TABLE [tblTcCommunicationChannelEmails] (
        [Id] bigint NOT NULL IDENTITY,
        [Subject] nvarchar(max) NULL,
        [Body] nvarchar(max) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcCommunicationChannelEmails] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727061652_CreatingEmailTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220727061652_CreatingEmailTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727062311_CreatingSMSTable')
BEGIN
    CREATE TABLE [tblTcCommunicationChannelSMSs] (
        [Id] bigint NOT NULL IDENTITY,
        [Body] nvarchar(160) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcCommunicationChannelSMSs] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727062311_CreatingSMSTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220727062311_CreatingSMSTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727063336_CreatingVIBERTable')
BEGIN
    CREATE TABLE [tblTcCommunicationChannelVIBERs] (
        [Id] bigint NOT NULL IDENTITY,
        [Body] nvarchar(1000) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcCommunicationChannelVIBERs] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727063336_CreatingVIBERTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220727063336_CreatingVIBERTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727094411_OneToManyRelationOfChannelsWithTemplate')
BEGIN
    ALTER TABLE [tblTcAlertTemplates] ADD [CommunicationChannelId] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727094411_OneToManyRelationOfChannelsWithTemplate')
BEGIN
    CREATE INDEX [IX_tblTcAlertTemplates_CommunicationChannelId] ON [tblTcAlertTemplates] ([CommunicationChannelId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727094411_OneToManyRelationOfChannelsWithTemplate')
BEGIN
    ALTER TABLE [tblTcAlertTemplates] ADD CONSTRAINT [FK_tblTcAlertTemplates_tblTcCommunicationChannels_CommunicationChannelId] FOREIGN KEY ([CommunicationChannelId]) REFERENCES [tblTcCommunicationChannels] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727094411_OneToManyRelationOfChannelsWithTemplate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220727094411_OneToManyRelationOfChannelsWithTemplate', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727094845_OneToManyRelationOfChannelEmailWithTemplate')
BEGIN
    ALTER TABLE [tblTcAlertTemplates] ADD [CommunicationChannelEmailId] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727094845_OneToManyRelationOfChannelEmailWithTemplate')
BEGIN
    CREATE INDEX [IX_tblTcAlertTemplates_CommunicationChannelEmailId] ON [tblTcAlertTemplates] ([CommunicationChannelEmailId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727094845_OneToManyRelationOfChannelEmailWithTemplate')
BEGIN
    ALTER TABLE [tblTcAlertTemplates] ADD CONSTRAINT [FK_tblTcAlertTemplates_tblTcCommunicationChannelEmails_CommunicationChannelEmailId] FOREIGN KEY ([CommunicationChannelEmailId]) REFERENCES [tblTcCommunicationChannelEmails] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727094845_OneToManyRelationOfChannelEmailWithTemplate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220727094845_OneToManyRelationOfChannelEmailWithTemplate', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727095145_OneToManyRelationOfChannelSMSWithTemplate')
BEGIN
    ALTER TABLE [tblTcAlertTemplates] ADD [CommunicationChannelSMSId] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727095145_OneToManyRelationOfChannelSMSWithTemplate')
BEGIN
    CREATE INDEX [IX_tblTcAlertTemplates_CommunicationChannelSMSId] ON [tblTcAlertTemplates] ([CommunicationChannelSMSId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727095145_OneToManyRelationOfChannelSMSWithTemplate')
BEGIN
    ALTER TABLE [tblTcAlertTemplates] ADD CONSTRAINT [FK_tblTcAlertTemplates_tblTcCommunicationChannelSMSs_CommunicationChannelSMSId] FOREIGN KEY ([CommunicationChannelSMSId]) REFERENCES [tblTcCommunicationChannelSMSs] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727095145_OneToManyRelationOfChannelSMSWithTemplate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220727095145_OneToManyRelationOfChannelSMSWithTemplate', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727095608_OneToManyRelationOfChannelVIBERWithTemplate')
BEGIN
    ALTER TABLE [tblTcAlertTemplates] ADD [CommunicationChannelVIBERId] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727095608_OneToManyRelationOfChannelVIBERWithTemplate')
BEGIN
    CREATE INDEX [IX_tblTcAlertTemplates_CommunicationChannelVIBERId] ON [tblTcAlertTemplates] ([CommunicationChannelVIBERId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727095608_OneToManyRelationOfChannelVIBERWithTemplate')
BEGIN
    ALTER TABLE [tblTcAlertTemplates] ADD CONSTRAINT [FK_tblTcAlertTemplates_tblTcCommunicationChannelVIBERs_CommunicationChannelVIBERId] FOREIGN KEY ([CommunicationChannelVIBERId]) REFERENCES [tblTcCommunicationChannelVIBERs] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727095608_OneToManyRelationOfChannelVIBERWithTemplate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220727095608_OneToManyRelationOfChannelVIBERWithTemplate', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727133217_CreatingDynamicFieldsTable')
BEGIN
    CREATE TABLE [tblTcCommunicationChannelDynamicFields] (
        [Id] bigint NOT NULL IDENTITY,
        [Label] nvarchar(100) NULL,
        [Value] nvarchar(100) NULL,
        CONSTRAINT [PK_tblTcCommunicationChannelDynamicFields] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727133217_CreatingDynamicFieldsTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220727133217_CreatingDynamicFieldsTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727133412_SeedingDataInCommunicationChannelDynamicFields')
BEGIN

                            SET IDENTITY_INSERT [dbo].[tblTcCommunicationChannelDynamicFields]  ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727133412_SeedingDataInCommunicationChannelDynamicFields')
BEGIN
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
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727133412_SeedingDataInCommunicationChannelDynamicFields')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblTcCommunicationChannelDynamicFields] OFF
                            
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727133412_SeedingDataInCommunicationChannelDynamicFields')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220727133412_SeedingDataInCommunicationChannelDynamicFields', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802075011_IsDefaultTemplateColumnInAlertTemplate')
BEGIN
    ALTER TABLE [tblTcAlertTemplates] ADD [IsDefaultTemplate] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802075011_IsDefaultTemplateColumnInAlertTemplate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220802075011_IsDefaultTemplateColumnInAlertTemplate', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802095332_RemoveBodyLimitInSMS')
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcCommunicationChannelSMSs]') AND [c].[name] = N'Body');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [tblTcCommunicationChannelSMSs] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [tblTcCommunicationChannelSMSs] ALTER COLUMN [Body] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802095332_RemoveBodyLimitInSMS')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220802095332_RemoveBodyLimitInSMS', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802095442_RemoveBodyLimitInViber')
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcCommunicationChannelVIBERs]') AND [c].[name] = N'Body');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [tblTcCommunicationChannelVIBERs] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [tblTcCommunicationChannelVIBERs] ALTER COLUMN [Body] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802095442_RemoveBodyLimitInViber')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220802095442_RemoveBodyLimitInViber', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803071503_CreatingAlertTable')
BEGIN
    CREATE TABLE [tblTcAlerts] (
        [Id] bigint NOT NULL IDENTITY,
        [IsAlertActive] bit NOT NULL,
        [Code] nvarchar(50) NULL,
        [Description] nvarchar(200) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlerts] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803071503_CreatingAlertTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803071503_CreatingAlertTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803072921_CreatingAlertOrganizationTable')
BEGIN
    CREATE TABLE [tblTcAlertOrganizations] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertId] bigint NOT NULL,
        [OrganizationId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertOrganizations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcAlertOrganizations_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803072921_CreatingAlertOrganizationTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertOrganizations_AlertId] ON [tblTcAlertOrganizations] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803072921_CreatingAlertOrganizationTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803072921_CreatingAlertOrganizationTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803073802_CreatingAlertOperationalStatusTable')
BEGIN
    CREATE TABLE [tblTcAlertOperationalStatuses] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertId] bigint NOT NULL,
        [OperationalStatusId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertOperationalStatuses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcAlertOperationalStatuses_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcAlertOperationalStatuses_TblTcoperationalStatuses_OperationalStatusId] FOREIGN KEY ([OperationalStatusId]) REFERENCES [TblTcoperationalStatuses] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803073802_CreatingAlertOperationalStatusTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertOperationalStatuses_AlertId] ON [tblTcAlertOperationalStatuses] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803073802_CreatingAlertOperationalStatusTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertOperationalStatuses_OperationalStatusId] ON [tblTcAlertOperationalStatuses] ([OperationalStatusId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803073802_CreatingAlertOperationalStatusTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803073802_CreatingAlertOperationalStatusTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803074546_CreatingAlertGlobalCategoryTable')
BEGIN
    CREATE TABLE [tblTcAlertGlobalCategories] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertId] bigint NOT NULL,
        [GlobalCategoryId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertGlobalCategories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcAlertGlobalCategories_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcAlertGlobalCategories_tblTCGlobalCategories_GlobalCategoryId] FOREIGN KEY ([GlobalCategoryId]) REFERENCES [tblTCGlobalCategories] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803074546_CreatingAlertGlobalCategoryTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertGlobalCategories_AlertId] ON [tblTcAlertGlobalCategories] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803074546_CreatingAlertGlobalCategoryTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertGlobalCategories_GlobalCategoryId] ON [tblTcAlertGlobalCategories] ([GlobalCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803074546_CreatingAlertGlobalCategoryTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803074546_CreatingAlertGlobalCategoryTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803075344_CreatingAlertGlobalMessageTable')
BEGIN
    CREATE TABLE [tblTcAlertGlobalMessages] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertId] bigint NOT NULL,
        [GlobalMessageId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertGlobalMessages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcAlertGlobalMessages_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcAlertGlobalMessages_tblTCGlobalMessages_GlobalMessageId] FOREIGN KEY ([GlobalMessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803075344_CreatingAlertGlobalMessageTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertGlobalMessages_AlertId] ON [tblTcAlertGlobalMessages] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803075344_CreatingAlertGlobalMessageTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertGlobalMessages_GlobalMessageId] ON [tblTcAlertGlobalMessages] ([GlobalMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803075344_CreatingAlertGlobalMessageTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803075344_CreatingAlertGlobalMessageTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803075928_CreatingAlertServicePointGroupTable')
BEGIN
    CREATE TABLE [tblTcAlertServicePointGroups] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertId] bigint NOT NULL,
        [ServicePointGroupId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertServicePointGroups] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcAlertServicePointGroups_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803075928_CreatingAlertServicePointGroupTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertServicePointGroups_AlertId] ON [tblTcAlertServicePointGroups] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803075928_CreatingAlertServicePointGroupTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803075928_CreatingAlertServicePointGroupTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803080502_CreatingAlertServicePointTable')
BEGIN
    CREATE TABLE [tblTcAlertServicePoints] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertId] bigint NOT NULL,
        [ServicePointId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertServicePoints] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcAlertServicePoints_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803080502_CreatingAlertServicePointTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertServicePoints_AlertId] ON [tblTcAlertServicePoints] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803080502_CreatingAlertServicePointTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803080502_CreatingAlertServicePointTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803081529_CreatingUserTypesTable')
BEGIN
    CREATE TABLE [tblTcUserTypes] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(200) NULL,
        CONSTRAINT [PK_tblTcUserTypes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803081529_CreatingUserTypesTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803081529_CreatingUserTypesTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803081738_SeedingDataInUserTypes')
BEGIN

                            SET IDENTITY_INSERT [dbo].[tblTcUserTypes] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803081738_SeedingDataInUserTypes')
BEGIN
    INSERT [dbo].[tblTcUserTypes]([Id], [Name]) VALUES 
                            (1,N'SP Operator'),
                            (2,N'Location Manager'),
                            (3,N'Project Manager'),
                            (4,N'Helpdesk'),
                            (5,N'CIT Operator'),
                            (6,N'CIT Manager'),
                            (7,N'Field Engineer'),
                            (8,N'UNIXFOR Incident Management Platform')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803081738_SeedingDataInUserTypes')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblTcUserTypes] OFF
                            
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803081738_SeedingDataInUserTypes')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803081738_SeedingDataInUserTypes', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803082848_CreatingAlertUserTypesTable')
BEGIN
    CREATE TABLE [tblTcAlertUserTypes] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertId] bigint NOT NULL,
        [UserTypesId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertUserTypes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcAlertUserTypes_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcAlertUserTypes_tblTcUserTypes_UserTypesId] FOREIGN KEY ([UserTypesId]) REFERENCES [tblTcUserTypes] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803082848_CreatingAlertUserTypesTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertUserTypes_AlertId] ON [tblTcAlertUserTypes] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803082848_CreatingAlertUserTypesTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertUserTypes_UserTypesId] ON [tblTcAlertUserTypes] ([UserTypesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803082848_CreatingAlertUserTypesTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803082848_CreatingAlertUserTypesTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803093045_CreatingAlertUserTable')
BEGIN
    CREATE TABLE [tblTcAlertUsers] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertId] bigint NOT NULL,
        [UserId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertUsers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcAlertUsers_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803093045_CreatingAlertUserTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertUsers_AlertId] ON [tblTcAlertUsers] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803093045_CreatingAlertUserTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803093045_CreatingAlertUserTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803100035_CreatingAlertUserGroupTable')
BEGIN
    CREATE TABLE [tblTcAlertUserGroups] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertId] bigint NOT NULL,
        [UserGroupId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertUserGroups] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcAlertUserGroups_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803100035_CreatingAlertUserGroupTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertUserGroups_AlertId] ON [tblTcAlertUserGroups] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803100035_CreatingAlertUserGroupTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803100035_CreatingAlertUserGroupTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803102350_AddingEmailColumnInAlert')
BEGIN
    ALTER TABLE [tblTcAlerts] ADD [Emails] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803102350_AddingEmailColumnInAlert')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803102350_AddingEmailColumnInAlert', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803110208_CreatingAlertNotificationTable')
BEGIN
    CREATE TABLE [tblTcAlertNotifications] (
        [Id] bigint NOT NULL IDENTITY,
        [SendNotification] bit NOT NULL,
        [UponTriggered] bit NOT NULL,
        [TriggerAfter] time NULL,
        [IgnoreAlert] bit NOT NULL,
        [IgnoreAlertTime] time NULL,
        [WorkingSchedule] bit NULL,
        [SendNotificationInActive] bit NOT NULL,
        [Error] bit NOT NULL,
        [Warning] bit NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertNotifications] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803110208_CreatingAlertNotificationTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803110208_CreatingAlertNotificationTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803110652_AddingNotificationIdColumnInAlert')
BEGIN
    ALTER TABLE [tblTcAlerts] ADD [AlertNotificationId] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803110652_AddingNotificationIdColumnInAlert')
BEGIN
    CREATE INDEX [IX_tblTcAlerts_AlertNotificationId] ON [tblTcAlerts] ([AlertNotificationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803110652_AddingNotificationIdColumnInAlert')
BEGIN
    ALTER TABLE [tblTcAlerts] ADD CONSTRAINT [FK_tblTcAlerts_tblTcAlertNotifications_AlertNotificationId] FOREIGN KEY ([AlertNotificationId]) REFERENCES [tblTcAlertNotifications] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803110652_AddingNotificationIdColumnInAlert')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803110652_AddingNotificationIdColumnInAlert', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803112621_CreatingNotificationAlertTemplateTable')
BEGIN
    CREATE TABLE [tblTcNotificationAlertTemplates] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertTemplateId] bigint NOT NULL,
        [AlertNotificationId] bigint NOT NULL,
        [IsResolution] bit NOT NULL,
        [IsEnable] bit NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcNotificationAlertTemplates] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcNotificationAlertTemplates_tblTcAlertNotifications_AlertNotificationId] FOREIGN KEY ([AlertNotificationId]) REFERENCES [tblTcAlertNotifications] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcNotificationAlertTemplates_tblTcAlertTemplates_AlertTemplateId] FOREIGN KEY ([AlertTemplateId]) REFERENCES [tblTcAlertTemplates] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803112621_CreatingNotificationAlertTemplateTable')
BEGIN
    CREATE INDEX [IX_tblTcNotificationAlertTemplates_AlertNotificationId] ON [tblTcNotificationAlertTemplates] ([AlertNotificationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803112621_CreatingNotificationAlertTemplateTable')
BEGIN
    CREATE INDEX [IX_tblTcNotificationAlertTemplates_AlertTemplateId] ON [tblTcNotificationAlertTemplates] ([AlertTemplateId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803112621_CreatingNotificationAlertTemplateTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803112621_CreatingNotificationAlertTemplateTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803114713_CreatingAlertReminderTable')
BEGIN
    CREATE TABLE [tblTcAlertReminders] (
        [Id] bigint NOT NULL IDENTITY,
        [EnableReminder] bit NOT NULL,
        [Description] nvarchar(200) NULL,
        [RemiderAfterTrigger] time NULL,
        [EnableRecurrent] bit NOT NULL,
        [RecurrentTime] time NULL,
        [WorkingSchedule] bit NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertReminders] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803114713_CreatingAlertReminderTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803114713_CreatingAlertReminderTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803115028_AddingReminderIdColumnInAlert')
BEGIN
    ALTER TABLE [tblTcAlerts] DROP CONSTRAINT [FK_tblTcAlerts_tblTcAlertNotifications_AlertNotificationId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803115028_AddingReminderIdColumnInAlert')
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcAlerts]') AND [c].[name] = N'AlertNotificationId');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [tblTcAlerts] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [tblTcAlerts] ALTER COLUMN [AlertNotificationId] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803115028_AddingReminderIdColumnInAlert')
BEGIN
    ALTER TABLE [tblTcAlerts] ADD [AlertReminderId] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803115028_AddingReminderIdColumnInAlert')
BEGIN
    CREATE INDEX [IX_tblTcAlerts_AlertReminderId] ON [tblTcAlerts] ([AlertReminderId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803115028_AddingReminderIdColumnInAlert')
BEGIN
    ALTER TABLE [tblTcAlerts] ADD CONSTRAINT [FK_tblTcAlerts_tblTcAlertNotifications_AlertNotificationId] FOREIGN KEY ([AlertNotificationId]) REFERENCES [tblTcAlertNotifications] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803115028_AddingReminderIdColumnInAlert')
BEGIN
    ALTER TABLE [tblTcAlerts] ADD CONSTRAINT [FK_tblTcAlerts_tblTcAlertReminders_AlertReminderId] FOREIGN KEY ([AlertReminderId]) REFERENCES [tblTcAlertReminders] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803115028_AddingReminderIdColumnInAlert')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803115028_AddingReminderIdColumnInAlert', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803115946_CreatingReminderUserTypesTable')
BEGIN
    CREATE TABLE [tblTcReminderUserTypes] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertReminderId] bigint NOT NULL,
        [UserTypesId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcReminderUserTypes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcReminderUserTypes_tblTcAlertReminders_AlertReminderId] FOREIGN KEY ([AlertReminderId]) REFERENCES [tblTcAlertReminders] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcReminderUserTypes_tblTcUserTypes_UserTypesId] FOREIGN KEY ([UserTypesId]) REFERENCES [tblTcUserTypes] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803115946_CreatingReminderUserTypesTable')
BEGIN
    CREATE INDEX [IX_tblTcReminderUserTypes_AlertReminderId] ON [tblTcReminderUserTypes] ([AlertReminderId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803115946_CreatingReminderUserTypesTable')
BEGIN
    CREATE INDEX [IX_tblTcReminderUserTypes_UserTypesId] ON [tblTcReminderUserTypes] ([UserTypesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803115946_CreatingReminderUserTypesTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803115946_CreatingReminderUserTypesTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803121938_CreatingReminderUserTable')
BEGIN
    CREATE TABLE [tblTcReminderUsers] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertReminderId] bigint NOT NULL,
        [UserId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcReminderUsers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcReminderUsers_tblTcAlertReminders_AlertReminderId] FOREIGN KEY ([AlertReminderId]) REFERENCES [tblTcAlertReminders] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803121938_CreatingReminderUserTable')
BEGIN
    CREATE INDEX [IX_tblTcReminderUsers_AlertReminderId] ON [tblTcReminderUsers] ([AlertReminderId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803121938_CreatingReminderUserTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803121938_CreatingReminderUserTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803122706_CreatingReminderUserGroupTable')
BEGIN
    CREATE TABLE [tblTcReminderUserGroups] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertReminderId] bigint NOT NULL,
        [UserGroupId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcReminderUserGroups] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcReminderUserGroups_tblTcAlertReminders_AlertReminderId] FOREIGN KEY ([AlertReminderId]) REFERENCES [tblTcAlertReminders] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803122706_CreatingReminderUserGroupTable')
BEGIN
    CREATE INDEX [IX_tblTcReminderUserGroups_AlertReminderId] ON [tblTcReminderUserGroups] ([AlertReminderId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803122706_CreatingReminderUserGroupTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803122706_CreatingReminderUserGroupTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803123126_AddingEmailColumnInReminder')
BEGIN
    ALTER TABLE [tblTcAlertReminders] ADD [Emails] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803123126_AddingEmailColumnInReminder')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803123126_AddingEmailColumnInReminder', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803125631_CreatingReminderAlertTemplateTable')
BEGIN
    CREATE TABLE [tblTcReminderAlertTemplates] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertTemplateId] bigint NOT NULL,
        [AlertReminderId] bigint NOT NULL,
        [IsEnable] bit NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcReminderAlertTemplates] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcReminderAlertTemplates_tblTcAlertReminders_AlertReminderId] FOREIGN KEY ([AlertReminderId]) REFERENCES [tblTcAlertReminders] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcReminderAlertTemplates_tblTcAlertTemplates_AlertTemplateId] FOREIGN KEY ([AlertTemplateId]) REFERENCES [tblTcAlertTemplates] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803125631_CreatingReminderAlertTemplateTable')
BEGIN
    CREATE INDEX [IX_tblTcReminderAlertTemplates_AlertReminderId] ON [tblTcReminderAlertTemplates] ([AlertReminderId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803125631_CreatingReminderAlertTemplateTable')
BEGIN
    CREATE INDEX [IX_tblTcReminderAlertTemplates_AlertTemplateId] ON [tblTcReminderAlertTemplates] ([AlertTemplateId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803125631_CreatingReminderAlertTemplateTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803125631_CreatingReminderAlertTemplateTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803131938_CreatingAlertHistoryTable')
BEGIN
    CREATE TABLE [tblTcAlertHistories] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertWasSent] datetime2 NOT NULL,
        [AlertId] bigint NOT NULL,
        [GlobalMessageId] bigint NOT NULL,
        [CommunicationChannelId] bigint NOT NULL,
        [AlertType] smallint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertHistories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcAlertHistories_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcAlertHistories_tblTcCommunicationChannels_CommunicationChannelId] FOREIGN KEY ([CommunicationChannelId]) REFERENCES [tblTcCommunicationChannels] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcAlertHistories_tblTCGlobalMessages_GlobalMessageId] FOREIGN KEY ([GlobalMessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803131938_CreatingAlertHistoryTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertHistories_AlertId] ON [tblTcAlertHistories] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803131938_CreatingAlertHistoryTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertHistories_CommunicationChannelId] ON [tblTcAlertHistories] ([CommunicationChannelId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803131938_CreatingAlertHistoryTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertHistories_GlobalMessageId] ON [tblTcAlertHistories] ([GlobalMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803131938_CreatingAlertHistoryTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803131938_CreatingAlertHistoryTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804061512_RemoveReminderFKfromAlert')
BEGIN
    ALTER TABLE [tblTcAlerts] DROP CONSTRAINT [FK_tblTcAlerts_tblTcAlertReminders_AlertReminderId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804061512_RemoveReminderFKfromAlert')
BEGIN
    DROP INDEX [IX_tblTcAlerts_AlertReminderId] ON [tblTcAlerts];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804061512_RemoveReminderFKfromAlert')
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcAlerts]') AND [c].[name] = N'AlertReminderId');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [tblTcAlerts] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [tblTcAlerts] DROP COLUMN [AlertReminderId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804061512_RemoveReminderFKfromAlert')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220804061512_RemoveReminderFKfromAlert', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804062229_CreatingRemiderAlertTable')
BEGIN
    CREATE TABLE [tblTcReminderAlerts] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertId] bigint NOT NULL,
        [AlertReminderId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcReminderAlerts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcReminderAlerts_tblTcAlertReminders_AlertReminderId] FOREIGN KEY ([AlertReminderId]) REFERENCES [tblTcAlertReminders] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcReminderAlerts_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804062229_CreatingRemiderAlertTable')
BEGIN
    CREATE INDEX [IX_tblTcReminderAlerts_AlertId] ON [tblTcReminderAlerts] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804062229_CreatingRemiderAlertTable')
BEGIN
    CREATE INDEX [IX_tblTcReminderAlerts_AlertReminderId] ON [tblTcReminderAlerts] ([AlertReminderId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804062229_CreatingRemiderAlertTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220804062229_CreatingRemiderAlertTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804080747_RemoveErrorAndWariningFromNotification')
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcAlertNotifications]') AND [c].[name] = N'Error');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [tblTcAlertNotifications] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [tblTcAlertNotifications] DROP COLUMN [Error];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804080747_RemoveErrorAndWariningFromNotification')
BEGIN
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcAlertNotifications]') AND [c].[name] = N'Warning');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [tblTcAlertNotifications] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [tblTcAlertNotifications] DROP COLUMN [Warning];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804080747_RemoveErrorAndWariningFromNotification')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220804080747_RemoveErrorAndWariningFromNotification', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804092454_CreatingAlertMessageSeverityTable')
BEGIN
    CREATE TABLE [tblTcAlertMessageSeverities] (
        [Id] bigint NOT NULL IDENTITY,
        [SeverityId] bigint NOT NULL,
        [AlertId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertMessageSeverities] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcAlertMessageSeverities_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcAlertMessageSeverities_tblTcmessageSeverity_SeverityId] FOREIGN KEY ([SeverityId]) REFERENCES [tblTcmessageSeverity] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804092454_CreatingAlertMessageSeverityTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertMessageSeverities_AlertId] ON [tblTcAlertMessageSeverities] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804092454_CreatingAlertMessageSeverityTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertMessageSeverities_SeverityId] ON [tblTcAlertMessageSeverities] ([SeverityId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804092454_CreatingAlertMessageSeverityTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220804092454_CreatingAlertMessageSeverityTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804120705_ChangeTimeSpanToStringInNotificationAndReminder')
BEGIN
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcAlertReminders]') AND [c].[name] = N'RemiderAfterTrigger');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [tblTcAlertReminders] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [tblTcAlertReminders] ALTER COLUMN [RemiderAfterTrigger] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804120705_ChangeTimeSpanToStringInNotificationAndReminder')
BEGIN
    DECLARE @var7 sysname;
    SELECT @var7 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcAlertReminders]') AND [c].[name] = N'RecurrentTime');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [tblTcAlertReminders] DROP CONSTRAINT [' + @var7 + '];');
    ALTER TABLE [tblTcAlertReminders] ALTER COLUMN [RecurrentTime] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804120705_ChangeTimeSpanToStringInNotificationAndReminder')
BEGIN
    DECLARE @var8 sysname;
    SELECT @var8 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcAlertNotifications]') AND [c].[name] = N'TriggerAfter');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [tblTcAlertNotifications] DROP CONSTRAINT [' + @var8 + '];');
    ALTER TABLE [tblTcAlertNotifications] ALTER COLUMN [TriggerAfter] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804120705_ChangeTimeSpanToStringInNotificationAndReminder')
BEGIN
    DECLARE @var9 sysname;
    SELECT @var9 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcAlertNotifications]') AND [c].[name] = N'IgnoreAlertTime');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [tblTcAlertNotifications] DROP CONSTRAINT [' + @var9 + '];');
    ALTER TABLE [tblTcAlertNotifications] ALTER COLUMN [IgnoreAlertTime] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220804120705_ChangeTimeSpanToStringInNotificationAndReminder')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220804120705_ChangeTimeSpanToStringInNotificationAndReminder', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805055450_ChangeUserTypesToContactTypes')
BEGIN
    DROP TABLE [tblTcAlertUserTypes];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805055450_ChangeUserTypesToContactTypes')
BEGIN
    CREATE TABLE [tblTcAlertContactTypes] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertId] bigint NOT NULL,
        [ContactTypesId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertContactTypes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcAlertContactTypes_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805055450_ChangeUserTypesToContactTypes')
BEGIN
    CREATE INDEX [IX_tblTcAlertContactTypes_AlertId] ON [tblTcAlertContactTypes] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805055450_ChangeUserTypesToContactTypes')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220805055450_ChangeUserTypesToContactTypes', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805060126_ChangeUserTypesToContactTypesInReminder')
BEGIN
    DROP TABLE [tblTcReminderUserTypes];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805060126_ChangeUserTypesToContactTypesInReminder')
BEGIN
    CREATE TABLE [tblTcReminderContactTypes] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertReminderId] bigint NOT NULL,
        [ContactTypesId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcReminderContactTypes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcReminderContactTypes_tblTcAlertReminders_AlertReminderId] FOREIGN KEY ([AlertReminderId]) REFERENCES [tblTcAlertReminders] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805060126_ChangeUserTypesToContactTypesInReminder')
BEGIN
    CREATE INDEX [IX_tblTcReminderContactTypes_AlertReminderId] ON [tblTcReminderContactTypes] ([AlertReminderId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805060126_ChangeUserTypesToContactTypesInReminder')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220805060126_ChangeUserTypesToContactTypesInReminder', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805060818_CreatingAlertUserRoleTable')
BEGIN
    CREATE TABLE [tblTcAlertUserRoles] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertId] bigint NOT NULL,
        [UserRoleId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertUserRoles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcAlertUserRoles_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805060818_CreatingAlertUserRoleTable')
BEGIN
    CREATE INDEX [IX_tblTcAlertUserRoles_AlertId] ON [tblTcAlertUserRoles] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805060818_CreatingAlertUserRoleTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220805060818_CreatingAlertUserRoleTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805062025_CreatingReminderUserRoleTable')
BEGIN
    CREATE TABLE [tblTcReminderUserRoles] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertReminderId] bigint NOT NULL,
        [UserRoleId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcReminderUserRoles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcReminderUserRoles_tblTcAlertReminders_AlertReminderId] FOREIGN KEY ([AlertReminderId]) REFERENCES [tblTcAlertReminders] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805062025_CreatingReminderUserRoleTable')
BEGIN
    CREATE INDEX [IX_tblTcReminderUserRoles_AlertReminderId] ON [tblTcReminderUserRoles] ([AlertReminderId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220805062025_CreatingReminderUserRoleTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220805062025_CreatingReminderUserRoleTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811075435_CreateAlertWorkingScheduleTable')
BEGIN
    CREATE TABLE [tblTcAlertWorkingSchedules] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        CONSTRAINT [PK_tblTcAlertWorkingSchedules] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811075435_CreateAlertWorkingScheduleTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220811075435_CreateAlertWorkingScheduleTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811075847_SeedingDataeAlertWorkingScheduleTable')
BEGIN

                            SET IDENTITY_INSERT [dbo].[tblTcAlertWorkingSchedules] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811075847_SeedingDataeAlertWorkingScheduleTable')
BEGIN
    INSERT [dbo].[tblTcAlertWorkingSchedules]([Id], [Name]) VALUES 
                            (1,N'Location Working Schedule'),
                            (2,N'SP Working Schedule'),
                            (3,N'24/7')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811075847_SeedingDataeAlertWorkingScheduleTable')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblTcAlertWorkingSchedules] OFF
                            
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811075847_SeedingDataeAlertWorkingScheduleTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220811075847_SeedingDataeAlertWorkingScheduleTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811080324_AlertWorkingScheduleRelationWithNotification')
BEGIN
    DECLARE @var10 sysname;
    SELECT @var10 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcAlertNotifications]') AND [c].[name] = N'WorkingSchedule');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [tblTcAlertNotifications] DROP CONSTRAINT [' + @var10 + '];');
    ALTER TABLE [tblTcAlertNotifications] DROP COLUMN [WorkingSchedule];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811080324_AlertWorkingScheduleRelationWithNotification')
BEGIN
    ALTER TABLE [tblTcAlertNotifications] ADD [AlertWorkingScheduleId] bigint NOT NULL DEFAULT CAST(3 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811080324_AlertWorkingScheduleRelationWithNotification')
BEGIN
    CREATE INDEX [IX_tblTcAlertNotifications_AlertWorkingScheduleId] ON [tblTcAlertNotifications] ([AlertWorkingScheduleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811080324_AlertWorkingScheduleRelationWithNotification')
BEGIN
    ALTER TABLE [tblTcAlertNotifications] ADD CONSTRAINT [FK_tblTcAlertNotifications_tblTcAlertWorkingSchedules_AlertWorkingScheduleId] FOREIGN KEY ([AlertWorkingScheduleId]) REFERENCES [tblTcAlertWorkingSchedules] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811080324_AlertWorkingScheduleRelationWithNotification')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220811080324_AlertWorkingScheduleRelationWithNotification', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811080655_AlertWorkingScheduleRelationWithReminder')
BEGIN
    DECLARE @var11 sysname;
    SELECT @var11 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcAlertReminders]') AND [c].[name] = N'WorkingSchedule');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [tblTcAlertReminders] DROP CONSTRAINT [' + @var11 + '];');
    ALTER TABLE [tblTcAlertReminders] DROP COLUMN [WorkingSchedule];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811080655_AlertWorkingScheduleRelationWithReminder')
BEGIN
    ALTER TABLE [tblTcAlertReminders] ADD [AlertWorkingScheduleId] bigint NOT NULL DEFAULT CAST(3 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811080655_AlertWorkingScheduleRelationWithReminder')
BEGIN
    CREATE INDEX [IX_tblTcAlertReminders_AlertWorkingScheduleId] ON [tblTcAlertReminders] ([AlertWorkingScheduleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811080655_AlertWorkingScheduleRelationWithReminder')
BEGIN
    ALTER TABLE [tblTcAlertReminders] ADD CONSTRAINT [FK_tblTcAlertReminders_tblTcAlertWorkingSchedules_AlertWorkingScheduleId] FOREIGN KEY ([AlertWorkingScheduleId]) REFERENCES [tblTcAlertWorkingSchedules] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811080655_AlertWorkingScheduleRelationWithReminder')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220811080655_AlertWorkingScheduleRelationWithReminder', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811081257_AlertNotificationtriggerDatatypeChange')
BEGIN
    DECLARE @var12 sysname;
    SELECT @var12 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcAlertNotifications]') AND [c].[name] = N'UponTriggered');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [tblTcAlertNotifications] DROP CONSTRAINT [' + @var12 + '];');
    ALTER TABLE [tblTcAlertNotifications] ALTER COLUMN [UponTriggered] smallint NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811081257_AlertNotificationtriggerDatatypeChange')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220811081257_AlertNotificationtriggerDatatypeChange', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815081019_CreatingAlertsView')
BEGIN

    IF NOT EXISTS(SELECT 1 FROM sys.sysobjects WHERE id = OBJECT_ID(N'dbo.AlertsView')) 
    BEGIN
    EXEC sp_executesql N'CREATE View [dbo].[AlertsView] As
                                    SELECT a.[Id]
    									  ,a.[Code]
    									  ,a.[Description]
    									  ,a.[IsActive]
    									  ,
    									  case when 1 in (select aR.EnableReminder from [TotalCare].[dbo].[tblTcAlertReminders] aR where ar.Id in (select rA.AlertReminderId from [TotalCare].[dbo].[tblTcReminderAlerts] rA
    											where a.Id = rA.AlertId))
    											then
    											CAST(1 AS BIT)
    											ELse CAST(0 AS BIT)
    									  END [EnableReminder]
    									  ,isNull((
                                    select top 1 aN.SendNotification from [TotalCare].[dbo].[tblTcAlertNotifications] aN
                                    where a.AlertNotificationId = aN.Id
                                    ),0) [SendNotification]
                                    FROM [TotalCare].[dbo].[tblTcAlerts] a'
    END
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815081019_CreatingAlertsView')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220815081019_CreatingAlertsView', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815111641_DroppingAlertsView')
BEGIN
    DROP VIEW [dbo].[AlertsView];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815111641_DroppingAlertsView')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220815111641_DroppingAlertsView', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815111951_CreatingAlertsViewWithIsAlertActive')
BEGIN

    IF NOT EXISTS(SELECT 1 FROM sys.sysobjects WHERE id = OBJECT_ID(N'dbo.AlertsView')) 
    BEGIN
    EXEC sp_executesql N'CREATE View [dbo].[AlertsView] As
                                    SELECT a.[Id]
    									  ,a.[Code]
    									  ,a.[Description]
    									  ,a.[IsActive]
                                          ,a.[IsAlertActive]
    									  ,
    									  case when 1 in (select aR.EnableReminder from [TotalCare].[dbo].[tblTcAlertReminders] aR where ar.Id in (select rA.AlertReminderId from [TotalCare].[dbo].[tblTcReminderAlerts] rA
    											where a.Id = rA.AlertId))
    											then
    											CAST(1 AS BIT)
    											ELse CAST(0 AS BIT)
    									  END [EnableReminder]
    									  ,isNull((
                                    select top 1 aN.SendNotification from [TotalCare].[dbo].[tblTcAlertNotifications] aN
                                    where a.AlertNotificationId = aN.Id
                                    ),0) [SendNotification]
                                    FROM [TotalCare].[dbo].[tblTcAlerts] a'
    END
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815111951_CreatingAlertsViewWithIsAlertActive')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220815111951_CreatingAlertsViewWithIsAlertActive', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815113058_ReminderSpellingCorrection')
BEGIN
    EXEC sp_rename N'[tblTcAlertReminders].[RemiderAfterTrigger]', N'ReminderAfterTrigger', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815113058_ReminderSpellingCorrection')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220815113058_ReminderSpellingCorrection', N'5.0.1');
END;
GO

COMMIT;
GO

