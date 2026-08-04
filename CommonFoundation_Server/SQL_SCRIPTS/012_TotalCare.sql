
USE [TotalCare]
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220818122012_CreatingNotificationQueueTable')
BEGIN
    CREATE TABLE [tblTcNotificationQueue] (
        [Id] bigint NOT NULL IDENTITY,
        [ServicePointId] bigint NOT NULL,
        [AlertId] bigint NOT NULL,
        [FirstAlertTrigger] datetime2 NOT NULL,
        [LastAlertTrigger] datetime2 NOT NULL,
        [SendNotificationTime] datetime2 NULL,
        [MessageBody] nvarchar(max) NULL,
        [IsEmail] bit NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcNotificationQueue] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcNotificationQueue_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220818122012_CreatingNotificationQueueTable')
BEGIN
    CREATE INDEX [IX_tblTcNotificationQueue_AlertId] ON [tblTcNotificationQueue] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220818122012_CreatingNotificationQueueTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220818122012_CreatingNotificationQueueTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819064820_AddingGlobalMessageColumnInNotificationQueueTable')
BEGIN
    ALTER TABLE [tblTcNotificationQueue] ADD [GlobalMessageId] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819064820_AddingGlobalMessageColumnInNotificationQueueTable')
BEGIN
    CREATE INDEX [IX_tblTcNotificationQueue_GlobalMessageId] ON [tblTcNotificationQueue] ([GlobalMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819064820_AddingGlobalMessageColumnInNotificationQueueTable')
BEGIN
    ALTER TABLE [tblTcNotificationQueue] ADD CONSTRAINT [FK_tblTcNotificationQueue_tblTCGlobalMessages_GlobalMessageId] FOREIGN KEY ([GlobalMessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819064820_AddingGlobalMessageColumnInNotificationQueueTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220819064820_AddingGlobalMessageColumnInNotificationQueueTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819101136_CreatingAlertMessagesTable')
BEGIN
    CREATE TABLE [tblTcAlertMessages] (
        [Id] bigint NOT NULL IDENTITY,
        [MessageBody] nvarchar(max) NULL,
        [IsEmail] bit NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcAlertMessages] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819101136_CreatingAlertMessagesTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220819101136_CreatingAlertMessagesTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819102544_CreatingNotificationMessagesTable')
BEGIN
    CREATE TABLE [tblTcNotificationMessages] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertMessagesId] bigint NOT NULL,
        [NotificationQueueId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcNotificationMessages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcNotificationMessages_tblTcAlertMessages_AlertMessagesId] FOREIGN KEY ([AlertMessagesId]) REFERENCES [tblTcAlertMessages] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcNotificationMessages_tblTcNotificationQueue_NotificationQueueId] FOREIGN KEY ([NotificationQueueId]) REFERENCES [tblTcNotificationQueue] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819102544_CreatingNotificationMessagesTable')
BEGIN
    CREATE INDEX [IX_tblTcNotificationMessages_AlertMessagesId] ON [tblTcNotificationMessages] ([AlertMessagesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819102544_CreatingNotificationMessagesTable')
BEGIN
    CREATE INDEX [IX_tblTcNotificationMessages_NotificationQueueId] ON [tblTcNotificationMessages] ([NotificationQueueId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819102544_CreatingNotificationMessagesTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220819102544_CreatingNotificationMessagesTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819103236_RemovingFieldsFromNotificationQueueTable')
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcNotificationQueue]') AND [c].[name] = N'IsEmail');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [tblTcNotificationQueue] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [tblTcNotificationQueue] DROP COLUMN [IsEmail];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819103236_RemovingFieldsFromNotificationQueueTable')
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcNotificationQueue]') AND [c].[name] = N'MessageBody');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [tblTcNotificationQueue] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [tblTcNotificationQueue] DROP COLUMN [MessageBody];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819103236_RemovingFieldsFromNotificationQueueTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220819103236_RemovingFieldsFromNotificationQueueTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819141714_AddEmailAndNumberColumnInNotificationTable')
BEGIN
    ALTER TABLE [tblTcNotificationQueue] ADD [Emails] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819141714_AddEmailAndNumberColumnInNotificationTable')
BEGIN
    ALTER TABLE [tblTcNotificationQueue] ADD [Numbers] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220819141714_AddEmailAndNumberColumnInNotificationTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220819141714_AddEmailAndNumberColumnInNotificationTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220822074506_CreatingReminderQueueTable')
BEGIN
    CREATE TABLE [tblTcReminderQueue] (
        [Id] bigint NOT NULL IDENTITY,
        [ServicePointId] bigint NOT NULL,
        [AlertId] bigint NOT NULL,
        [GlobalMessageId] bigint NOT NULL,
        [SendNotificationTime] datetime2 NULL,
        [RecurrentTime] nvarchar(50) NULL,
        [Emails] nvarchar(max) NULL,
        [Numbers] nvarchar(max) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcReminderQueue] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcReminderQueue_tblTcAlerts_AlertId] FOREIGN KEY ([AlertId]) REFERENCES [tblTcAlerts] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcReminderQueue_tblTCGlobalMessages_GlobalMessageId] FOREIGN KEY ([GlobalMessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220822074506_CreatingReminderQueueTable')
BEGIN
    CREATE INDEX [IX_tblTcReminderQueue_AlertId] ON [tblTcReminderQueue] ([AlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220822074506_CreatingReminderQueueTable')
BEGIN
    CREATE INDEX [IX_tblTcReminderQueue_GlobalMessageId] ON [tblTcReminderQueue] ([GlobalMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220822074506_CreatingReminderQueueTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220822074506_CreatingReminderQueueTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220822075138_CreatingReminderMessagesTable')
BEGIN
    CREATE TABLE [tblTcReminderMessages] (
        [Id] bigint NOT NULL IDENTITY,
        [AlertMessagesId] bigint NOT NULL,
        [ReminderQueueId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTcReminderMessages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTcReminderMessages_tblTcAlertMessages_AlertMessagesId] FOREIGN KEY ([AlertMessagesId]) REFERENCES [tblTcAlertMessages] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTcReminderMessages_tblTcReminderQueue_ReminderQueueId] FOREIGN KEY ([ReminderQueueId]) REFERENCES [tblTcReminderQueue] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220822075138_CreatingReminderMessagesTable')
BEGIN
    CREATE INDEX [IX_tblTcReminderMessages_AlertMessagesId] ON [tblTcReminderMessages] ([AlertMessagesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220822075138_CreatingReminderMessagesTable')
BEGIN
    CREATE INDEX [IX_tblTcReminderMessages_ReminderQueueId] ON [tblTcReminderMessages] ([ReminderQueueId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220822075138_CreatingReminderMessagesTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220822075138_CreatingReminderMessagesTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220823115020_AddingSMSandViberFlag')
BEGIN
    ALTER TABLE [tblTcAlertMessages] ADD [IsSMS] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220823115020_AddingSMSandViberFlag')
BEGIN
    ALTER TABLE [tblTcAlertMessages] ADD [IsViber] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220823115020_AddingSMSandViberFlag')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220823115020_AddingSMSandViberFlag', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825054705_addGMobjectInRecievingANewMessage')
BEGIN
    CREATE INDEX [IX_tblTCIncommingMessages_GlobalMessageId] ON [tblTCIncommingMessages] ([GlobalMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825054705_addGMobjectInRecievingANewMessage')
BEGIN
    ALTER TABLE [tblTCIncommingMessages] ADD CONSTRAINT [FK_tblTCIncommingMessages_tblTCGlobalMessages_GlobalMessageId] FOREIGN KEY ([GlobalMessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825054705_addGMobjectInRecievingANewMessage')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220825054705_addGMobjectInRecievingANewMessage', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825122948_CreatingAlertTypeTable')
BEGIN
    CREATE TABLE [tblTcAlertTypes] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        CONSTRAINT [PK_tblTcAlertTypes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825122948_CreatingAlertTypeTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220825122948_CreatingAlertTypeTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825123200_SeedAlertTypes')
BEGIN

                            SET IDENTITY_INSERT [dbo].[tblTcAlertTypes] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825123200_SeedAlertTypes')
BEGIN
    INSERT [dbo].[tblTcAlertTypes]([Id], [Name]) VALUES 
                            (1,N'Notification'),
                            (2,N'Reminder')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825123200_SeedAlertTypes')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblTcAlertTypes] OFF
                            
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825123200_SeedAlertTypes')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220825123200_SeedAlertTypes', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825123659_AlertHistoryrelatedAlertTypes')
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTcAlertHistories]') AND [c].[name] = N'AlertType');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [tblTcAlertHistories] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [tblTcAlertHistories] DROP COLUMN [AlertType];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825123659_AlertHistoryrelatedAlertTypes')
BEGIN
    ALTER TABLE [tblTcAlertHistories] ADD [AlertTypeId] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825123659_AlertHistoryrelatedAlertTypes')
BEGIN
    CREATE INDEX [IX_tblTcAlertHistories_AlertTypeId] ON [tblTcAlertHistories] ([AlertTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825123659_AlertHistoryrelatedAlertTypes')
BEGIN
    ALTER TABLE [tblTcAlertHistories] ADD CONSTRAINT [FK_tblTcAlertHistories_tblTcAlertTypes_AlertTypeId] FOREIGN KEY ([AlertTypeId]) REFERENCES [tblTcAlertTypes] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825123659_AlertHistoryrelatedAlertTypes')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220825123659_AlertHistoryrelatedAlertTypes', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220829124644_AddingHtmlBodyColumn')
BEGIN
    ALTER TABLE [tblTcCommunicationChannelVIBERs] ADD [HtmlBody] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220829124644_AddingHtmlBodyColumn')
BEGIN
    ALTER TABLE [tblTcCommunicationChannelSMSs] ADD [HtmlBody] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220829124644_AddingHtmlBodyColumn')
BEGIN
    ALTER TABLE [tblTcCommunicationChannelEmails] ADD [HtmlBody] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220829124644_AddingHtmlBodyColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220829124644_AddingHtmlBodyColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220830103012_IsResolutionColumnAddedInAlertMessages')
BEGIN
    ALTER TABLE [tblTcAlertMessages] ADD [IsResolution] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220830103012_IsResolutionColumnAddedInAlertMessages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220830103012_IsResolutionColumnAddedInAlertMessages', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220831103947_AlertHistoryTimeConvertToEpoch')
BEGIN
    ALTER TABLE [tblTcAlertHistories] ADD [AlertWasSentUtc] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220831103947_AlertHistoryTimeConvertToEpoch')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220831103947_AlertHistoryTimeConvertToEpoch', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220904070639_AddingReminderInPreReminderQueue')
BEGIN
    ALTER TABLE [tblTcReminderQueue] ADD [AlertReminderId] bigint NOT NULL DEFAULT CAST(1 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220904070639_AddingReminderInPreReminderQueue')
BEGIN
    CREATE INDEX [IX_tblTcReminderQueue_AlertReminderId] ON [tblTcReminderQueue] ([AlertReminderId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220904070639_AddingReminderInPreReminderQueue')
BEGIN
    ALTER TABLE [tblTcReminderQueue] ADD CONSTRAINT [FK_tblTcReminderQueue_tblTcAlertReminders_AlertReminderId] FOREIGN KEY ([AlertReminderId]) REFERENCES [tblTcAlertReminders] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220904070639_AddingReminderInPreReminderQueue')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220904070639_AddingReminderInPreReminderQueue', N'5.0.1');
END;
GO

COMMIT;
GO

