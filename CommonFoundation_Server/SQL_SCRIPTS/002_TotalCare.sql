
USE [master]
GO

/****** Object:  Database [TotalCare]    Script Date: 6/17/2022 5:28:48 PM ******/
CREATE DATABASE [TotalCare]
GO

IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [TotalCare].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO

ALTER DATABASE [TotalCare] SET ANSI_NULL_DEFAULT OFF 
GO

ALTER DATABASE [TotalCare] SET ANSI_NULLS OFF 
GO

ALTER DATABASE [TotalCare] SET ANSI_PADDING OFF 
GO

ALTER DATABASE [TotalCare] SET ANSI_WARNINGS OFF 
GO

ALTER DATABASE [TotalCare] SET ARITHABORT OFF 
GO

ALTER DATABASE [TotalCare] SET AUTO_CLOSE ON 
GO

ALTER DATABASE [TotalCare] SET AUTO_SHRINK OFF 
GO

ALTER DATABASE [TotalCare] SET AUTO_UPDATE_STATISTICS ON 
GO

ALTER DATABASE [TotalCare] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO

ALTER DATABASE [TotalCare] SET CURSOR_DEFAULT  GLOBAL 
GO

ALTER DATABASE [TotalCare] SET CONCAT_NULL_YIELDS_NULL OFF 
GO

ALTER DATABASE [TotalCare] SET NUMERIC_ROUNDABORT OFF 
GO

ALTER DATABASE [TotalCare] SET QUOTED_IDENTIFIER OFF 
GO

ALTER DATABASE [TotalCare] SET RECURSIVE_TRIGGERS OFF 
GO

ALTER DATABASE [TotalCare] SET  DISABLE_BROKER 
GO

ALTER DATABASE [TotalCare] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO

ALTER DATABASE [TotalCare] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO

ALTER DATABASE [TotalCare] SET TRUSTWORTHY OFF 
GO

ALTER DATABASE [TotalCare] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO

ALTER DATABASE [TotalCare] SET PARAMETERIZATION SIMPLE 
GO

ALTER DATABASE [TotalCare] SET READ_COMMITTED_SNAPSHOT ON 
GO

ALTER DATABASE [TotalCare] SET HONOR_BROKER_PRIORITY OFF 
GO

ALTER DATABASE [TotalCare] SET RECOVERY SIMPLE 
GO

ALTER DATABASE [TotalCare] SET  MULTI_USER 
GO

ALTER DATABASE [TotalCare] SET PAGE_VERIFY CHECKSUM  
GO

ALTER DATABASE [TotalCare] SET DB_CHAINING OFF 
GO

ALTER DATABASE [TotalCare] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO

ALTER DATABASE [TotalCare] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO

ALTER DATABASE [TotalCare] SET DELAYED_DURABILITY = DISABLED 
GO

ALTER DATABASE [TotalCare] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO

ALTER DATABASE [TotalCare] SET QUERY_STORE = OFF
GO

ALTER DATABASE [TotalCare] SET  READ_WRITE 
GO

