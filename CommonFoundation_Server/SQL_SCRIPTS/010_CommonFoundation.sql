
USE [CommonFoundation]
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802061823_SeedLocalizationStaticKeys19')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('please_fill_required_fields','Please fill required fields.','','',1,0,0,0)


END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802061823_SeedLocalizationStaticKeys19')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220802061823_SeedLocalizationStaticKeys19', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802082053_SeedLocalizationStaticKeys20')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) 
    values('alert_templates_default_template','Default Template','','',1,0,0,0,43)

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) 
    values('screen_name','alert_templates','','',1,0,0,0,43)

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802082053_SeedLocalizationStaticKeys20')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220802082053_SeedLocalizationStaticKeys20', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802082524_SeedingAlertsTemplateScreenColumns1')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802082524_SeedingAlertsTemplateScreenColumns1')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (224, 43, N'isDefaultTemplate', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802082524_SeedingAlertsTemplateScreenColumns1')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802082524_SeedingAlertsTemplateScreenColumns1')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220802082524_SeedingAlertsTemplateScreenColumns1')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220802082524_SeedingAlertsTemplateScreenColumns1', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803055723_SeedLocalizationStaticKeys21')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('default_template_not_deleted','The item(s) cannot be deleted as it is default template','','',1,0,0,0)


