use [CommonFoundation]
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220722063316_SeedAllowedDomainsColumnInOrganization')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220722063316_SeedAllowedDomainsColumnInOrganization')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (218, 6, N'allowedDomains', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220722063316_SeedAllowedDomainsColumnInOrganization')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220722063316_SeedAllowedDomainsColumnInOrganization')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220722063316_SeedAllowedDomainsColumnInOrganization')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220722063316_SeedAllowedDomainsColumnInOrganization', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220722132912_SeedLocalizationStaticKeys17')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('only','Only','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('domains_are_allowed','domains are allowed','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('please_select_contact','Please select contact.','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('select_atleast_from_three_field','Please selected atleast one field from phone number, email and fixed line.','','',1,0,0,0)

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220722132912_SeedLocalizationStaticKeys17')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220722132912_SeedLocalizationStaticKeys17', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220725071646_UpdateServicePointStateScreenColumn')
BEGIN

                        update [screenColumns] set ColumnName = 'isActivated' where ColumnName = 'state' and [ScreenId] = 20
                 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220725071646_UpdateServicePointStateScreenColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220725071646_UpdateServicePointStateScreenColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727054241_SeedingAlertsScreens')
BEGIN

                    SET IDENTITY_INSERT [dbo].[Screens] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727054241_SeedingAlertsScreens')
BEGIN
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ApplicationId]) 
                    VALUES 
                    (43, N'alert_templates', 1, 0, 0, 3)
                    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ApplicationId]) 
                    VALUES 
                    (44, N'alerts_setup', 1, 0, 0, 3)
                    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ApplicationId]) 
                    VALUES 
                    (45, N'alerts_history', 1, 0, 0, 3)
                    SET IDENTITY_INSERT [dbo].[Screens] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727054241_SeedingAlertsScreens')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220727054241_SeedingAlertsScreens', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727055557_SeedLocalizationStaticKeys18')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates','Alert Templates','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates_code','Code','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates_name','Template Name','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates_desc','Template Description','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_templates_channel','Channel','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates_long_desc','Long Description','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates_short_desc','Short Description','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates_template_for','Template for:','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_template_details','Alert Template Details','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates_template_setup','Template Setup','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates_template_format','Template Format','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates_subject','Subject','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates_body','Body','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates_sms','SMS','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates_viber','VIBER','','',1,0,0,0,43)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_templates_email','EMAIL','','',1,0,0,0,43)


END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220727055557_SeedLocalizationStaticKeys18')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220727055557_SeedLocalizationStaticKeys18', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220728131048_SeedingAlertsTemplateScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220728131048_SeedingAlertsTemplateScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (219, 43, N'code', 1, 0, 0, 0, 1),
    (220, 43, N'shortDescription', 1, 0, 0, 0, 1),
    (221, 43, N'longDescription', 1, 0, 0, 0, 1),
    (222, 43, N'communicationChannel.name', 1, 0, 0, 0, 1),
    (223, 43, N'organization.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220728131048_SeedingAlertsTemplateScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220728131048_SeedingAlertsTemplateScreenColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220728131048_SeedingAlertsTemplateScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220728131048_SeedingAlertsTemplateScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220801124823_DeleteAndSeedNewsame_value_existTranslation')
BEGIN

    if not exists (select * from tblCommonLocalizations WHERE [Key] = 'same_value_exist')
    begin
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) 
    values('same_value_exist','Thousands and decimal separator cannot be same','','',1,0,0,0,6)
    end

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220801124823_DeleteAndSeedNewsame_value_existTranslation')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220801124823_DeleteAndSeedNewsame_value_existTranslation', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220801133910_DeleteAndSeedNewInsertTranslation')
BEGIN


    if not exists (select * from tblCommonLocalizations WHERE [Key] = 'insert')
    begin
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('insert','Insert','','',1,0,0,0)
    end

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220801133910_DeleteAndSeedNewInsertTranslation')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220801133910_DeleteAndSeedNewInsertTranslation', N'5.0.1');
END;
GO

COMMIT;
GO