Use [TotalCare]
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCColours] (
        [Id] bigint NOT NULL IDENTITY,
        [ColourB] nvarchar(6) NOT NULL,
        [ColourF] nvarchar(6) NOT NULL,
        [Description] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_tblTCColours] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'backgound color (RGB)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCColours', 'COLUMN', N'ColourB';
    SET @description = N'foregound color (RGB)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCColours', 'COLUMN', N'ColourF';
    SET @description = N'description';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCColours', 'COLUMN', N'Description';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCGlobalCategories] (
        [Id] bigint NOT NULL IDENTITY,
        [Description] nvarchar(500) NOT NULL,
        [ParentId] bigint NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCGlobalCategories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonGlobalCategories_tblCommonGlobalCategories_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [tblTCGlobalCategories] ([Id]) ON DELETE NO ACTION
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'Category description';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCGlobalCategories', 'COLUMN', N'Description';
    SET @description = N'Parent Id into the tree. If ParentId is null then is a root item';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCGlobalCategories', 'COLUMN', N'ParentId';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCMessageCatalogues] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(500) NOT NULL,
        [Description] nvarchar(max) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCMessageCatalogues] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'Message Catalogue name';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageCatalogues', 'COLUMN', N'Name';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCMessagesReceived] (
        [Id] bigint NOT NULL IDENTITY,
        [MessageId] nvarchar(100) NOT NULL,
        [RequestBody] nvarchar(4000) NOT NULL,
        [IsProcessed] bit NOT NULL,
        [ErrorCode] nvarchar(20) NULL,
        [ErrorDescription] nvarchar(1000) NULL,
        [ResponseBody] nvarchar(4000) NULL,
        [TimeReceived] datetime NOT NULL,
        [CountReceived] int NOT NULL,
        CONSTRAINT [PK_tblTCMessagesReceived] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'Message unique Id created by TMA (Unique Index)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessagesReceived', 'COLUMN', N'MessageId';
    SET @description = N'The raw message (as json) from SP to TC';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessagesReceived', 'COLUMN', N'RequestBody';
    SET @description = N'true if message is matched and  is inserted into IncomingMessages';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessagesReceived', 'COLUMN', N'IsProcessed';
    SET @description = N'the error code';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessagesReceived', 'COLUMN', N'ErrorCode';
    SET @description = N'the error description if not matched or not inserted into IncomingMessages';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessagesReceived', 'COLUMN', N'ErrorDescription';
    SET @description = N'The raw message (as json) from TC to SP';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessagesReceived', 'COLUMN', N'ResponseBody';
    SET @description = N'Date and time the message received to TC (first time)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessagesReceived', 'COLUMN', N'TimeReceived';
    SET @description = N'The number of times the same message receives to TC';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessagesReceived', 'COLUMN', N'CountReceived';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCNotificationHistory] (
        [Id] bigint NOT NULL IDENTITY,
        [NotificationRuleId] bigint NOT NULL,
        [TimeStamp] datetime2 NOT NULL,
        [IncommingMessageId] bigint NOT NULL,
        [Recipients_to] nchar(500) NULL,
        [Recipients_cc] nchar(500) NULL,
        [Recipients_bcc] nchar(500) NULL,
        [NotificationTypeId] int NULL,
        CONSTRAINT [PK_tblTCNotificationHistory] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationHistory', 'COLUMN', N'Id';
    SET @description = N'The rule that was executed';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationHistory', 'COLUMN', N'NotificationRuleId';
    SET @description = N'Date and time of rule execution';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationHistory', 'COLUMN', N'TimeStamp';
    SET @description = N'Message that activated the rule';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationHistory', 'COLUMN', N'IncommingMessageId';
    SET @description = N'Recipients of notification';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationHistory', 'COLUMN', N'Recipients_to';
    SET @description = N'Notified Recipients of notification';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationHistory', 'COLUMN', N'Recipients_cc';
    SET @description = N'Hidden Notified Recipients';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationHistory', 'COLUMN', N'Recipients_bcc';
    SET @description = N'Notification or Reminder';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationHistory', 'COLUMN', N'NotificationTypeId';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCNotificationsRules] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nchar(50) NOT NULL,
        [Description] nchar(150) NULL,
        [NotificationRecipientsGroupId] bigint NULL,
        [ReminderRecipientsGroupId] bigint NULL,
        [ServicePointGroupId] bigint NULL,
        [MessageGroupId] bigint NULL,
        [NotificationTempateId] bigint NULL,
        [ReminderTempateId] bigint NULL,
        [IsRecurrent] bit NULL,
        [RecurrentHours] int NULL,
        [RecurrentMinutes] int NULL,
        [HasSilence] bit NULL,
        [SilenceHours] int NULL,
        [SilenceMinutes] int NULL,
        [InBusinessHour] bit NULL,
        [InReminderBusinessHour] bit NULL,
        [InheritRecipients] bit NULL,
        [HasNotification] bit NULL,
        [HasReminder] bit NULL,
        [ReceipentChanelTypeId] int NULL,
        CONSTRAINT [PK_tblTCNotificationsRules] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'The reminder should be executed repeatedly';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsRules', 'COLUMN', N'IsRecurrent';
    SET @description = N'Repeat hours';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsRules', 'COLUMN', N'RecurrentHours';
    SET @description = N'Repeat minutes';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsRules', 'COLUMN', N'RecurrentMinutes';
    SET @description = N'Indicates that if a message has been sent for the specific machine and a message within "SILENCE_HOURS" hours, then do not activate the rule';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsRules', 'COLUMN', N'HasSilence';
    SET @description = N'Silence rule for number of hours';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsRules', 'COLUMN', N'SilenceHours';
    SET @description = N'Silence rule for number of minutes';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsRules', 'COLUMN', N'SilenceMinutes';
    SET @description = N'Indicates that notifications should only be sent during machine working hours';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsRules', 'COLUMN', N'InBusinessHour';
    SET @description = N'Indicates that reminders should only be sent during machine hours';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsRules', 'COLUMN', N'InReminderBusinessHour';
    SET @description = N'If the rule includes notification and reminder, then the reminder to inherit the recipients of the notification';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsRules', 'COLUMN', N'InheritRecipients';
    SET @description = N'Indicates that the rule has a notification';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsRules', 'COLUMN', N'HasNotification';
    SET @description = N'Indicates that the rule has a reminder';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsRules', 'COLUMN', N'HasReminder';
    SET @description = N'Email,SMS Channel through which the notification will be sent';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsRules', 'COLUMN', N'ReceipentChanelTypeId';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCNotificationsTemplates] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nchar(50) NOT NULL,
        [Subject] nchar(250) NULL,
        [Body] ntext NULL,
        [ReceipentChanelTypeId] int NOT NULL,
        [DefaultTemplate] bit NOT NULL,
        CONSTRAINT [PK_tblTCNotificationsTemplates] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'Template name';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsTemplates', 'COLUMN', N'Name';
    SET @description = N'Subject';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsTemplates', 'COLUMN', N'Subject';
    SET @description = N'Body';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsTemplates', 'COLUMN', N'Body';
    SET @description = N'Email,SMS';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsTemplates', 'COLUMN', N'ReceipentChanelTypeId';
    SET @description = N'Indicates that it is the default template';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCNotificationsTemplates', 'COLUMN', N'DefaultTemplate';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCOutOfOrderRulesGroups] (
        [Id] bigint NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [isDefault] bit NULL,
        [ServicePointGroupId] bigint NULL,
        CONSTRAINT [PK_tblTCOutOfOrderRulesGroups] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'Description';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderRulesGroups', 'COLUMN', N'Description';
    SET @description = N'only one record may be default';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderRulesGroups', 'COLUMN', N'isDefault';
    SET @description = N'Service Point Group (0 only for the Default Group)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderRulesGroups', 'COLUMN', N'ServicePointGroupId';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCOutOfOrderSummary] (
        [Id] bigint NOT NULL IDENTITY,
        [ServicePointId] bigint NOT NULL,
        [OperationDate] datetime2 NOT NULL,
        [ExpectedOperationTime] int NULL,
        [ActualOperationTime] int NULL,
        CONSTRAINT [PK_tblTCOutOfOrderSummary] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'ServicePointId';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderSummary', 'COLUMN', N'ServicePointId';
    SET @description = N'Date';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderSummary', 'COLUMN', N'OperationDate';
    SET @description = N'Predicted operating time in seconds';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderSummary', 'COLUMN', N'ExpectedOperationTime';
    SET @description = N'Actual operating time in seconds';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderSummary', 'COLUMN', N'ActualOperationTime';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCGlobalMessages] (
        [Id] bigint NOT NULL,
        [GlobalCode] nvarchar(100) NOT NULL,
        [Description] nvarchar(1000) NOT NULL,
        [ColourId] bigint NULL,
        [SeverityId] smallint NOT NULL,
        [SourceId] bigint NOT NULL,
        [GlobalCategoryId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCGlobalMessages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonGlobalMessages_tblCommonColours] FOREIGN KEY ([ColourId]) REFERENCES [tblTCColours] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblCommonGlobalMessages_tblCommonGlobalCategories_GlobalCategoryId] FOREIGN KEY ([GlobalCategoryId]) REFERENCES [tblTCGlobalCategories] ([Id]) ON DELETE NO ACTION
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'Global Message Code. It is the code that is displayed to the user';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCGlobalMessages', 'COLUMN', N'GlobalCode';
    SET @description = N'Description';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCGlobalMessages', 'COLUMN', N'Description';
    SET @description = N'The color of the message';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCGlobalMessages', 'COLUMN', N'ColourId';
    SET @description = N'info=100 /warning=200 /error=300';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCGlobalMessages', 'COLUMN', N'SeverityId';
    SET @description = N'0=System Messages, 1=Application Messages, 2=User Messages';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCGlobalMessages', 'COLUMN', N'SourceId';
    SET @description = N'Global Category Id the global message belongs to';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCGlobalMessages', 'COLUMN', N'GlobalCategoryId';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCServicePoints] (
        [Id] bigint NOT NULL IDENTITY,
        [ServicePointId] bigint NOT NULL,
        [Code] nvarchar(100) NOT NULL,
        [Status] smallint NOT NULL,
        [MessageCatalogeId] bigint NOT NULL,
        [TimeStatusChanged] datetime NOT NULL,
        CONSTRAINT [PK_tblTCServicePoints] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTCServicePoints_tblTCMessageCatalogues] FOREIGN KEY ([MessageCatalogeId]) REFERENCES [tblTCMessageCatalogues] ([Id]) ON DELETE NO ACTION
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'tblCommonServicePoints.Id (Unique Index)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCServicePoints', 'COLUMN', N'ServicePointId';
    SET @description = N'tblCommonServicePoints.Code (Unique Index)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCServicePoints', 'COLUMN', N'Code';
    SET @description = N'All Fine=0/Out of order=1/Working with errors=2/Needs attention=3/unknown=-1';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCServicePoints', 'COLUMN', N'Status';
    SET @description = N'MessageCatalogues.Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCServicePoints', 'COLUMN', N'MessageCatalogeId';
    SET @description = N'Date and time the status has changed';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCServicePoints', 'COLUMN', N'TimeStatusChanged';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCIncommingMessages] (
        [Id] bigint NOT NULL IDENTITY,
        [ServicePointId] bigint NOT NULL,
        [MessageCatalogeMappingId] bigint NOT NULL,
        [TimeOccured] datetime NOT NULL,
        [TimeReceived] datetime NOT NULL,
        [LastReceivedUpdate] datetime NOT NULL,
        [TimeClosed] datetime NULL,
        [AdditionalData] nvarchar(2000) NOT NULL,
        [MessageStatus] bit NOT NULL,
        [SeverityId] smallint NOT NULL,
        [GlobalMessageId] bigint NOT NULL,
        [GlobalMessageCode] nvarchar(100) NOT NULL,
        [ColourId] bigint NOT NULL,
        [MessageReceivedId] bigint NOT NULL,
        [CloseByMessageId] bigint NULL,
        CONSTRAINT [PK_tblTCIncommingMessages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTCIncommingMessages_tblTCIncommingMessages1] FOREIGN KEY ([CloseByMessageId]) REFERENCES [tblTCIncommingMessages] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblTCIncommingMessages_tblTCMessagesReceived] FOREIGN KEY ([MessageReceivedId]) REFERENCES [tblTCMessagesReceived] ([Id]) ON DELETE NO ACTION
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'ServicePoint from which the message was received (tblCommonServicePoints.Id)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'ServicePointId';
    SET @description = N'The manufacturer''s message received';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'MessageCatalogeMappingId';
    SET @description = N'Date and time the message was created on the machine (json''s DateTimeOccured)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'TimeOccured';
    SET @description = N'Date and time the message received to TC';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'TimeReceived';
    SET @description = N'Date and time the last message update to TC (initially TimeReceived = LastReceivedUpdate)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'LastReceivedUpdate';
    SET @description = N'Date and time the message was closed by another message';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'TimeClosed';
    SET @description = N'Original Message''s Description from SP (json''s Description)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'AdditionalData';
    SET @description = N'Open/Close';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'MessageStatus';
    SET @description = N'info/warning/error';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'SeverityId';
    SET @description = N'GlobalMessages.Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'GlobalMessageId';
    SET @description = N'GlobalMessages.Code';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'GlobalMessageCode';
    SET @description = N'GlobalMessages.ColourId';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'ColourId';
    SET @description = N'MessagesReceived.Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'MessageReceivedId';
    SET @description = N'The message (IncommingMessages.Id) that closes the current message';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCIncommingMessages', 'COLUMN', N'CloseByMessageId';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCOutOfOrderRulesHeaders] (
        [Id] bigint NOT NULL IDENTITY,
        [RulesGroupId] bigint NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_tblTCOutOfOrderRulesHeaders] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonOutOfOrderRulesHeader_tblTCOutOfOrderRulesGroups] FOREIGN KEY ([RulesGroupId]) REFERENCES [tblTCOutOfOrderRulesGroups] ([Id]) ON DELETE NO ACTION
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'Description';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderRulesHeaders', 'COLUMN', N'Description';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCOutOfOrderDetails] (
        [Id] bigint NOT NULL IDENTITY,
        [OutOfOrderSummaryId] bigint NOT NULL,
        [IncommingMessageId] bigint NOT NULL,
        [Duration] int NOT NULL,
        [FromTime] datetime2 NOT NULL,
        [UntilTime] datetime2 NULL,
        [Initiator] bit NULL,
        CONSTRAINT [PK_tblTCOutOfOrderDetails] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonOutOfOrderDetails_tblCommonOutOfOrderSummary] FOREIGN KEY ([OutOfOrderSummaryId]) REFERENCES [tblTCOutOfOrderSummary] ([Id]) ON DELETE NO ACTION
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'The message  that caused the downtime';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderDetails', 'COLUMN', N'IncommingMessageId';
    SET @description = N'Duration of downtime due to this message in seconds';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderDetails', 'COLUMN', N'Duration';
    SET @description = N'start time for this downtime message';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderDetails', 'COLUMN', N'FromTime';
    SET @description = N'Settlement time for this message';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderDetails', 'COLUMN', N'UntilTime';
    SET @description = N'Indicates that the message is the first of a series of downtime messages that overlap in time';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderDetails', 'COLUMN', N'Initiator';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCMessageCatalogueMapping] (
        [Id] bigint NOT NULL IDENTITY,
        [OriginalCode] nvarchar(100) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [MessageCatalogueId] bigint NOT NULL,
        [GlobalMessageId] bigint NOT NULL,
        [AllowDuplicateMsg] tinyint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCMessageCatalogueMapping] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonMessageCatalogueMapping_tblCommonGlobalMessages] FOREIGN KEY ([GlobalMessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblCommonMessageCatalogueMapping_tblCommonMessageCatalogues] FOREIGN KEY ([MessageCatalogueId]) REFERENCES [tblTCMessageCatalogues] ([Id]) ON DELETE NO ACTION
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'Message code as it is sent by the machine. Must be unique per message cataloge list';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageCatalogueMapping', 'COLUMN', N'OriginalCode';
    SET @description = N'Message description';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageCatalogueMapping', 'COLUMN', N'Description';
    SET @description = N'Message Catalogue to which it belongs';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageCatalogueMapping', 'COLUMN', N'MessageCatalogueId';
    SET @description = N'The Global message that should be displayed to the user';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageCatalogueMapping', 'COLUMN', N'GlobalMessageId';
    SET @description = N'0: never, 1: only if description is deferent, 2: allways';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageCatalogueMapping', 'COLUMN', N'AllowDuplicateMsg';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCMessageComments] (
        [Id] bigint NOT NULL IDENTITY,
        [IncommingMessageId] bigint NOT NULL,
        [UserId] bigint NOT NULL,
        [TimeStamp] datetime NOT NULL,
        [Comments] ntext NULL,
        CONSTRAINT [PK_tblTCMessageComments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tlbCommonMessageComments_tblCommonInCommingMessages] FOREIGN KEY ([IncommingMessageId]) REFERENCES [tblTCIncommingMessages] ([Id]) ON DELETE NO ACTION
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'Relation to the received message';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageComments', 'COLUMN', N'IncommingMessageId';
    SET @description = N'The user who add the comments(needs the users)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageComments', 'COLUMN', N'UserId';
    SET @description = N'Date and time of insertion';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageComments', 'COLUMN', N'TimeStamp';
    SET @description = N'Comments';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageComments', 'COLUMN', N'Comments';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCMessageCustom] (
        [Id] bigint NOT NULL IDENTITY,
        [IncommingMessageId] bigint NOT NULL,
        [OpenByUserId] bigint NOT NULL,
        [TimeOccured] datetime NOT NULL,
        [TimeClosed] ntext NULL,
        [ClosedByUserId] bigint NULL,
        CONSTRAINT [PK_tblTCMessageCustom] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tlbCommonMessageCustom_tblCommonInCommingMessages] FOREIGN KEY ([IncommingMessageId]) REFERENCES [tblTCIncommingMessages] ([Id]) ON DELETE NO ACTION
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'Relation to the received message';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageCustom', 'COLUMN', N'IncommingMessageId';
    SET @description = N'User who add the message (needs the users table)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageCustom', 'COLUMN', N'OpenByUserId';
    SET @description = N'Date and time of insertion';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageCustom', 'COLUMN', N'TimeOccured';
    SET @description = N'DateTime of close';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageCustom', 'COLUMN', N'TimeClosed';
    SET @description = N'User who close the message(needs the users)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageCustom', 'COLUMN', N'ClosedByUserId';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCOutOfOrderRulesDetails] (
        [Id] bigint NOT NULL IDENTITY,
        [RulesHeaderId] bigint NOT NULL,
        [GlobalMessageId] bigint NOT NULL,
        CONSTRAINT [PK_tblTCOutOfOrderRulesDetails] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonOutOfOrderRulesDetails_tblCommonGlobalMessages] FOREIGN KEY ([GlobalMessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblCommonOutOfOrderRulesDetails_tblCommonOutOfOrderRulesHeader] FOREIGN KEY ([RulesHeaderId]) REFERENCES [tblTCOutOfOrderRulesHeaders] ([Id]) ON DELETE NO ACTION
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCOutOfOrderRulesDetails', 'COLUMN', N'GlobalMessageId';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE TABLE [tblTCMessageCloseBy] (
        [OriginalCodeId] bigint NOT NULL,
        [CloseOriginalCodeId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonMessageCloseByOriginalCodeIdCloseOriginalCodeId] PRIMARY KEY ([OriginalCodeId], [CloseOriginalCodeId]),
        CONSTRAINT [FK_tblCommonMessageCloseBy_tblCommonMessageCatalogueMapping] FOREIGN KEY ([OriginalCodeId]) REFERENCES [tblTCMessageCatalogueMapping] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblCommonMessageCloseBy_tblCommonMessageCatalogueMapping1] FOREIGN KEY ([CloseOriginalCodeId]) REFERENCES [tblTCMessageCatalogueMapping] ([Id]) ON DELETE NO ACTION
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'Original Manufacturer''s message (the new incoming message id)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageCloseBy', 'COLUMN', N'OriginalCodeId';
    SET @description = N'The closing (older) incoming message Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'tblTCMessageCloseBy', 'COLUMN', N'CloseOriginalCodeId';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCGlobalCategories_ParentId] ON [tblTCGlobalCategories] ([ParentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCGlobalMessages_ColourId] ON [tblTCGlobalMessages] ([ColourId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCGlobalMessages_GlobalCategoryId] ON [tblTCGlobalMessages] ([GlobalCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCIncommingMessages_CloseByMessageId] ON [tblTCIncommingMessages] ([CloseByMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCIncommingMessages_MessageReceivedId] ON [tblTCIncommingMessages] ([MessageReceivedId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCMessageCatalogueMapping_GlobalMessageId] ON [tblTCMessageCatalogueMapping] ([GlobalMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCMessageCatalogueMapping_MessageCatalogueId] ON [tblTCMessageCatalogueMapping] ([MessageCatalogueId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCMessageCloseBy_CloseOriginalCodeId] ON [tblTCMessageCloseBy] ([CloseOriginalCodeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCMessageComments_IncommingMessageId] ON [tblTCMessageComments] ([IncommingMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCMessageCustom_IncommingMessageId] ON [tblTCMessageCustom] ([IncommingMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCOutOfOrderDetails_OutOfOrderSummaryId] ON [tblTCOutOfOrderDetails] ([OutOfOrderSummaryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCOutOfOrderRulesDetails_GlobalMessageId] ON [tblTCOutOfOrderRulesDetails] ([GlobalMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCOutOfOrderRulesDetails_RulesHeaderId] ON [tblTCOutOfOrderRulesDetails] ([RulesHeaderId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCOutOfOrderRulesHeaders_RulesGroupId] ON [tblTCOutOfOrderRulesHeaders] ([RulesGroupId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCServicePoints] ON [tblTCServicePoints] ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblTCServicePoints_MessageCatalogeId] ON [tblTCServicePoints] ([MessageCatalogeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120140339_InitialMigration')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220120140339_InitialMigration', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCServicePoints] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCServicePoints] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCServicePoints] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderSummary] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderSummary] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderSummary] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderRulesHeaders] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderRulesHeaders] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderRulesHeaders] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderRulesGroups] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderRulesGroups] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderRulesGroups] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderRulesDetails] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderRulesDetails] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderRulesDetails] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderDetails] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderDetails] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCOutOfOrderDetails] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCNotificationsTemplates] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCNotificationsTemplates] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCNotificationsTemplates] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCNotificationsRules] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCNotificationsRules] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCNotificationsRules] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCNotificationHistory] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCNotificationHistory] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCNotificationHistory] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCMessagesReceived] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCMessagesReceived] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCMessagesReceived] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCMessageCustom] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCMessageCustom] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCMessageCustom] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCMessageComments] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCMessageComments] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCMessageComments] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCMessageCloseBy] ADD [Id] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCIncommingMessages] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCIncommingMessages] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCIncommingMessages] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCColours] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCColours] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    ALTER TABLE [tblTCColours] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125082248_InheritedEntitiesWithCustomBaseEntity')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220125082248_InheritedEntitiesWithCustomBaseEntity', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125203215_AddCFReplicatedServicePointTable')