END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803055723_SeedLocalizationStaticKeys21')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803055723_SeedLocalizationStaticKeys21', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803120326_SeedLocalizationStaticKeys22')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('alerts_setup','Alerts Setup','','',1,0,0,0)

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('alerts_history','Alerts History','','',1,0,0,0)

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220803120326_SeedLocalizationStaticKeys22')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220803120326_SeedLocalizationStaticKeys22', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811082434_SeedingAlertScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811082434_SeedingAlertScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (225, 44, N'isAlertActive', 1, 0, 0, 0, 1),
    (226, 44, N'code', 1, 0, 0, 0, 1),
    (227, 44, N'description', 1, 0, 0, 0, 1),
    (228, 44, N'organizations.name', 1, 0, 0, 0, 1),
    (229, 44, N'sendNotification', 1, 0, 0, 0, 1),
    (230, 44, N'enableReminder', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811082434_SeedingAlertScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811082434_SeedingAlertScreenColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220811082434_SeedingAlertScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220811082434_SeedingAlertScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220812063312_AddingTelephoneFieldInUser')
BEGIN
    ALTER TABLE [tblCommonUsers] ADD [Telephone] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220812063312_AddingTelephoneFieldInUser')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220812063312_AddingTelephoneFieldInUser', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815053819_UpdateAlertScreenColumn')
BEGIN

                        update [screenColumns] set ColumnName = 'AlertNotification.sendNotification' where ColumnName = 'sendNotification' and [ScreenId] = 44
                 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815053819_UpdateAlertScreenColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220815053819_UpdateAlertScreenColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815104843_UpdateAlertScreenColumn1')
BEGIN

                        update [screenColumns] set ColumnName = 'sendNotification' where ColumnName = 'AlertNotification.sendNotification' and [ScreenId] = 44
                 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815104843_UpdateAlertScreenColumn1')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220815104843_UpdateAlertScreenColumn1', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815135616_SeedLocalizationStaticKeys23')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_details','Alerts Setup Details','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_notification','Notification','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_reminder','Reminder','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_code','Code','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_status','Status','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_id','ID','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_description','Description','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_trigger','Trigger','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_source','Source','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_recipients','Recipients','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_when_and_what','When & What','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_resolution','Resolution','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_when_status_is_changed','When status is changed to','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_message_following_categories','By message of following Categories','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_message_categories','Message Categories','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_specific_messages','Specific Messages','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_active_alert','Active Alert','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_send_notifications','Send Notifications','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_setup_upon_triggered','Upon triggered','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_setup_still_triggered','If alert is still triggered after','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_setup_send_notification_during','Send notification during','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_setup_location_ws','Location Working Schedule','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_setup_sp_ws','SP Working Schedule','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_setup_24_7','44766','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_setup_ignore_alert','Ignore alert if the same trigger appears within','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_specific_emails','Email(s)','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_send_notification_inactive','Send notification when alert is no longer active','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_reminder_description','Description','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_reminder_time_from_event','Time from event','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_reminder_recurrence','Recurrence','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_reminder_recurrence_frequency','Recurrence Frequency','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_reminder_details','Reminder Details','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_reminder_recipients','Reminder Recipients','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_reminder_content','Reminder Content','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alert_setup_recurrent_every','Recurrent every','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('recurrent_minutes','minutes (and if still on)','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_sent_reminder','Sent reminder','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sent_reminder_minutes','minutes after message is trigger (and if still on)','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_setup_enable_reminder','Enable reminder','','',1,0,0,0,44)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('new','New','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('reminder','Reminder','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('inactive','Inactive','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('template','Template','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('errors','Errors','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('needs_attention','Needs Attention','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('select_communication_channel','Select communication channel(s) for the notification','','',1,0,0,0)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('alerts','Alerts','','',1,0,0,0)


END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220815135616_SeedLocalizationStaticKeys23')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220815135616_SeedLocalizationStaticKeys23', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220816075213_SeedLocalizationStaticKeys24')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('please_select_template','Please select template','','',1,0,0,0)

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220816075213_SeedLocalizationStaticKeys24')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220816075213_SeedLocalizationStaticKeys24', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220816092126_SeedValueInContactType')
BEGIN

    SET IDENTITY_INSERT [dbo].[tblCommonContactTypes] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220816092126_SeedValueInContactType')
BEGIN
    INSERT [dbo].[tblCommonContactTypes] ([Id]
          ,[Name]
          ,[IsActive]
          ,[CreatedAt]
          ,[UpdatedAt]) VALUES 
    (8, N'SP UNIXFOR Incident Management Platform', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220816092126_SeedValueInContactType')
BEGIN

    SET IDENTITY_INSERT [dbo].[tblCommonContactTypes] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220816092126_SeedValueInContactType')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220816092126_SeedValueInContactType', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220817105517_SeedLocalizationStaticKeys25')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('alerts_setup_reminder_status','Status','','',1,0,0,0)

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220817105517_SeedLocalizationStaticKeys25')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220817105517_SeedLocalizationStaticKeys25', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220818115342_SeedLocalizationStaticKeys26')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_history_datetime','Date and Time an alert was sent','','',1,0,0,0,45)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_history_description','Alert Description','','',1,0,0,0,45)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_history_message_trigger','Message Triggered the Alert','','',1,0,0,0,45)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_history_type','Alert Types','','',1,0,0,0,45)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('alerts_history_channel','Channel','','',1,0,0,0,45)


END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220818115342_SeedLocalizationStaticKeys26')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220818115342_SeedLocalizationStaticKeys26', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220818115538_SeedAlertHistoryScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220818115538_SeedAlertHistoryScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (231, 45, N'alertWasSent', 1, 0, 0, 0, 1),
    (232, 45, N'alert.description', 1, 0, 0, 0, 1),
    (233, 45, N'globalMessage.description', 1, 0, 0, 0, 1),
    (234, 45, N'alertType.name', 1, 0, 0, 0, 1),
    (235, 45, N'communicationChannel.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220818115538_SeedAlertHistoryScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220818115538_SeedAlertHistoryScreenColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220818115538_SeedAlertHistoryScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220818115538_SeedAlertHistoryScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220823075210_SeedingUserTelephoneScreenColumn')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220823075210_SeedingUserTelephoneScreenColumn')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (236, 2, N'telephone', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220823075210_SeedingUserTelephoneScreenColumn')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220823075210_SeedingUserTelephoneScreenColumn')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220823075210_SeedingUserTelephoneScreenColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220823075210_SeedingUserTelephoneScreenColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220823075608_SeedLocalizationStaticKeys27')
BEGIN


    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) 
    values('users_telephone','Telephone','','',1,0,0,0,2)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('alert_template_not_deleted','Default or Associated Template(s) are not deleted','','',1,0,0,0)


END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220823075608_SeedLocalizationStaticKeys27')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220823075608_SeedLocalizationStaticKeys27', N'5.0.1');
END;
GO

COMMIT;
GO


