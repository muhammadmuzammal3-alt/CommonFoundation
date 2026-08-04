
USE [CommonFoundation]
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824061838_CreatingEmailAndSMSAlertTable')
BEGIN
    CREATE TABLE [tblCommonEmailAlerts] (
        [Id] int NOT NULL IDENTITY,
        [IsEmailAlertActive] bit NOT NULL,
        [SmtpServer] nvarchar(200) NULL,
        [Port] nvarchar(200) NULL,
        [Username] nvarchar(200) NULL,
        [Password] nvarchar(200) NULL,
        [ConnectionSecurity] int NOT NULL,
        [UserSecureAuthentication] bit NOT NULL,
        [SenderEmail] nvarchar(200) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonEmailAlerts] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824061838_CreatingEmailAndSMSAlertTable')
BEGIN
    CREATE TABLE [tblCommonSMSAlerts] (
        [Id] int NOT NULL IDENTITY,
        [IsSmsAlertActive] bit NOT NULL,
        [Encoding] int NOT NULL,
        [ApiKey] nvarchar(max) NULL,
        [Url] nvarchar(200) NULL,
        [JsonTemplate] nvarchar(max) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonSMSAlerts] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824061838_CreatingEmailAndSMSAlertTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220824061838_CreatingEmailAndSMSAlertTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824062504_CreatingViberAlertTable')
BEGIN
    CREATE TABLE [tblCommonViberAlerts] (
        [Id] int NOT NULL IDENTITY,
        [IsViberAlertActive] bit NOT NULL,
        [ProviderName] nvarchar(max) NULL,
        [ApiKey] nvarchar(max) NULL,
        [Url] nvarchar(200) NULL,
        [JsonTemplate] nvarchar(max) NULL,
        [FallBackToSms] bit NOT NULL,
        [SmsUrl] nvarchar(200) NULL,
        [SmsJsonTemplate] nvarchar(max) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonViberAlerts] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824062504_CreatingViberAlertTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220824062504_CreatingViberAlertTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824063342_OrganizationOneToOneRelationWithEmailSmsViberAlerts')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD [EmailAlertId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824063342_OrganizationOneToOneRelationWithEmailSmsViberAlerts')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD [SMSAlertId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824063342_OrganizationOneToOneRelationWithEmailSmsViberAlerts')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD [ViberAlertId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824063342_OrganizationOneToOneRelationWithEmailSmsViberAlerts')