BEGIN
    CREATE TABLE [tblCommonServicePoints] (
        [Id] int NOT NULL,
        [Code] nvarchar(50) NULL,
        [Name] nvarchar(50) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonServicePoints] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220125203215_AddCFReplicatedServicePointTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220125203215_AddCFReplicatedServicePointTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [FK_tblCommonGlobalMessages_tblCommonColours];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [FK_tblCommonGlobalMessages_tblCommonGlobalCategories_GlobalCategoryId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    ALTER TABLE [tblTCMessageCatalogueMapping] DROP CONSTRAINT [FK_tblCommonMessageCatalogueMapping_tblCommonGlobalMessages];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    ALTER TABLE [tblTCOutOfOrderRulesDetails] DROP CONSTRAINT [FK_tblCommonOutOfOrderRulesDetails_tblCommonGlobalMessages];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    DROP INDEX [IX_tblTCOutOfOrderRulesDetails_GlobalMessageId] ON [tblTCOutOfOrderRulesDetails];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    DROP INDEX [IX_tblTCMessageCatalogueMapping_GlobalMessageId] ON [tblTCMessageCatalogueMapping];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [PK_tblTCGlobalMessages];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCGlobalMessages]') AND [c].[name] = N'Id');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [tblTCGlobalMessages] DROP COLUMN [Id];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCGlobalMessages]') AND [c].[name] = N'CreatedAt');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [tblTCGlobalMessages] DROP COLUMN [CreatedAt];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCGlobalMessages]') AND [c].[name] = N'IsActive');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [tblTCGlobalMessages] DROP COLUMN [IsActive];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCGlobalMessages]') AND [c].[name] = N'UpdatedAt');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [tblTCGlobalMessages] DROP COLUMN [UpdatedAt];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD [GlobalMessageId] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD CONSTRAINT [FK_tblTCGlobalMessages_tblTCColours_ColourId] FOREIGN KEY ([ColourId]) REFERENCES [tblTCColours] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD CONSTRAINT [FK_tblTCGlobalMessages_tblTCGlobalCategories_GlobalCategoryId] FOREIGN KEY ([GlobalCategoryId]) REFERENCES [tblTCGlobalCategories] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092144_RemovedIdFromGlobalMessages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220126092144_RemovedIdFromGlobalMessages', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [FK_tblTCGlobalMessages_tblTCColours_ColourId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [FK_tblTCGlobalMessages_tblTCGlobalCategories_GlobalCategoryId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCGlobalMessages]') AND [c].[name] = N'GlobalMessageId');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [tblTCGlobalMessages] DROP COLUMN [GlobalMessageId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD [Id] bigint NOT NULL IDENTITY;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD [CreatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD [IsActive] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD [UpdatedAt] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD CONSTRAINT [PK_tblTCGlobalMessages] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    CREATE INDEX [IX_tblTCOutOfOrderRulesDetails_GlobalMessageId] ON [tblTCOutOfOrderRulesDetails] ([GlobalMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    CREATE INDEX [IX_tblTCMessageCatalogueMapping_GlobalMessageId] ON [tblTCMessageCatalogueMapping] ([GlobalMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD CONSTRAINT [FK_tblCommonGlobalMessages_tblCommonColours] FOREIGN KEY ([ColourId]) REFERENCES [tblTCColours] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD CONSTRAINT [FK_tblCommonGlobalMessages_tblCommonGlobalCategories_GlobalCategoryId] FOREIGN KEY ([GlobalCategoryId]) REFERENCES [tblTCGlobalCategories] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    ALTER TABLE [tblTCMessageCatalogueMapping] ADD CONSTRAINT [FK_tblCommonMessageCatalogueMapping_tblCommonGlobalMessages] FOREIGN KEY ([GlobalMessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    ALTER TABLE [tblTCOutOfOrderRulesDetails] ADD CONSTRAINT [FK_tblCommonOutOfOrderRulesDetails_tblCommonGlobalMessages] FOREIGN KEY ([GlobalMessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126092926_AddedAutoIncrementInGlobalMessages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220126092926_AddedAutoIncrementInGlobalMessages', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127091916_AddMessageSeverityTableAndMessageSourceTable')
BEGIN
    CREATE TABLE [tblTcmessageSeverity] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        CONSTRAINT [PK_tblTcmessageSeverity] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127091916_AddMessageSeverityTableAndMessageSourceTable')
BEGIN
    CREATE TABLE [tblTcmessageSource] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        CONSTRAINT [PK_tblTcmessageSource] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127091916_AddMessageSeverityTableAndMessageSourceTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220127091916_AddMessageSeverityTableAndMessageSourceTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127101221_SeedingDataInSeverityTable')
BEGIN

    SET IDENTITY_INSERT [dbo].[tblTcmessageSeverity] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127101221_SeedingDataInSeverityTable')
BEGIN
    INSERT [dbo].[tblTcmessageSeverity] ([Id], [Name]) VALUES 
    (0, N'Info')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127101221_SeedingDataInSeverityTable')
BEGIN
    INSERT [dbo].[tblTcmessageSeverity] ([Id], [Name]) VALUES 
    (1, N'Warning')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127101221_SeedingDataInSeverityTable')
BEGIN
    INSERT [dbo].[tblTcmessageSeverity] ([Id], [Name]) VALUES 
    (2, N'Error')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127101221_SeedingDataInSeverityTable')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblTcmessageSeverity] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127101221_SeedingDataInSeverityTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220127101221_SeedingDataInSeverityTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127102224_SeedingDataInSourceTable')
BEGIN

    SET IDENTITY_INSERT [dbo].[tblTcmessageSource] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127102224_SeedingDataInSourceTable')
BEGIN
    INSERT [dbo].[tblTcmessageSource] ([Id], [Name]) VALUES 
    (0, N'System Messages')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127102224_SeedingDataInSourceTable')
BEGIN
    INSERT [dbo].[tblTcmessageSource] ([Id], [Name]) VALUES 
    (1, N'Application Messages')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127102224_SeedingDataInSourceTable')
BEGIN
    INSERT [dbo].[tblTcmessageSource] ([Id], [Name]) VALUES 
    (2, N'User Messages')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127102224_SeedingDataInSourceTable')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblTcmessageSource] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127102224_SeedingDataInSourceTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220127102224_SeedingDataInSourceTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127110352_Add1NRelationOfSourceAndSeverity')
BEGIN
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCGlobalMessages]') AND [c].[name] = N'SourceId');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [tblTCGlobalMessages] ALTER COLUMN [SourceId] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127110352_Add1NRelationOfSourceAndSeverity')
BEGIN
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCGlobalMessages]') AND [c].[name] = N'SeverityId');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [tblTCGlobalMessages] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [tblTCGlobalMessages] ALTER COLUMN [SeverityId] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127110352_Add1NRelationOfSourceAndSeverity')
BEGIN
    CREATE INDEX [IX_tblTCGlobalMessages_SeverityId] ON [tblTCGlobalMessages] ([SeverityId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127110352_Add1NRelationOfSourceAndSeverity')
BEGIN
    CREATE INDEX [IX_tblTCGlobalMessages_SourceId] ON [tblTCGlobalMessages] ([SourceId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127110352_Add1NRelationOfSourceAndSeverity')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD CONSTRAINT [FK_tblTCGlobalMessages_tblTcmessageSeverity_SeverityId] FOREIGN KEY ([SeverityId]) REFERENCES [tblTcmessageSeverity] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127110352_Add1NRelationOfSourceAndSeverity')
BEGIN
    ALTER TABLE [tblTCGlobalMessages] ADD CONSTRAINT [FK_tblTCGlobalMessages_tblTcmessageSource_SourceId] FOREIGN KEY ([SourceId]) REFERENCES [tblTcmessageSource] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127110352_Add1NRelationOfSourceAndSeverity')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220127110352_Add1NRelationOfSourceAndSeverity', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220202120422_AddSequenceIdColumnInGlobalCategory')
BEGIN
    ALTER TABLE [tblTCGlobalCategories] ADD [SequenceId] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220202120422_AddSequenceIdColumnInGlobalCategory')
BEGIN

                    UPDATE tblTCGlobalCategories SET SequenceId = Id;

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220202120422_AddSequenceIdColumnInGlobalCategory')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220202120422_AddSequenceIdColumnInGlobalCategory', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215074543_AddingConsoleAndOperationalStatusTables')
BEGIN
    CREATE TABLE [TblTcoperationalStatuses] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(max) NULL,
        CONSTRAINT [PK_TblTcoperationalStatuses] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215074543_AddingConsoleAndOperationalStatusTables')
BEGIN
    CREATE TABLE [TblTconsoles] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(max) NULL,
        [Description] nvarchar(max) NULL,
        [AddToDashboard] bit NOT NULL,
        [OperationalStatusId] bigint NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_TblTconsoles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TblTconsoles_TblTcoperationalStatuses_OperationalStatusId] FOREIGN KEY ([OperationalStatusId]) REFERENCES [TblTcoperationalStatuses] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215074543_AddingConsoleAndOperationalStatusTables')
BEGIN
    CREATE INDEX [IX_TblTconsoles_OperationalStatusId] ON [TblTconsoles] ([OperationalStatusId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215074543_AddingConsoleAndOperationalStatusTables')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220215074543_AddingConsoleAndOperationalStatusTables', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215075119_SeedingDataInOperationalStatusTable')
BEGIN

    SET IDENTITY_INSERT [dbo].[TblTcoperationalStatuses] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215075119_SeedingDataInOperationalStatusTable')
BEGIN
    INSERT [dbo].[TblTcoperationalStatuses] ([Id], [Name]) VALUES 
    (1, N'All fine')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215075119_SeedingDataInOperationalStatusTable')
BEGIN
    INSERT [dbo].[TblTcoperationalStatuses] ([Id], [Name]) VALUES 
    (2, N'Working needs attention')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215075119_SeedingDataInOperationalStatusTable')
BEGIN
    INSERT [dbo].[TblTcoperationalStatuses] ([Id], [Name]) VALUES 
    (3, N'Working with errors')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215075119_SeedingDataInOperationalStatusTable')
BEGIN
    INSERT [dbo].[TblTcoperationalStatuses] ([Id], [Name]) VALUES 
    (4, N'Out of order')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215075119_SeedingDataInOperationalStatusTable')
BEGIN
    SET IDENTITY_INSERT [dbo].[TblTcoperationalStatuses] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215075119_SeedingDataInOperationalStatusTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220215075119_SeedingDataInOperationalStatusTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215090739_AddingViewTypeTable')
BEGIN
    ALTER TABLE [TblTconsoles] ADD [ViewTypeId] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215090739_AddingViewTypeTable')
BEGIN
    CREATE TABLE [TblTcviewTypes] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(max) NULL,
        CONSTRAINT [PK_TblTcviewTypes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215090739_AddingViewTypeTable')
BEGIN
    CREATE INDEX [IX_TblTconsoles_ViewTypeId] ON [TblTconsoles] ([ViewTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215090739_AddingViewTypeTable')
BEGIN
    ALTER TABLE [TblTconsoles] ADD CONSTRAINT [FK_TblTconsoles_TblTcviewTypes_ViewTypeId] FOREIGN KEY ([ViewTypeId]) REFERENCES [TblTcviewTypes] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215090739_AddingViewTypeTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220215090739_AddingViewTypeTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215091501_SeedingDataInViewTypeTable')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[TblTcviewTypes]'))
        SET IDENTITY_INSERT [TblTcviewTypes] ON;
    EXEC(N'INSERT INTO [TblTcviewTypes] ([Id], [Name])
    VALUES (CAST(1 AS bigint), N''Condensed''),
    (CAST(2 AS bigint), N''Detailed''),
    (CAST(3 AS bigint), N''Icon''),
    (CAST(4 AS bigint), N''Google'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[TblTcviewTypes]'))
        SET IDENTITY_INSERT [TblTcviewTypes] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215091501_SeedingDataInViewTypeTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220215091501_SeedingDataInViewTypeTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215104842_RemoveOperationalStatusColumnFromConsoleTable')
BEGIN
    ALTER TABLE [TblTconsoles] DROP CONSTRAINT [FK_TblTconsoles_TblTcoperationalStatuses_OperationalStatusId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215104842_RemoveOperationalStatusColumnFromConsoleTable')
BEGIN
    DROP INDEX [IX_TblTconsoles_OperationalStatusId] ON [TblTconsoles];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215104842_RemoveOperationalStatusColumnFromConsoleTable')
BEGIN
    DECLARE @var7 sysname;
    SELECT @var7 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TblTconsoles]') AND [c].[name] = N'OperationalStatusId');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [TblTconsoles] DROP CONSTRAINT [' + @var7 + '];');
    ALTER TABLE [TblTconsoles] DROP COLUMN [OperationalStatusId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215104842_RemoveOperationalStatusColumnFromConsoleTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220215104842_RemoveOperationalStatusColumnFromConsoleTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    DECLARE @var8 sysname;
    SELECT @var8 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TblTconsoles]') AND [c].[name] = N'Name');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [TblTconsoles] DROP CONSTRAINT [' + @var8 + '];');
    ALTER TABLE [TblTconsoles] ALTER COLUMN [Name] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    DECLARE @var9 sysname;
    SELECT @var9 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TblTconsoles]') AND [c].[name] = N'Description');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [TblTconsoles] DROP CONSTRAINT [' + @var9 + '];');
    ALTER TABLE [TblTconsoles] ALTER COLUMN [Description] nvarchar(150) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    ALTER TABLE [TblTconsoles] ADD [NoOfServicePointsApplied] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE TABLE [tblTCConsoleGlobalCategoryMapping] (
        [Id] bigint NOT NULL IDENTITY,
        [ConsoleId] bigint NOT NULL,
        [GlobalCategoryId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCConsoleGlobalCategoryMapping] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTCConsoleGlobalCategoryMapping_tblTCGlobalCategories_GlobalCategoryId] FOREIGN KEY ([GlobalCategoryId]) REFERENCES [tblTCGlobalCategories] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTCConsoleGlobalCategoryMapping_TblTconsoles_ConsoleId] FOREIGN KEY ([ConsoleId]) REFERENCES [TblTconsoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE TABLE [tblTCConsoleGlobalMessageMapping] (
        [Id] bigint NOT NULL IDENTITY,
        [ConsoleId] bigint NOT NULL,
        [GlobalMessageId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCConsoleGlobalMessageMapping] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTCConsoleGlobalMessageMapping_tblTCGlobalMessages_GlobalMessageId] FOREIGN KEY ([GlobalMessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTCConsoleGlobalMessageMapping_TblTconsoles_ConsoleId] FOREIGN KEY ([ConsoleId]) REFERENCES [TblTconsoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE TABLE [tblTCConsoleLocation] (
        [Id] bigint NOT NULL IDENTITY,
        [ConsoleId] bigint NOT NULL,
        [LocationId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCConsoleLocation] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTCConsoleLocation_TblTconsoles_ConsoleId] FOREIGN KEY ([ConsoleId]) REFERENCES [TblTconsoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE TABLE [tblTCConsoleOperationalStatusMapping] (
        [Id] bigint NOT NULL IDENTITY,
        [ConsoleId] bigint NOT NULL,
        [OperationalStatusId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCConsoleOperationalStatusMapping] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTCConsoleOperationalStatusMapping_TblTconsoles_ConsoleId] FOREIGN KEY ([ConsoleId]) REFERENCES [TblTconsoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblTCConsoleOperationalStatusMapping_TblTcoperationalStatuses_OperationalStatusId] FOREIGN KEY ([OperationalStatusId]) REFERENCES [TblTcoperationalStatuses] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE TABLE [tblTCConsoleServicePoint] (
        [Id] bigint NOT NULL IDENTITY,
        [ConsoleId] bigint NOT NULL,
        [ServicePointId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCConsoleServicePoint] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTCConsoleServicePoint_TblTconsoles_ConsoleId] FOREIGN KEY ([ConsoleId]) REFERENCES [TblTconsoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE TABLE [tblTCConsoleServicePointGroup] (
        [Id] bigint NOT NULL IDENTITY,
        [ConsoleId] bigint NOT NULL,
        [ServicePointGroupId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCConsoleServicePointGroup] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTCConsoleServicePointGroup_TblTconsoles_ConsoleId] FOREIGN KEY ([ConsoleId]) REFERENCES [TblTconsoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE INDEX [IX_tblTCConsoleGlobalCategoryMapping_ConsoleId] ON [tblTCConsoleGlobalCategoryMapping] ([ConsoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE INDEX [IX_tblTCConsoleGlobalCategoryMapping_GlobalCategoryId] ON [tblTCConsoleGlobalCategoryMapping] ([GlobalCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE INDEX [IX_tblTCConsoleGlobalMessageMapping_ConsoleId] ON [tblTCConsoleGlobalMessageMapping] ([ConsoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE INDEX [IX_tblTCConsoleGlobalMessageMapping_GlobalMessageId] ON [tblTCConsoleGlobalMessageMapping] ([GlobalMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE INDEX [IX_tblTCConsoleLocation_ConsoleId] ON [tblTCConsoleLocation] ([ConsoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE INDEX [IX_tblTCConsoleOperationalStatusMapping_ConsoleId] ON [tblTCConsoleOperationalStatusMapping] ([ConsoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE INDEX [IX_tblTCConsoleOperationalStatusMapping_OperationalStatusId] ON [tblTCConsoleOperationalStatusMapping] ([OperationalStatusId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE INDEX [IX_tblTCConsoleServicePoint_ConsoleId] ON [tblTCConsoleServicePoint] ([ConsoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    CREATE INDEX [IX_tblTCConsoleServicePointGroup_ConsoleId] ON [tblTCConsoleServicePointGroup] ([ConsoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220216071056_AddingManyToManyTablesWithChangingConsoleColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220218113150_MakingServeityAndIncommingMessagesOneToManyRelation')
BEGIN
    DECLARE @var10 sysname;
    SELECT @var10 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCIncommingMessages]') AND [c].[name] = N'SeverityId');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [tblTCIncommingMessages] DROP CONSTRAINT [' + @var10 + '];');
    ALTER TABLE [tblTCIncommingMessages] ALTER COLUMN [SeverityId] bigint NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220218113150_MakingServeityAndIncommingMessagesOneToManyRelation')
BEGIN
    CREATE INDEX [IX_tblTCIncommingMessages_SeverityId] ON [tblTCIncommingMessages] ([SeverityId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220218113150_MakingServeityAndIncommingMessagesOneToManyRelation')
BEGIN
    ALTER TABLE [tblTCIncommingMessages] ADD CONSTRAINT [FK_tblTCIncommingMessages_tblTcmessageSeverity_SeverityId] FOREIGN KEY ([SeverityId]) REFERENCES [tblTcmessageSeverity] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220218113150_MakingServeityAndIncommingMessagesOneToManyRelation')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220218113150_MakingServeityAndIncommingMessagesOneToManyRelation', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222130605_AddingAuthorColumnInMessageCommentTable')
BEGIN
    ALTER TABLE [tblTCMessageComments] ADD [Author] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222130605_AddingAuthorColumnInMessageCommentTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220222130605_AddingAuthorColumnInMessageCommentTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223114609_ChangeColumnNameComment')
BEGIN
    EXEC sp_rename N'[tblTCMessageComments].[Comments]', N'Comment', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223114609_ChangeColumnNameComment')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220223114609_ChangeColumnNameComment', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223171431_UpdateOperationalStatuses')
BEGIN

    update TblTcoperationalStatuses set [Name] = 'All Fine' where Id = 1
    update TblTcoperationalStatuses set [Name] = 'Out Of Order' where Id = 2
    update TblTcoperationalStatuses set [Name] = 'Working With Errors' where Id = 3
    update TblTcoperationalStatuses set [Name] = 'Needs Attention' where Id = 4
    SET IDENTITY_INSERT [dbo].[TblTcoperationalStatuses] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223171431_UpdateOperationalStatuses')
BEGIN
    INSERT [dbo].[TblTcoperationalStatuses] ([Id], [Name]) VALUES 
    (-1, N'Unknown')
    SET IDENTITY_INSERT [dbo].[TblTcoperationalStatuses] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223171431_UpdateOperationalStatuses')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220223171431_UpdateOperationalStatuses', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220228065216_AddColourColumnInConsoleTable')
BEGIN
    ALTER TABLE [TblTconsoles] ADD [ColourId] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220228065216_AddColourColumnInConsoleTable')
BEGIN
    CREATE INDEX [IX_TblTconsoles_ColourId] ON [TblTconsoles] ([ColourId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220228065216_AddColourColumnInConsoleTable')
BEGIN
    ALTER TABLE [TblTconsoles] ADD CONSTRAINT [FK_TblTconsoles_tblTCColours_ColourId] FOREIGN KEY ([ColourId]) REFERENCES [tblTCColours] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220228065216_AddColourColumnInConsoleTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220228065216_AddColourColumnInConsoleTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220228112737_AddingPreferenceTable')
BEGIN
    CREATE TABLE [TblTPreference] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] bigint NOT NULL,
        [ConsoleId] bigint NULL,
        [ViewTypeId] bigint NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_TblTPreference] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TblTPreference_TblTconsoles_ConsoleId] FOREIGN KEY ([ConsoleId]) REFERENCES [TblTconsoles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TblTPreference_TblTcviewTypes_ViewTypeId] FOREIGN KEY ([ViewTypeId]) REFERENCES [TblTcviewTypes] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220228112737_AddingPreferenceTable')
BEGIN
    CREATE INDEX [IX_TblTPreference_ConsoleId] ON [TblTPreference] ([ConsoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220228112737_AddingPreferenceTable')
BEGIN
    CREATE INDEX [IX_TblTPreference_ViewTypeId] ON [TblTPreference] ([ViewTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220228112737_AddingPreferenceTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220228112737_AddingPreferenceTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220301092826_AddSequenceIdColumnInPreferenceTable')
BEGIN
    ALTER TABLE [TblTPreference] ADD [SequenceId] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220301092826_AddSequenceIdColumnInPreferenceTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220301092826_AddSequenceIdColumnInPreferenceTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220316102708_CorrectingMessageCatalogueSpellingInTCServicePointEntity')
BEGIN
    EXEC sp_rename N'[tblTCServicePoints].[MessageCatalogeId]', N'MessageCatalogueId', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220316102708_CorrectingMessageCatalogueSpellingInTCServicePointEntity')
BEGIN
    EXEC sp_rename N'[tblTCServicePoints].[IX_tblTCServicePoints_MessageCatalogeId]', N'IX_tblTCServicePoints_MessageCatalogueId', N'INDEX';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220316102708_CorrectingMessageCatalogueSpellingInTCServicePointEntity')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220316102708_CorrectingMessageCatalogueSpellingInTCServicePointEntity', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321104436_SeedColorInConsolesAndGlobalMesagesTable')
BEGIN

                    UPDATE [dbo].[TblTconsoles]
                    SET    [ColourId] = 1;

                    UPDATE [dbo].[tblTCGlobalMessages]
                    SET    [ColourId] = 1;
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321104436_SeedColorInConsolesAndGlobalMesagesTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220321104436_SeedColorInConsolesAndGlobalMesagesTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321105627_DeleteAllColorsRowsExceptFirst')
BEGIN

                    DELETE FROM [dbo].[tblTCColours] WHERE [Id] > 1;
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321105627_DeleteAllColorsRowsExceptFirst')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220321105627_DeleteAllColorsRowsExceptFirst', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321105930_SeedColorsInColorTable')
BEGIN

                    SET IDENTITY_INSERT [dbo].[tblTCColours] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321105930_SeedColorsInColorTable')
BEGIN
    INSERT [dbo].[tblTCColours] ([Id],[ColourB],[ColourF],[Description],[CreatedAt],[IsActive],[UpdatedAt]) VALUES 
                    (2, N'70bbfd', N'70bbfd', N'70bbfd', 0, 1, 0),
                    (3, N'fa4a86', N'fa4a86', N'fa4a86', 0, 1, 0),
                    (4, N'f6da6e', N'f6da6e', N'f6da6e', 0, 1, 0),
                    (5, N'7ed321', N'7ed321', N'7ed321', 0, 1, 0),
                    (6, N'b635ba', N'b635ba', N'b635ba', 0, 1, 0),
                    (7, N'ff4861', N'ff4861', N'ff4861', 0, 1, 0),
                    (8, N'38c3d7', N'38c3d7', N'38c3d7', 0, 1, 0),
                    (9, N'f98330', N'f98330', N'f98330', 0, 1, 0),
                    (10, N'808080', N'808080', N'808080', 0, 1, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321105930_SeedColorsInColorTable')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblTCColours] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321105930_SeedColorsInColorTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220321105930_SeedColorsInColorTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321111338_UpdateFirstColor')
BEGIN

                    UPDATE [dbo].[tblTCColours]
                    SET    [ColourB] = N'4ce1b6', [ColourF] = N'4ce1b6', [Description] = N'4ce1b6'
                    where [Id] = 1;

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321111338_UpdateFirstColor')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220321111338_UpdateFirstColor', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220322082426_AddingEmptyColorInColorTable')
BEGIN

                    SET IDENTITY_INSERT [dbo].[tblTCColours] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220322082426_AddingEmptyColorInColorTable')
BEGIN
    INSERT [dbo].[tblTCColours] ([Id],[ColourB],[ColourF],[Description],[CreatedAt],[IsActive],[UpdatedAt]) VALUES 
                    (-1, N'', N'', N'', 0, 1, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220322082426_AddingEmptyColorInColorTable')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblTCColours] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220322082426_AddingEmptyColorInColorTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220322082426_AddingEmptyColorInColorTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220328103119_AddingEventStartAndEventStopColumn')
BEGIN
    ALTER TABLE [tblTCIncommingMessages] ADD [EventStarted] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220328103119_AddingEventStartAndEventStopColumn')
BEGIN
    ALTER TABLE [tblTCIncommingMessages] ADD [EventStopped] bigint NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220328103119_AddingEventStartAndEventStopColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220328103119_AddingEventStartAndEventStopColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    CREATE TABLE [tblTCServices] (
        [Id] bigint NOT NULL IDENTITY,
        [ServiceName] nvarchar(200) NULL,
        [Description] nvarchar(max) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCServices] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    CREATE TABLE [tblTCServicesRules] (
        [Id] bigint NOT NULL IDENTITY,
        [RuleName] nvarchar(500) NULL,
        [Description] nvarchar(max) NULL,
        [ServiceId] bigint NOT NULL,
        [MessageRelation] smallint NOT NULL,
        [ServicesId] bigint NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCServicesRules] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTCServicesRules_tblTCServices_ServicesId] FOREIGN KEY ([ServicesId]) REFERENCES [tblTCServices] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    CREATE TABLE [tblTCServicesServicePointGroups] (
        [Id] bigint NOT NULL IDENTITY,
        [ServiceId] bigint NOT NULL,
        [ServicePointGroupId] bigint NOT NULL,
        [IsCritical] smallint NOT NULL,
        [ServicesId] bigint NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCServicesServicePointGroups] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTCServicesServicePointGroups_tblTCServices_ServicesId] FOREIGN KEY ([ServicesId]) REFERENCES [tblTCServices] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    CREATE TABLE [tblTCServicesServicePoints] (
        [Id] bigint NOT NULL IDENTITY,
        [ServiceId] bigint NOT NULL,
        [ServicePointId] bigint NOT NULL,
        [IsCritical] smallint NOT NULL,
        [ServicesId] bigint NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCServicesServicePoints] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTCServicesServicePoints_tblTCServices_ServicesId] FOREIGN KEY ([ServicesId]) REFERENCES [tblTCServices] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    CREATE TABLE [tblTCServicesRulesMessageCategories] (
        [Id] bigint NOT NULL IDENTITY,
        [RuleId] bigint NOT NULL,
        [ServicesRulesId] bigint NULL,
        [MessageCategoryId] bigint NOT NULL,
        [GlobalCategoryId] bigint NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCServicesRulesMessageCategories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTCServicesRulesMessageCategories_tblTCGlobalCategories_GlobalCategoryId] FOREIGN KEY ([GlobalCategoryId]) REFERENCES [tblTCGlobalCategories] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblTCServicesRulesMessageCategories_tblTCServicesRules_ServicesRulesId] FOREIGN KEY ([ServicesRulesId]) REFERENCES [tblTCServicesRules] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    CREATE TABLE [tblTCServicesRulesMessages] (
        [Id] bigint NOT NULL IDENTITY,
        [RuleId] bigint NOT NULL,
        [ServicesRulesId] bigint NULL,
        [MessageId] bigint NOT NULL,
        [GlobalMessageId] bigint NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblTCServicesRulesMessages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblTCServicesRulesMessages_tblTCGlobalMessages_GlobalMessageId] FOREIGN KEY ([GlobalMessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblTCServicesRulesMessages_tblTCServicesRules_ServicesRulesId] FOREIGN KEY ([ServicesRulesId]) REFERENCES [tblTCServicesRules] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    CREATE INDEX [IX_tblTCServicesRules_ServicesId] ON [tblTCServicesRules] ([ServicesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    CREATE INDEX [IX_tblTCServicesRulesMessageCategories_GlobalCategoryId] ON [tblTCServicesRulesMessageCategories] ([GlobalCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    CREATE INDEX [IX_tblTCServicesRulesMessageCategories_ServicesRulesId] ON [tblTCServicesRulesMessageCategories] ([ServicesRulesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    CREATE INDEX [IX_tblTCServicesRulesMessages_GlobalMessageId] ON [tblTCServicesRulesMessages] ([GlobalMessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    CREATE INDEX [IX_tblTCServicesRulesMessages_ServicesRulesId] ON [tblTCServicesRulesMessages] ([ServicesRulesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    CREATE INDEX [IX_tblTCServicesServicePointGroups_ServicesId] ON [tblTCServicesServicePointGroups] ([ServicesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    CREATE INDEX [IX_tblTCServicesServicePoints_ServicesId] ON [tblTCServicesServicePoints] ([ServicesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404114333_AddingServicesAndRulesTables')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220404114333_AddingServicesAndRulesTables', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406042910_CorrectingServicesIdNames')
BEGIN
    ALTER TABLE [tblTCServicesRules] DROP CONSTRAINT [FK_tblTCServicesRules_tblTCServices_ServicesId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406042910_CorrectingServicesIdNames')
BEGIN
    DECLARE @var11 sysname;
    SELECT @var11 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCServicesRules]') AND [c].[name] = N'ServiceId');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [tblTCServicesRules] DROP CONSTRAINT [' + @var11 + '];');
    ALTER TABLE [tblTCServicesRules] DROP COLUMN [ServiceId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406042910_CorrectingServicesIdNames')
BEGIN
    DROP INDEX [IX_tblTCServicesRules_ServicesId] ON [tblTCServicesRules];
    DECLARE @var12 sysname;
    SELECT @var12 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCServicesRules]') AND [c].[name] = N'ServicesId');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [tblTCServicesRules] DROP CONSTRAINT [' + @var12 + '];');
    ALTER TABLE [tblTCServicesRules] ALTER COLUMN [ServicesId] bigint NOT NULL;
    ALTER TABLE [tblTCServicesRules] ADD DEFAULT CAST(0 AS bigint) FOR [ServicesId];
    CREATE INDEX [IX_tblTCServicesRules_ServicesId] ON [tblTCServicesRules] ([ServicesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406042910_CorrectingServicesIdNames')
BEGIN
    ALTER TABLE [tblTCServicesRules] ADD CONSTRAINT [FK_tblTCServicesRules_tblTCServices_ServicesId] FOREIGN KEY ([ServicesId]) REFERENCES [tblTCServices] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406042910_CorrectingServicesIdNames')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220406042910_CorrectingServicesIdNames', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043223_CorrectingMessageCategoryIdName')
BEGIN
    ALTER TABLE [tblTCServicesRulesMessageCategories] DROP CONSTRAINT [FK_tblTCServicesRulesMessageCategories_tblTCGlobalCategories_GlobalCategoryId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043223_CorrectingMessageCategoryIdName')
BEGIN
    DROP INDEX [IX_tblTCServicesRulesMessageCategories_GlobalCategoryId] ON [tblTCServicesRulesMessageCategories];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043223_CorrectingMessageCategoryIdName')
BEGIN
    DECLARE @var13 sysname;
    SELECT @var13 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCServicesRulesMessageCategories]') AND [c].[name] = N'GlobalCategoryId');
    IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [tblTCServicesRulesMessageCategories] DROP CONSTRAINT [' + @var13 + '];');
    ALTER TABLE [tblTCServicesRulesMessageCategories] DROP COLUMN [GlobalCategoryId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043223_CorrectingMessageCategoryIdName')
BEGIN
    CREATE INDEX [IX_tblTCServicesRulesMessageCategories_MessageCategoryId] ON [tblTCServicesRulesMessageCategories] ([MessageCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043223_CorrectingMessageCategoryIdName')
BEGIN
    ALTER TABLE [tblTCServicesRulesMessageCategories] ADD CONSTRAINT [FK_tblTCServicesRulesMessageCategories_tblTCGlobalCategories_MessageCategoryId] FOREIGN KEY ([MessageCategoryId]) REFERENCES [tblTCGlobalCategories] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043223_CorrectingMessageCategoryIdName')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220406043223_CorrectingMessageCategoryIdName', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    ALTER TABLE [tblTCServicesRulesMessageCategories] DROP CONSTRAINT [FK_tblTCServicesRulesMessageCategories_tblTCServicesRules_ServicesRulesId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    ALTER TABLE [tblTCServicesRulesMessages] DROP CONSTRAINT [FK_tblTCServicesRulesMessages_tblTCGlobalMessages_GlobalMessageId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    ALTER TABLE [tblTCServicesRulesMessages] DROP CONSTRAINT [FK_tblTCServicesRulesMessages_tblTCServicesRules_ServicesRulesId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    DROP INDEX [IX_tblTCServicesRulesMessages_GlobalMessageId] ON [tblTCServicesRulesMessages];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    DROP INDEX [IX_tblTCServicesRulesMessages_ServicesRulesId] ON [tblTCServicesRulesMessages];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    DROP INDEX [IX_tblTCServicesRulesMessageCategories_ServicesRulesId] ON [tblTCServicesRulesMessageCategories];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    DECLARE @var14 sysname;
    SELECT @var14 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCServicesRulesMessages]') AND [c].[name] = N'GlobalMessageId');
    IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [tblTCServicesRulesMessages] DROP CONSTRAINT [' + @var14 + '];');
    ALTER TABLE [tblTCServicesRulesMessages] DROP COLUMN [GlobalMessageId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    DECLARE @var15 sysname;
    SELECT @var15 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCServicesRulesMessages]') AND [c].[name] = N'ServicesRulesId');
    IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [tblTCServicesRulesMessages] DROP CONSTRAINT [' + @var15 + '];');
    ALTER TABLE [tblTCServicesRulesMessages] DROP COLUMN [ServicesRulesId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    DECLARE @var16 sysname;
    SELECT @var16 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCServicesRulesMessageCategories]') AND [c].[name] = N'ServicesRulesId');
    IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [tblTCServicesRulesMessageCategories] DROP CONSTRAINT [' + @var16 + '];');
    ALTER TABLE [tblTCServicesRulesMessageCategories] DROP COLUMN [ServicesRulesId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    CREATE INDEX [IX_tblTCServicesRulesMessages_MessageId] ON [tblTCServicesRulesMessages] ([MessageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    CREATE INDEX [IX_tblTCServicesRulesMessages_RuleId] ON [tblTCServicesRulesMessages] ([RuleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    CREATE INDEX [IX_tblTCServicesRulesMessageCategories_RuleId] ON [tblTCServicesRulesMessageCategories] ([RuleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    ALTER TABLE [tblTCServicesRulesMessageCategories] ADD CONSTRAINT [FK_tblTCServicesRulesMessageCategories_tblTCServicesRules_RuleId] FOREIGN KEY ([RuleId]) REFERENCES [tblTCServicesRules] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    ALTER TABLE [tblTCServicesRulesMessages] ADD CONSTRAINT [FK_tblTCServicesRulesMessages_tblTCGlobalMessages_MessageId] FOREIGN KEY ([MessageId]) REFERENCES [tblTCGlobalMessages] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    ALTER TABLE [tblTCServicesRulesMessages] ADD CONSTRAINT [FK_tblTCServicesRulesMessages_tblTCServicesRules_RuleId] FOREIGN KEY ([RuleId]) REFERENCES [tblTCServicesRules] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406043511_CorrectingMessageAndRuleNames')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220406043511_CorrectingMessageAndRuleNames', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406044023_CorrectingServicePointAndGroupNames')
BEGIN
    ALTER TABLE [tblTCServicesServicePointGroups] DROP CONSTRAINT [FK_tblTCServicesServicePointGroups_tblTCServices_ServicesId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406044023_CorrectingServicePointAndGroupNames')
BEGIN
    ALTER TABLE [tblTCServicesServicePoints] DROP CONSTRAINT [FK_tblTCServicesServicePoints_tblTCServices_ServicesId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406044023_CorrectingServicePointAndGroupNames')
BEGIN
    DECLARE @var17 sysname;
    SELECT @var17 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCServicesServicePoints]') AND [c].[name] = N'ServiceId');
    IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [tblTCServicesServicePoints] DROP CONSTRAINT [' + @var17 + '];');
    ALTER TABLE [tblTCServicesServicePoints] DROP COLUMN [ServiceId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406044023_CorrectingServicePointAndGroupNames')
BEGIN
    DECLARE @var18 sysname;
    SELECT @var18 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCServicesServicePointGroups]') AND [c].[name] = N'ServiceId');
    IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [tblTCServicesServicePointGroups] DROP CONSTRAINT [' + @var18 + '];');
    ALTER TABLE [tblTCServicesServicePointGroups] DROP COLUMN [ServiceId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406044023_CorrectingServicePointAndGroupNames')
BEGIN
    DROP INDEX [IX_tblTCServicesServicePoints_ServicesId] ON [tblTCServicesServicePoints];
    DECLARE @var19 sysname;
    SELECT @var19 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCServicesServicePoints]') AND [c].[name] = N'ServicesId');
    IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [tblTCServicesServicePoints] DROP CONSTRAINT [' + @var19 + '];');
    ALTER TABLE [tblTCServicesServicePoints] ALTER COLUMN [ServicesId] bigint NOT NULL;
    ALTER TABLE [tblTCServicesServicePoints] ADD DEFAULT CAST(0 AS bigint) FOR [ServicesId];
    CREATE INDEX [IX_tblTCServicesServicePoints_ServicesId] ON [tblTCServicesServicePoints] ([ServicesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406044023_CorrectingServicePointAndGroupNames')
BEGIN
    DROP INDEX [IX_tblTCServicesServicePointGroups_ServicesId] ON [tblTCServicesServicePointGroups];
    DECLARE @var20 sysname;
    SELECT @var20 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblTCServicesServicePointGroups]') AND [c].[name] = N'ServicesId');
    IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [tblTCServicesServicePointGroups] DROP CONSTRAINT [' + @var20 + '];');
    ALTER TABLE [tblTCServicesServicePointGroups] ALTER COLUMN [ServicesId] bigint NOT NULL;
    ALTER TABLE [tblTCServicesServicePointGroups] ADD DEFAULT CAST(0 AS bigint) FOR [ServicesId];
    CREATE INDEX [IX_tblTCServicesServicePointGroups_ServicesId] ON [tblTCServicesServicePointGroups] ([ServicesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406044023_CorrectingServicePointAndGroupNames')
BEGIN
    ALTER TABLE [tblTCServicesServicePointGroups] ADD CONSTRAINT [FK_tblTCServicesServicePointGroups_tblTCServices_ServicesId] FOREIGN KEY ([ServicesId]) REFERENCES [tblTCServices] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406044023_CorrectingServicePointAndGroupNames')
BEGIN
    ALTER TABLE [tblTCServicesServicePoints] ADD CONSTRAINT [FK_tblTCServicesServicePoints_tblTCServices_ServicesId] FOREIGN KEY ([ServicesId]) REFERENCES [tblTCServices] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220406044023_CorrectingServicePointAndGroupNames')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220406044023_CorrectingServicePointAndGroupNames', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519100537_CreatingServicesViewTable')
BEGIN
exec sp_executesql N'
                   CREATE View [dbo].[ServicesView] As
                                    SELECT s.[Id]
    									  ,s.[ServiceName]
    									  ,s.[Description]
    									  ,s.[IsActive]
    									  ,isNull((
                                    select top 1 sSP.IsCritical from [tblTCServicesServicePoints] sSP
                                    where s.Id = sSp.ServicesId
                                    ),0) [IsCritical]
                                    FROM [TotalCare].[dbo].[tblTCServices] s'

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519100537_CreatingServicesViewTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220519100537_CreatingServicesViewTable', N'5.0.1');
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

