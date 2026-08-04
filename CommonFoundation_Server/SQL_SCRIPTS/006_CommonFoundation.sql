
USE [CommonFoundation]
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220607115859_SeedLocalizationStaticKeys3')
BEGIN

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_card_network','Network','','',1,0,0,0,35)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_card_delivered_transactions','Delivered Transactions','','',1,0,0,0,35)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_card_collected_by_card_in_total','Collected By Card In Total','','',1,0,0,0,35)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_transactions','Daily Requested Transactions','','',1,0,0,0,36)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_network','Network','','',1,0,0,0,36)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_not_processed','Not Processed','','',1,0,0,0,36)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_in_process','In Process','','',1,0,0,0,36)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_canceled_by_user','Canceled By User','','',1,0,0,0,36)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_canceled_by_timeout','Canceled By Timeout','','',1,0,0,0,36)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_wait_for_delivery','Wait For Delivery','','',1,0,0,0,36)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_completed','Completed','','',1,0,0,0,36)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_refused','Refused','','',1,0,0,0,36)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_requested_unknown','Unknown','','',1,0,0,0,36)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('order_status','Order Status','','',1,0,0,0,null)


                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220607115859_SeedLocalizationStaticKeys3')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220607115859_SeedLocalizationStaticKeys3', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220609060743_AddReportManegerAppIfNotExist')
BEGIN

                    if not exists (select * from applications where id = 4)
                    begin
                        insert into applications values ('reports_manager', 1, 0, 0)
                    end

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220609060743_AddReportManegerAppIfNotExist')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220609060743_AddReportManegerAppIfNotExist', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220609061138_ChangeAdminReportsScreenApplicationToReportsManager')
BEGIN

                        update [Screens] set [ApplicationId] = 4 where [ScreenName] = 'adminReports'

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220609061138_ChangeAdminReportsScreenApplicationToReportsManager')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220609061138_ChangeAdminReportsScreenApplicationToReportsManager', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220610052953_SeedingDailyDispensedReportScreenColumn')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220610052953_SeedingDailyDispensedReportScreenColumn')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (177, 37, N'network', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220610052953_SeedingDailyDispensedReportScreenColumn')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220610052953_SeedingDailyDispensedReportScreenColumn')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220610052953_SeedingDailyDispensedReportScreenColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220610052953_SeedingDailyDispensedReportScreenColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220610123058_SeedCashoutTranslation')
BEGIN

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('cashout_type','Cashout Type','','',1,0,0,0,37)

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220610123058_SeedCashoutTranslation')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220610123058_SeedCashoutTranslation', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613055835_SeedingUptimeScreens')
BEGIN

                    SET IDENTITY_INSERT [dbo].[Screens] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613055835_SeedingUptimeScreens')
BEGIN
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ApplicationId]) 
                    VALUES 
                    (38, N'downtime_messages_lists', 1, 0, 0, 3),
                    (39, N'sp_uptime_basic', 1, 0, 0, 3),
                    (40, N'service_availability', 1, 0, 0, 3),
                    (41, N'sp_availability', 1, 0, 0, 3)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613055835_SeedingUptimeScreens')
BEGIN
    SET IDENTITY_INSERT [dbo].[Screens] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613055835_SeedingUptimeScreens')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220613055835_SeedingUptimeScreens', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613060658_SeedingDowntimeMessagesListsScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613060658_SeedingDowntimeMessagesListsScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (178, 38, N'shortDescription', 1, 0, 0, 0, 1),
    (179, 38, N'longDescription', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613060658_SeedingDowntimeMessagesListsScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613060658_SeedingDowntimeMessagesListsScreenColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613060658_SeedingDowntimeMessagesListsScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220613060658_SeedingDowntimeMessagesListsScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613130254_SeedLocalizationStaticKeys4')
BEGIN

    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists', 'Downtime Messages Lists', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_message_lists', 'Downtime Message Lists', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_short_description', 'Short Description', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_long_description', 'Long Description', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_list_details', 'List Details', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_list_setup', 'List Setup', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_categories_setup', 'Categories Setup', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_messages_setup', 'Messages Setup', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_messages_lists_organizations', 'Organizations', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_message_lists_add_message', 'Add Messages', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_message_lists_change_category', 'Change Category', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_message_lists_category', 'Category', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_message_lists_message_code', 'Message Code', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('downtime_message_lists_message', 'Message', '', '',1,0,0,0,38)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('select_global_message', 'Select Global Message', '', '',1,0,0,0,38)

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613130254_SeedLocalizationStaticKeys4')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220613130254_SeedLocalizationStaticKeys4', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613133720_SeedLocalizationStaticKeys5')
BEGIN

    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('uptime', 'Uptime', '', '',1,0,0,0)

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220613133720_SeedLocalizationStaticKeys5')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220613133720_SeedLocalizationStaticKeys5', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220617065818_SeedLocalizationStaticKeys6')
BEGIN

    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('downtime_categories_list', 'Downtime Categories List', '', '',1,0,0,0)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('downtime_category_list', 'Downtime Category List', '', '',1,0,0,0)
    INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
    values('downtime_category', 'Downtime Category', '', '',1,0,0,0)

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220617065818_SeedLocalizationStaticKeys6')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220617065818_SeedLocalizationStaticKeys6', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220617094719_SeedingDowntimeScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220617094719_SeedingDowntimeScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (180, 29, N'downtimeCategoryList.shortDescription', 1, 0, 0, 0, 1),
    (182, 25, N'downtimeCategoryList.shortDescription', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220617094719_SeedingDowntimeScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220617094719_SeedingDowntimeScreenColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220617094719_SeedingDowntimeScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220617094719_SeedingDowntimeScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220617150414_SeedPaymentMethodColumnsForTS')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220617150414_SeedPaymentMethodColumnsForTS')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (183, 21, N'paymentMethod', 1, 0, 0, 0, 1),
    (184, 22, N'paymentMethod', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220617150414_SeedPaymentMethodColumnsForTS')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220617150414_SeedPaymentMethodColumnsForTS')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220617150414_SeedPaymentMethodColumnsForTS')
BEGIN

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) VALUES
    ('suspect_transactions_payment_method','Payment Method','','',1,0,0,0,null)
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220617150414_SeedPaymentMethodColumnsForTS')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220617150414_SeedPaymentMethodColumnsForTS', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220620132747_UpdateDowntimeScreenColumns')
BEGIN

                        update [screenColumns] set ColumnName = 'downtimeMessageCategory.shortDescription' where ColumnName = 'downtimeCategoryList.shortDescription'
                 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220620132747_UpdateDowntimeScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220620132747_UpdateDowntimeScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220621132521_SeedLocalizationStaticKeys7')
BEGIN

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic','SP Uptime Basic','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('uptime_per_day','Uptime Per Day','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_messages','Messages','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_organization','Organization','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_sp_code','SP Code','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_sp_description','SP Description','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_location','Location','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_working_schedule','Working Schedule','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_expected_operation_time','Expected Operation Time','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_actual_operation_time','Actual Operation Time','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_uptime','Uptime','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_downtime_category','Downtime Category','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_global_message_code','GM Code','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_global_message_description','GM Description','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_time_occurred','Time Occurred','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_downtime_start','Downtime Start','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_downtime_end','Downtime End','','',1,0,0,0,39)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('sp_uptime_basic_duration','Duration','','',1,0,0,0,39)

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) values('uptime_insights','Uptime Insights','','',1,0,0,0)


END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220621132521_SeedLocalizationStaticKeys7')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220621132521_SeedLocalizationStaticKeys7', N'5.0.1');
END;
GO

COMMIT;
GO