BEGIN
    CREATE INDEX [IX_tblCommonOrganizations_EmailAlertId] ON [tblCommonOrganizations] ([EmailAlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824063342_OrganizationOneToOneRelationWithEmailSmsViberAlerts')
BEGIN
    CREATE INDEX [IX_tblCommonOrganizations_SMSAlertId] ON [tblCommonOrganizations] ([SMSAlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824063342_OrganizationOneToOneRelationWithEmailSmsViberAlerts')
BEGIN
    CREATE INDEX [IX_tblCommonOrganizations_ViberAlertId] ON [tblCommonOrganizations] ([ViberAlertId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824063342_OrganizationOneToOneRelationWithEmailSmsViberAlerts')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD CONSTRAINT [FK_tblCommonOrganizations_tblCommonEmailAlerts_EmailAlertId] FOREIGN KEY ([EmailAlertId]) REFERENCES [tblCommonEmailAlerts] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824063342_OrganizationOneToOneRelationWithEmailSmsViberAlerts')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD CONSTRAINT [FK_tblCommonOrganizations_tblCommonSMSAlerts_SMSAlertId] FOREIGN KEY ([SMSAlertId]) REFERENCES [tblCommonSMSAlerts] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824063342_OrganizationOneToOneRelationWithEmailSmsViberAlerts')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD CONSTRAINT [FK_tblCommonOrganizations_tblCommonViberAlerts_ViberAlertId] FOREIGN KEY ([ViberAlertId]) REFERENCES [tblCommonViberAlerts] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824063342_OrganizationOneToOneRelationWithEmailSmsViberAlerts')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220824063342_OrganizationOneToOneRelationWithEmailSmsViberAlerts', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824101001_SeedLocalizationStaticKeys28')
BEGIN

                        
                        INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organization_channel_email','EMAIL','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organization_channel_sms','SMS','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organization_channel_viber','VIBER','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_smtp_server','SMTP Server','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_port','Port','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_username','Username','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_password','Password','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_sender_mail','Sender Mail','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_connection_security','Connection Security','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_user_secure_authentication','Secure Authentication','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_encoding','Encoding','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_sms_api_key','API Key','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_sms_url','URL','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_sms_json_template','JSON Template','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_provider_name','Provide Name','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_viber_api_key','API Key','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_viber_url','URL','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_viber_json_template','JSON Template','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_email_alert','Email Alert','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_sms_alert','SMS Alert','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_viber_alert','Viber Alert','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organization_communication_channels','Communication Channels','','',1,0,0,0,6)

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('org_communication_fallback_to_sms','Fall back to SMS','','',1,0,0,0,6)

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('sms_channel','SMS','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('email_channel','Email','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('viber_channel','Viber','','',1,0,0,0)
        
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824101001_SeedLocalizationStaticKeys28')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220824101001_SeedLocalizationStaticKeys28', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824110448_CreatingConnectionSecurityTable')
BEGIN
    CREATE TABLE [tblCommonConnectionSecurities] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        CONSTRAINT [PK_tblCommonConnectionSecurities] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824110448_CreatingConnectionSecurityTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220824110448_CreatingConnectionSecurityTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824110747_SeedConnectionSecurityTable')
BEGIN

    SET IDENTITY_INSERT [dbo].[tblCommonConnectionSecurities] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824110747_SeedConnectionSecurityTable')
BEGIN
    INSERT [dbo].[tblCommonConnectionSecurities] ([Id]
          ,[Name]) VALUES 
    (1, N'None')
    INSERT [dbo].[tblCommonConnectionSecurities] ([Id]
          ,[Name]) VALUES 
    (2, N'TLS, if available')
    INSERT [dbo].[tblCommonConnectionSecurities] ([Id]
          ,[Name]) VALUES 
    (3, N'TLS')
    INSERT [dbo].[tblCommonConnectionSecurities] ([Id]
          ,[Name]) VALUES 
    (4, N'SSL')
    SET IDENTITY_INSERT [dbo].[tblCommonConnectionSecurities] OFF 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824110747_SeedConnectionSecurityTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220824110747_SeedConnectionSecurityTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824111652_CreatingEncodingTable')
BEGIN
    CREATE TABLE [tblCommonEncodings] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        CONSTRAINT [PK_tblCommonEncodings] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824111652_CreatingEncodingTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220824111652_CreatingEncodingTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824111941_SeedEncodingTable')
BEGIN

    SET IDENTITY_INSERT [dbo].[tblCommonEncodings] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824111941_SeedEncodingTable')
BEGIN
    INSERT [dbo].[tblCommonEncodings] ([Id]
          ,[Name]) VALUES 
    (1, N'UTF-8')
    INSERT [dbo].[tblCommonEncodings] ([Id]
          ,[Name]) VALUES 
    (2, N'GSM')
    SET IDENTITY_INSERT [dbo].[tblCommonEncodings] OFF 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824111941_SeedEncodingTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220824111941_SeedEncodingTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824113022_ConnectionSecurityWithEmailRelation')
BEGIN
    EXEC sp_rename N'[tblCommonEmailAlerts].[ConnectionSecurity]', N'ConnectionSecurityId', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824113022_ConnectionSecurityWithEmailRelation')
BEGIN
    CREATE INDEX [IX_tblCommonEmailAlerts_ConnectionSecurityId] ON [tblCommonEmailAlerts] ([ConnectionSecurityId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824113022_ConnectionSecurityWithEmailRelation')
BEGIN
    ALTER TABLE [tblCommonEmailAlerts] ADD CONSTRAINT [FK_tblCommonEmailAlerts_tblCommonConnectionSecurities_ConnectionSecurityId] FOREIGN KEY ([ConnectionSecurityId]) REFERENCES [tblCommonConnectionSecurities] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824113022_ConnectionSecurityWithEmailRelation')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220824113022_ConnectionSecurityWithEmailRelation', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824113523_EncodingWithSMSRelation')
BEGIN
    EXEC sp_rename N'[tblCommonSMSAlerts].[Encoding]', N'EncodingId', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824113523_EncodingWithSMSRelation')
BEGIN
    CREATE INDEX [IX_tblCommonSMSAlerts_EncodingId] ON [tblCommonSMSAlerts] ([EncodingId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824113523_EncodingWithSMSRelation')
BEGIN
    ALTER TABLE [tblCommonSMSAlerts] ADD CONSTRAINT [FK_tblCommonSMSAlerts_tblCommonEncodings_EncodingId] FOREIGN KEY ([EncodingId]) REFERENCES [tblCommonEncodings] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220824113523_EncodingWithSMSRelation')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220824113523_EncodingWithSMSRelation', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825060139_SeedAllMessagesScreenColumn')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825060139_SeedAllMessagesScreenColumn')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (237, 24, N'globalMessage.description', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825060139_SeedAllMessagesScreenColumn')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825060139_SeedAllMessagesScreenColumn')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825060139_SeedAllMessagesScreenColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220825060139_SeedAllMessagesScreenColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825110040_EncodingAndConnectionSecurityNullable')
BEGIN
    ALTER TABLE [tblCommonEmailAlerts] DROP CONSTRAINT [FK_tblCommonEmailAlerts_tblCommonConnectionSecurities_ConnectionSecurityId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825110040_EncodingAndConnectionSecurityNullable')
BEGIN
    ALTER TABLE [tblCommonSMSAlerts] DROP CONSTRAINT [FK_tblCommonSMSAlerts_tblCommonEncodings_EncodingId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825110040_EncodingAndConnectionSecurityNullable')
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonSMSAlerts]') AND [c].[name] = N'EncodingId');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonSMSAlerts] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [tblCommonSMSAlerts] ALTER COLUMN [EncodingId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825110040_EncodingAndConnectionSecurityNullable')
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonEmailAlerts]') AND [c].[name] = N'ConnectionSecurityId');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonEmailAlerts] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [tblCommonEmailAlerts] ALTER COLUMN [ConnectionSecurityId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825110040_EncodingAndConnectionSecurityNullable')
BEGIN
    ALTER TABLE [tblCommonEmailAlerts] ADD CONSTRAINT [FK_tblCommonEmailAlerts_tblCommonConnectionSecurities_ConnectionSecurityId] FOREIGN KEY ([ConnectionSecurityId]) REFERENCES [tblCommonConnectionSecurities] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825110040_EncodingAndConnectionSecurityNullable')
BEGIN
    ALTER TABLE [tblCommonSMSAlerts] ADD CONSTRAINT [FK_tblCommonSMSAlerts_tblCommonEncodings_EncodingId] FOREIGN KEY ([EncodingId]) REFERENCES [tblCommonEncodings] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220825110040_EncodingAndConnectionSecurityNullable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220825110040_EncodingAndConnectionSecurityNullable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220826073358_PortDataTypeToInt')
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonViberAlerts]') AND [c].[name] = N'ProviderName');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonViberAlerts] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [tblCommonViberAlerts] ALTER COLUMN [ProviderName] nvarchar(200) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220826073358_PortDataTypeToInt')
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonEmailAlerts]') AND [c].[name] = N'Port');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonEmailAlerts] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [tblCommonEmailAlerts] ALTER COLUMN [Port] int NOT NULL;
    ALTER TABLE [tblCommonEmailAlerts] ADD DEFAULT 0 FOR [Port];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220826073358_PortDataTypeToInt')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220826073358_PortDataTypeToInt', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220826122822_MakingPortNullable')
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonEmailAlerts]') AND [c].[name] = N'Port');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonEmailAlerts] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [tblCommonEmailAlerts] ALTER COLUMN [Port] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220826122822_MakingPortNullable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220826122822_MakingPortNullable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220831104249_SeedAlertHistoryColumn')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220831104249_SeedAlertHistoryColumn')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (238, 45, N'alertWasSentUtc', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220831104249_SeedAlertHistoryColumn')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220831104249_SeedAlertHistoryColumn')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220831104249_SeedAlertHistoryColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220831104249_SeedAlertHistoryColumn', N'5.0.1');
END;
GO

COMMIT;
GO

