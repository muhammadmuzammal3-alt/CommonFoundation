
USE [master]
GO

CREATE DATABASE [CommonFoundation]
GO

IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [CommonFoundation].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO

ALTER DATABASE [CommonFoundation] SET ANSI_NULL_DEFAULT OFF 
GO

ALTER DATABASE [CommonFoundation] SET ANSI_NULLS OFF 
GO

ALTER DATABASE [CommonFoundation] SET ANSI_PADDING OFF 
GO

ALTER DATABASE [CommonFoundation] SET ANSI_WARNINGS OFF 
GO

ALTER DATABASE [CommonFoundation] SET ARITHABORT OFF 
GO

ALTER DATABASE [CommonFoundation] SET AUTO_CLOSE OFF 
GO

ALTER DATABASE [CommonFoundation] SET AUTO_SHRINK OFF 
GO

ALTER DATABASE [CommonFoundation] SET AUTO_UPDATE_STATISTICS ON 
GO

ALTER DATABASE [CommonFoundation] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO

ALTER DATABASE [CommonFoundation] SET CURSOR_DEFAULT  GLOBAL 
GO

ALTER DATABASE [CommonFoundation] SET CONCAT_NULL_YIELDS_NULL OFF 
GO

ALTER DATABASE [CommonFoundation] SET NUMERIC_ROUNDABORT OFF 
GO

ALTER DATABASE [CommonFoundation] SET QUOTED_IDENTIFIER OFF 
GO

ALTER DATABASE [CommonFoundation] SET RECURSIVE_TRIGGERS OFF 
GO

ALTER DATABASE [CommonFoundation] SET  DISABLE_BROKER 
GO

ALTER DATABASE [CommonFoundation] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO

ALTER DATABASE [CommonFoundation] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO

ALTER DATABASE [CommonFoundation] SET TRUSTWORTHY OFF 
GO

ALTER DATABASE [CommonFoundation] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO

ALTER DATABASE [CommonFoundation] SET PARAMETERIZATION SIMPLE 
GO

ALTER DATABASE [CommonFoundation] SET READ_COMMITTED_SNAPSHOT OFF 
GO

ALTER DATABASE [CommonFoundation] SET HONOR_BROKER_PRIORITY OFF 
GO

ALTER DATABASE [CommonFoundation] SET RECOVERY SIMPLE 
GO

ALTER DATABASE [CommonFoundation] SET  MULTI_USER 
GO

ALTER DATABASE [CommonFoundation] SET PAGE_VERIFY CHECKSUM  
GO

ALTER DATABASE [CommonFoundation] SET DB_CHAINING OFF 
GO

ALTER DATABASE [CommonFoundation] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO

ALTER DATABASE [CommonFoundation] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO

ALTER DATABASE [CommonFoundation] SET DELAYED_DURABILITY = DISABLED 
GO

ALTER DATABASE [CommonFoundation] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO

ALTER DATABASE [CommonFoundation] SET QUERY_STORE = OFF
GO

ALTER DATABASE [CommonFoundation] SET  READ_WRITE 
GO

USE [CommonFoundation]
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [Applications] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_Applications] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [Roles] (
        [Id] int NOT NULL IDENTITY,
        [RoleDescription] nvarchar(50) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonCountries] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(50) NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonCountries] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonInactivationReasons] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        [Code] nvarchar(50) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonInactivationReasons] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonMachineFamilies] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(50) NULL,
        [Name] nvarchar(50) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonMachineFamilies] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonOrganizationType] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(50) NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonOrganizationType] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonPeripheralsTypes] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(50) NULL,
        [Name] nvarchar(50) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonPeripheralsTypes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonServicePointGroups] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(50) NULL,
        [Name] nvarchar(50) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonServicePointGroups] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonUserGroups] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        [Description] nvarchar(500) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonUserGroups] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonUserTypes] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonUserTypes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [Modules] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NULL,
        [ApplicationId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_Modules] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Modules_Applications_ApplicationId] FOREIGN KEY ([ApplicationId]) REFERENCES [Applications] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonGeographicalDepts] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NOT NULL,
        [NameLatin] varchar(50) NOT NULL,
        [CountryId] int NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonGeographicalDepts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblGeographicalDepts_tblCountries] FOREIGN KEY ([CountryId]) REFERENCES [tblCommonCountries] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonMachineModels] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        [Code] nvarchar(50) NULL,
        [MachineFamilyId] int NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonMachineModels] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblMachineModel_tblMachineFamily] FOREIGN KEY ([MachineFamilyId]) REFERENCES [tblCommonMachineFamilies] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonOrganizations] (
        [Id] int NOT NULL IDENTITY,
        [OrganizationTypeId] int NOT NULL,
        [Name] nvarchar(50) NOT NULL,
        [AddressId] int NOT NULL,
        [Phone] nvarchar(50) NULL,
        [Email] nvarchar(50) NULL,
        [Fax] nvarchar(50) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonOrganizations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblOrganizations_tblOrganizationType] FOREIGN KEY ([OrganizationTypeId]) REFERENCES [tblCommonOrganizationType] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonPeripherals] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [PeripheralTypeId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonPeripherals] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblPeripherals_tblPeripheralsTypes] FOREIGN KEY ([PeripheralTypeId]) REFERENCES [tblCommonPeripheralsTypes] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonUserGroupServicePointGroups] (
        [Id] int NOT NULL IDENTITY,
        [UserGroupId] int NOT NULL,
        [ServicePointGroupId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonUserGroupServicePointGroups] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonUserGroupServicePointGroups_tblCommonServicePointGroups_ServicePointGroupId] FOREIGN KEY ([ServicePointGroupId]) REFERENCES [tblCommonServicePointGroups] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonUserGroupServicePointGroups_tblCommonUserGroups_UserGroupId] FOREIGN KEY ([UserGroupId]) REFERENCES [tblCommonUserGroups] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [Screens] (
        [Id] int NOT NULL IDENTITY,
        [ScreenName] nvarchar(50) NOT NULL,
        [ModuleId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_Screens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Screens_Modules_ModuleId] FOREIGN KEY ([ModuleId]) REFERENCES [Modules] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonCounties] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NOT NULL,
        [NameLatin] varchar(50) NOT NULL,
        [GeographicalDeptId] int NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonCounties] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCounties_tblGeographicalDepts] FOREIGN KEY ([GeographicalDeptId]) REFERENCES [tblCommonGeographicalDepts] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonMachineConfigurations] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        [Code] nvarchar(50) NULL,
        [MachineModelId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonMachineConfigurations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonMachineConfigurations_tblCommonMachineModels_MachineModelId] FOREIGN KEY ([MachineModelId]) REFERENCES [tblCommonMachineModels] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonMachineModelImages] (
        [Id] int NOT NULL IDENTITY,
        [MachineModelId] int NOT NULL,
        [FilePath] nvarchar(256) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonMachineModelImages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonMachineModelImages_tblCommonMachineModels] FOREIGN KEY ([MachineModelId]) REFERENCES [tblCommonMachineModels] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonHolidayProfiles] (
        [Id] int NOT NULL IDENTITY,
        [OrganizationId] int NULL,
        [Name] nvarchar(50) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonHolidayProfiles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonHolidayProfiles_tblCommonOrganizations] FOREIGN KEY ([OrganizationId]) REFERENCES [tblCommonOrganizations] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonUsers] (
        [Id] int NOT NULL IDENTITY,
        [UserName] nvarchar(50) NULL,
        [Email] nvarchar(256) NULL,
        [UserTypeId] int NULL,
        [OrganizationId] int NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonUsers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblUsers_tblOrganizations] FOREIGN KEY ([OrganizationId]) REFERENCES [tblCommonOrganizations] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblUsers_tblUserType] FOREIGN KEY ([UserTypeId]) REFERENCES [tblCommonUserTypes] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonWorkingSchedules] (
        [Id] int NOT NULL IDENTITY,
        [OrganizationId] int NULL,
        [Name] nvarchar(50) NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonWorkingSchedules] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonWorkingSchedules_tblCommonOrganizations] FOREIGN KEY ([OrganizationId]) REFERENCES [tblCommonOrganizations] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonMachineModelPeripherals] (
        [Id] int NOT NULL IDENTITY,
        [MachineModelId] int NOT NULL,
        [PeripheralId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonMachineModelPeripherals] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonMachineModelPeripherals_tblCommonMachineModels] FOREIGN KEY ([MachineModelId]) REFERENCES [tblCommonMachineModels] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblCommonMachineModelPeripherals_tblCommonPeripherals] FOREIGN KEY ([PeripheralId]) REFERENCES [tblCommonPeripherals] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [RoleScreen] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ScreenId] int NOT NULL,
        [Privilege] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_RoleScreen] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleScreen_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RoleScreen_Screens_ScreenId] FOREIGN KEY ([ScreenId]) REFERENCES [Screens] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [ScreenColumns] (
        [Id] int NOT NULL IDENTITY,
        [ScreenId] int NOT NULL,
        [ColumnName] nvarchar(50) NULL,
        [DefaultOrder] int NOT NULL,
        [DefaultVisibility] bit NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_ScreenColumns] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ScreenColumns_Screens_ScreenId] FOREIGN KEY ([ScreenId]) REFERENCES [Screens] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [ScreenElements] (
        [Id] int NOT NULL IDENTITY,
        [ScreenElementName] nvarchar(50) NOT NULL,
        [ScreenId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_ScreenElements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ScreenElements_Screens_ScreenId] FOREIGN KEY ([ScreenId]) REFERENCES [Screens] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonCities] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NOT NULL,
        [NameLatin] nvarchar(50) NOT NULL,
        [CountyId] int NULL,
        [CountryId] int NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonCities] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCities_tblCounties] FOREIGN KEY ([CountyId]) REFERENCES [tblCommonCounties] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblCommonCities_tblCommonCountries_CountryId] FOREIGN KEY ([CountryId]) REFERENCES [tblCommonCountries] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonMachineConfigurationPeripherals] (
        [Id] int NOT NULL IDENTITY,
        [PeripheralId] int NOT NULL,
        [MachineConfigurationId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonMachineConfigurationPeripherals] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonMachineConfigurationPeripherals_tblCommonMachineConfigurations_MachineConfigurationId] FOREIGN KEY ([MachineConfigurationId]) REFERENCES [tblCommonMachineConfigurations] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonMachineConfigurationPeripherals_tblCommonPeripherals_PeripheralId] FOREIGN KEY ([PeripheralId]) REFERENCES [tblCommonPeripherals] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonMachines] (
        [Id] int NOT NULL IDENTITY,
        [MachineConfigurationId] int NULL,
        [Name] nvarchar(50) NOT NULL,
        [Code] nvarchar(50) NULL,
        [SerialNumber] nvarchar(50) NULL,
        [ProductionDate] bigint NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonMachines] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonMachines_tblCommonMachineConfigurations_MachineConfigurationId] FOREIGN KEY ([MachineConfigurationId]) REFERENCES [tblCommonMachineConfigurations] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonMachineConfigurationImages] (
        [Id] int NOT NULL IDENTITY,
        [MachineModelImageId] int NOT NULL,
        [MachineConfigurationId] int NOT NULL,
        [FilePath] nvarchar(256) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonMachineConfigurationImages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonMachineConfigurationImages_tblCommonMachineConfigurations_MachineConfigurationId] FOREIGN KEY ([MachineConfigurationId]) REFERENCES [tblCommonMachineConfigurations] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonMachineConfigurationImages_tblCommonMachineModelImages_MachineModelImageId] FOREIGN KEY ([MachineModelImageId]) REFERENCES [tblCommonMachineModelImages] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonHolidayProfilesDetail] (
        [Id] int NOT NULL IDENTITY,
        [HolidayProfileId] int NOT NULL,
        [Name] nvarchar(50) NULL,
        [Date] bigint NOT NULL,
        [ToDate] bigint NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonHolidayProfilesDetail] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonHolidayProfilesDetail_tblCommonHolidayProfiles_HolidayProfileId] FOREIGN KEY ([HolidayProfileId]) REFERENCES [tblCommonHolidayProfiles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [UserId] int NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUsers_tblCommonUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [tblCommonUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [ColumnPreferences] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [ScreenId] int NOT NULL,
        [ColumnName] nvarchar(50) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_ColumnPreferences] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ColumnPreferences_Screens_ScreenId] FOREIGN KEY ([ScreenId]) REFERENCES [Screens] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ColumnPreferences_tblCommonUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [tblCommonUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonUserGroupUsers] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [UserGroupId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonUserGroupUsers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonUserGroupUsers_tblCommonUserGroups_UserGroupId] FOREIGN KEY ([UserGroupId]) REFERENCES [tblCommonUserGroups] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonUserGroupUsers_tblCommonUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [tblCommonUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [UserPreferences] (
        [UserId] int NOT NULL,
        [Locale] nvarchar(50) NULL,
        CONSTRAINT [PK_UserPreferences] PRIMARY KEY ([UserId]),
        CONSTRAINT [FK_UserPreferences_tblCommonUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [tblCommonUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [UserRoles] (
        [UserId] int NOT NULL,
        [RoleId] int NOT NULL,
        [Id] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRoles_tblCommonUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [tblCommonUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [UserScreenPreferences] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [ScreenId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_UserScreenPreferences] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserScreenPreferences_Screens_ScreenId] FOREIGN KEY ([ScreenId]) REFERENCES [Screens] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserScreenPreferences_tblCommonUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [tblCommonUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonWorkingSchedulesDetail] (
        [Id] int NOT NULL IDENTITY,
        [WorkingScheduleId] int NOT NULL,
        [DayInWeek] int NOT NULL,
        [ScheduleType] int NOT NULL,
        [StartTime] nvarchar(10) NOT NULL,
        [EndTime] nvarchar(10) NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonWorkingSchedulesDetail] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonWorkingSchedulesDetail_tblCommonWorkingSchedules_WorkingScheduleId] FOREIGN KEY ([WorkingScheduleId]) REFERENCES [tblCommonWorkingSchedules] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [RoleScreenColumns] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ScreenColumnId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_RoleScreenColumns] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleScreenColumns_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RoleScreenColumns_ScreenColumns_ScreenColumnId] FOREIGN KEY ([ScreenColumnId]) REFERENCES [ScreenColumns] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [RoleScreenElement] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ScreenElementId] int NOT NULL,
        [Privilege] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_RoleScreenElement] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleScreenElement_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RoleScreenElement_ScreenElements_ScreenElementId] FOREIGN KEY ([ScreenElementId]) REFERENCES [ScreenElements] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonAddresses] (
        [Id] int NOT NULL IDENTITY,
        [StreetName] nvarchar(50) NULL,
        [StreetNumber] nvarchar(50) NULL,
        [PostCode] nvarchar(50) NULL,
        [AreaId] int NULL,
        [CityId] int NULL,
        [Longitude] decimal(12,6) NULL,
        [Latitude] decimal(12,6) NULL,
        [StateProvinceRegion] nvarchar(50) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonAddresses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblAddresses_tblCities] FOREIGN KEY ([CityId]) REFERENCES [tblCommonCities] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonMachineConfigurationHistory] (
        [Id] int NOT NULL IDENTITY,
        [MachineId] int NOT NULL,
        [MachineConfigurationId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonMachineConfigurationHistory] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonMachineConfigurationHistory_tblCommonMachineConfigurations_MachineConfigurationId] FOREIGN KEY ([MachineConfigurationId]) REFERENCES [tblCommonMachineConfigurations] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonMachineConfigurationHistory_tblCommonMachines_MachineId] FOREIGN KEY ([MachineId]) REFERENCES [tblCommonMachines] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonMachineImages] (
        [Id] int NOT NULL IDENTITY,
        [MachineModelImageId] int NOT NULL,
        [MachineId] int NOT NULL,
        [FilePath] nvarchar(256) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonMachineImages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonMachineImages_tblCommonMachineModelImages_MachineModelImageId] FOREIGN KEY ([MachineModelImageId]) REFERENCES [tblCommonMachineModelImages] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonMachineImages_tblCommonMachines_MachineId] FOREIGN KEY ([MachineId]) REFERENCES [tblCommonMachines] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonLocations] (
        [Id] int NOT NULL IDENTITY,
        [OrganizationId] int NULL,
        [AddressId] int NULL,
        [HolidayProfileId] int NULL,
        [WorkingScheduleId] int NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonLocations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonLocations_tblCommonHolidayProfiles_HolidayProfileId] FOREIGN KEY ([HolidayProfileId]) REFERENCES [tblCommonHolidayProfiles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblCommonLocations_tblCommonWorkingSchedules_WorkingScheduleId] FOREIGN KEY ([WorkingScheduleId]) REFERENCES [tblCommonWorkingSchedules] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblLocation_tblOrganizations] FOREIGN KEY ([OrganizationId]) REFERENCES [tblCommonOrganizations] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblLocations_tblAddresses] FOREIGN KEY ([AddressId]) REFERENCES [tblCommonAddresses] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonServicePoints] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(50) NULL,
        [Name] nvarchar(50) NULL,
        [LocationId] int NOT NULL,
        [WorkingScheduleId] int NOT NULL,
        [HolidayProfileId] int NOT NULL,
        [MachineId] int NOT NULL,
        [ActivationDate] bigint NOT NULL,
        [InactivationDate] bigint NULL,
        [InactivationReasonId] int NULL,
        [IPAddress] nvarchar(50) NULL,
        [ComputerName] nvarchar(50) NULL,
        [IsIPAddressSelected] bit NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonServicePoints] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonServicePoints_tblCommonHolidayProfiles_HolidayProfileId] FOREIGN KEY ([HolidayProfileId]) REFERENCES [tblCommonHolidayProfiles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonServicePoints_tblCommonInactivationReasons_InactivationReasonId] FOREIGN KEY ([InactivationReasonId]) REFERENCES [tblCommonInactivationReasons] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tblCommonServicePoints_tblCommonLocations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [tblCommonLocations] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonServicePoints_tblCommonMachines_MachineId] FOREIGN KEY ([MachineId]) REFERENCES [tblCommonMachines] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonServicePoints_tblCommonWorkingSchedules_WorkingScheduleId] FOREIGN KEY ([WorkingScheduleId]) REFERENCES [tblCommonWorkingSchedules] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonServicePointGroupSPs] (
        [Id] int NOT NULL IDENTITY,
        [ServicePointGroupId] int NOT NULL,
        [ServicePointId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonServicePointGroupSPs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonServicePointGroupSPs_tblCommonServicePointGroups_ServicePointGroupId] FOREIGN KEY ([ServicePointGroupId]) REFERENCES [tblCommonServicePointGroups] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_tblCommonServicePointGroupSPs_tblCommonServicePoints_ServicePointId] FOREIGN KEY ([ServicePointId]) REFERENCES [tblCommonServicePoints] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE TABLE [tblCommonServicePointMachineHistory] (
        [Id] int NOT NULL IDENTITY,
        [MachineId] int NOT NULL,
        [ServicePointId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonServicePointMachineHistory] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonServicePointMachineHistory_tblCommonMachines_MachineId] FOREIGN KEY ([MachineId]) REFERENCES [tblCommonMachines] ([Id]),
        CONSTRAINT [FK_tblCommonServicePointMachineHistory_tblCommonServicePoints_ServicePointId] FOREIGN KEY ([ServicePointId]) REFERENCES [tblCommonServicePoints] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_AspNetUsers_UserId] ON [AspNetUsers] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_ColumnPreferences_ScreenId] ON [ColumnPreferences] ([ScreenId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_ColumnPreferences_UserId] ON [ColumnPreferences] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_Modules_ApplicationId] ON [Modules] ([ApplicationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_RoleScreen_RoleId] ON [RoleScreen] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_RoleScreen_ScreenId] ON [RoleScreen] ([ScreenId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_RoleScreenColumns_RoleId] ON [RoleScreenColumns] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_RoleScreenColumns_ScreenColumnId] ON [RoleScreenColumns] ([ScreenColumnId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_RoleScreenElement_RoleId] ON [RoleScreenElement] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_RoleScreenElement_ScreenElementId] ON [RoleScreenElement] ([ScreenElementId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_ScreenColumns_ScreenId] ON [ScreenColumns] ([ScreenId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_ScreenElements_ScreenId] ON [ScreenElements] ([ScreenId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_Screens_ModuleId] ON [Screens] ([ModuleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonAddresses_CityId] ON [tblCommonAddresses] ([CityId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonCities_CountryId] ON [tblCommonCities] ([CountryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonCities_CountyId] ON [tblCommonCities] ([CountyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonCounties_GeographicalDeptId] ON [tblCommonCounties] ([GeographicalDeptId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonGeographicalDepts_CountryId] ON [tblCommonGeographicalDepts] ([CountryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE UNIQUE INDEX [IX_tblCommonHolidayProfiles_Name] ON [tblCommonHolidayProfiles] ([Name]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonHolidayProfiles_OrganizationId] ON [tblCommonHolidayProfiles] ([OrganizationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonHolidayProfilesDetail_HolidayProfileId] ON [tblCommonHolidayProfilesDetail] ([HolidayProfileId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonLocations_AddressId] ON [tblCommonLocations] ([AddressId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonLocations_HolidayProfileId] ON [tblCommonLocations] ([HolidayProfileId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonLocations_OrganizationId] ON [tblCommonLocations] ([OrganizationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonLocations_WorkingScheduleId] ON [tblCommonLocations] ([WorkingScheduleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonMachineConfigurationHistory_MachineConfigurationId] ON [tblCommonMachineConfigurationHistory] ([MachineConfigurationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonMachineConfigurationHistory_MachineId] ON [tblCommonMachineConfigurationHistory] ([MachineId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonMachineConfigurationImages_MachineConfigurationId] ON [tblCommonMachineConfigurationImages] ([MachineConfigurationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonMachineConfigurationImages_MachineModelImageId] ON [tblCommonMachineConfigurationImages] ([MachineModelImageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonMachineConfigurationPeripherals_MachineConfigurationId] ON [tblCommonMachineConfigurationPeripherals] ([MachineConfigurationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonMachineConfigurationPeripherals_PeripheralId] ON [tblCommonMachineConfigurationPeripherals] ([PeripheralId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonMachineConfigurations_MachineModelId] ON [tblCommonMachineConfigurations] ([MachineModelId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonMachineImages_MachineId] ON [tblCommonMachineImages] ([MachineId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonMachineImages_MachineModelImageId] ON [tblCommonMachineImages] ([MachineModelImageId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonMachineModelImages_MachineModelId] ON [tblCommonMachineModelImages] ([MachineModelId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE UNIQUE INDEX [IX_tblCommonMachineModelPeripherals] ON [tblCommonMachineModelPeripherals] ([MachineModelId], [PeripheralId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonMachineModelPeripherals_PeripheralId] ON [tblCommonMachineModelPeripherals] ([PeripheralId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonMachineModels_MachineFamilyId] ON [tblCommonMachineModels] ([MachineFamilyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonMachines_MachineConfigurationId] ON [tblCommonMachines] ([MachineConfigurationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonOrganizations_OrganizationTypeId] ON [tblCommonOrganizations] ([OrganizationTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonPeripherals_PeripheralTypeId] ON [tblCommonPeripherals] ([PeripheralTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonServicePointGroupSPs_ServicePointGroupId] ON [tblCommonServicePointGroupSPs] ([ServicePointGroupId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonServicePointGroupSPs_ServicePointId] ON [tblCommonServicePointGroupSPs] ([ServicePointId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonServicePointMachineHistory_MachineId] ON [tblCommonServicePointMachineHistory] ([MachineId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonServicePointMachineHistory_ServicePointId] ON [tblCommonServicePointMachineHistory] ([ServicePointId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonServicePoints_HolidayProfileId] ON [tblCommonServicePoints] ([HolidayProfileId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonServicePoints_InactivationReasonId] ON [tblCommonServicePoints] ([InactivationReasonId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonServicePoints_LocationId] ON [tblCommonServicePoints] ([LocationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonServicePoints_MachineId] ON [tblCommonServicePoints] ([MachineId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonServicePoints_WorkingScheduleId] ON [tblCommonServicePoints] ([WorkingScheduleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonUserGroupServicePointGroups_ServicePointGroupId] ON [tblCommonUserGroupServicePointGroups] ([ServicePointGroupId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonUserGroupServicePointGroups_UserGroupId] ON [tblCommonUserGroupServicePointGroups] ([UserGroupId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonUserGroupUsers_UserGroupId] ON [tblCommonUserGroupUsers] ([UserGroupId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonUserGroupUsers_UserId] ON [tblCommonUserGroupUsers] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonUsers_OrganizationId] ON [tblCommonUsers] ([OrganizationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_tblCommonUsers_UserName] ON [tblCommonUsers] ([UserName]) WHERE [UserName] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonUsers_UserTypeId] ON [tblCommonUsers] ([UserTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE UNIQUE INDEX [IX_tblCommonWorkingSchedules_Name] ON [tblCommonWorkingSchedules] ([Name]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonWorkingSchedules_OrganizationId] ON [tblCommonWorkingSchedules] ([OrganizationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_tblCommonWorkingSchedulesDetail_WorkingScheduleId] ON [tblCommonWorkingSchedulesDetail] ([WorkingScheduleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_UserScreenPreferences_ScreenId] ON [UserScreenPreferences] ([ScreenId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    CREATE INDEX [IX_UserScreenPreferences_UserId] ON [UserScreenPreferences] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182452_InitialMigration')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20211125182452_InitialMigration', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN


    --Database
    USE [CommonFoundation]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --Applications
    SET IDENTITY_INSERT [dbo].[Applications] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[Applications] ([Id], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'common_foundation', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[Applications] ([Id], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, N'transaction_server', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    SET IDENTITY_INSERT [dbo].[Applications] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --Modules
    SET IDENTITY_INSERT [dbo].[Modules] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[Modules] ([Id], [Name], [ApplicationId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'common_foundation', 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[Modules] ([Id], [Name], [ApplicationId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, N'suspect_transactions', 2, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    SET IDENTITY_INSERT [dbo].[Modules] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --Screens
    SET IDENTITY_INSERT [dbo].[Screens] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (2, N''users'', 1, 0, 1612166858, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (3, N''role'', 1, 0, 1612166877, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (5, N''user_groups'', 1, 0, 1612166987, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (6, N''organizations'', 1, 0, 1612167013, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (7, N''peripherals'', 1, 1612169191, 1612169191, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (8, N''peripherals_types'', 1, 1612169191, 1612169191, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (9, N''machine_families'', 1, 1612169191, 1612169191, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (10, N''machine_models'', 1, 1612169191, 1612169191, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (11, N''machines'', 1, 1612169191, 1612169191, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (12, N''holiday_profiles'', 1, 1612169191, 1612169191, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (13, N''working_schedules'', 1, 1612169191, 1612169191, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (14, N''organization_types'', 1, 1612169191, 1612169191, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (15, N''user_types'', 1, 1612169191, 1612169191, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (16, N''audit'', 1, 1612169191, 1612169191, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (17, N''machine_configuration'', 1, 0, 0, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (18, N''locations'', 1, 0, 0, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (19, N''service_point_groups'', 1, 0, 0, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (20, N''service_points'', 1, 0, 0, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES (21, N''suspect_transactions'', 1, 0, 0, 2)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    SET IDENTITY_INSERT [dbo].[Screens] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --User Types
    SET IDENTITY_INSERT [dbo].[tblCommonUserTypes] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonUserTypes] ([Id], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'Web App', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonUserTypes] ([Id], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, N'Kiosk', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonUserTypes] ([Id], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (3, N'Notification recipients', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblCommonUserTypes] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --Unixfor Addresse
    SET IDENTITY_INSERT [dbo].[tblCommonAddresses] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonAddresses] ([Id], [StreetName], [StreetNumber], [PostCode], [AreaId], [CityId], [Longitude], [Latitude], [IsActive], [CreatedAt], [UpdatedAt], [StateProvinceRegion]) VALUES (1, N'Κυθήρων ', N'12', N'18876', NULL, NULL, NULL, NULL, 1, 0, 0, NULL)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblCommonAddresses] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --Organization Types
    SET IDENTITY_INSERT [dbo].[tblCommonOrganizationType] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'Unixfor', N'Unixfor', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, N'Location Owner', N'Location Owner', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (3, N'Solution Provider', N'Solution Provider', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (4, N'Field Service Provider', N'Field Service Provider', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (5, N'Help Desk & Monitoring', N'Help Desk & Monitoring', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (6, N'Cash Management', N'Cash Management', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (7, N'Kiosk Manufacturer', N'Kiosk Manufacturer', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonOrganizationType] ([Id], [Code], [Name], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (8, N'3rd Party Provider', N'3rd Party Provider', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblCommonOrganizationType] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --Unixfor Organization
    SET IDENTITY_INSERT [dbo].[tblCommonOrganizations] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonOrganizations] ([Id], [OrganizationTypeId], [Name], [AddressId], [Phone], [Email], [Fax], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, 1, N'Unixfor', 1, N'2109987500', N'unixfor@unixfor.gr', N'78787', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblCommonOrganizations] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --Admin User
    SET IDENTITY_INSERT [dbo].[tblCommonUsers] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonUsers] ([Id], [UserName], [UserTypeId], [OrganizationId], [IsActive], [CreatedAt], [UpdatedAt], [Email]) VALUES (1, N'admin', 1, 1, 1, 0, 0, N'cfadmin@mailinator.com')
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblCommonUsers] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --AspNet User
    INSERT [dbo].[AspNetUsers] ([Id], [UserId], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount]) VALUES (N'738bca4c-78c8-4d90-9308-cacff9b48490', 1, N'admin', N'ADMIN', N'cfadmin@mailinator.com', N'CFADMIN@MAILINATOR.COM', 1, N'AQAAAAEAACcQAAAAENhD7/MWLbVJp2jKyCd/4nz9xJAq0V0w4L5zRVN4KIOt8N9F+fa6UqbGL/gu+7Dvow==', N'Z4NCVHASAKZ3YQX2C4TADF2TCX6DV4BI', N'5d4a900f-680b-49e0-bf41-b26a674c649c', NULL, 0, 0, NULL, 1, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --Roles
    SET IDENTITY_INSERT [dbo].[Roles] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[Roles] ([Id], [RoleDescription], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'Administrator', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    SET IDENTITY_INSERT [dbo].[Roles] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --Assign admin role to admin
    INSERT [dbo].[UserRoles] ([UserId], [RoleId], [Id], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, 1, 0, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --Assign screens with admin privilege to admin role
    SET IDENTITY_INSERT [dbo].[RoleScreen] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, 1, 2, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, 1, 3, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (3, 1, 5, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (4, 1, 6, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (5, 1, 7, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (6, 1, 8, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (7, 1, 9, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (8, 1, 10, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (9, 1, 11, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (10, 1, 12, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (11, 1, 13, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (12, 1, 14, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (13, 1, 15, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (14, 1, 16, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (15, 1, 17, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (16, 1, 18, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (17, 1, 19, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (18, 1, 20, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[RoleScreen] ([Id], [RoleId], [ScreenId], [Privilege], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (19, 1, 21, 1, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    SET IDENTITY_INSERT [dbo].[RoleScreen] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --Seed screen elements

    SET IDENTITY_INSERT [dbo].[ScreenElements] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (31, N'grid', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (32, N'grid_edit', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (33, N'grid_delete', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (34, N'grid_export_pdf', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (35, N'grid_export_excel', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (36, N'btn_add', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (37, N'btn_filter', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (38, N'btn_submit', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (39, N'dropdown_edit', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (40, N'btn_resend_email', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (41, N'field_userName', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (42, N'field_email', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (43, N'field_userGroupId', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (44, N'field_userTypeId', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (45, N'field_organizationId', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (46, N'field_isActive', 2, 1, 1612275836, 1612275836)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (47, N'grid', 3, 1, 1612275924, 1612275924)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (48, N'grid_edit', 3, 1, 1612275924, 1612275924)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (49, N'grid_delete', 3, 1, 1612275924, 1612275924)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (50, N'grid_export_pdf', 3, 1, 1612275924, 1612275924)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (51, N'grid_export_excel', 3, 1, 1612275924, 1612275924)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (52, N'btn_add', 3, 1, 1612275924, 1612275924)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (53, N'btn_filter', 3, 1, 1612275924, 1612275924)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (54, N'btn_submit', 3, 1, 1612275924, 1612275924)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (57, N'field_roleDescription', 3, 1, 1612275924, 1612275924)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (58, N'field_isActive', 3, 1, 1612275924, 1612275924)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (70, N'grid', 5, 1, 1612276026, 1612276026)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (71, N'grid_edit', 5, 1, 1612276026, 1612276026)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (72, N'grid_delete', 5, 1, 1612276026, 1612276026)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (73, N'grid_export_pdf', 5, 1, 1612276026, 1612276026)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (74, N'grid_export_excel', 5, 1, 1612276026, 1612276026)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (75, N'btn_add', 5, 1, 1612276026, 1612276026)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (76, N'btn_filter', 5, 1, 1612276026, 1612276026)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (77, N'btn_submit', 5, 1, 1612276026, 1612276026)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (79, N'field_name', 5, 1, 1612276026, 1612276026)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (81, N'field_isActive', 5, 1, 1612276026, 1612276026)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (82, N'grid', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (84, N'field_isActive', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (85, N'field_fax', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (86, N'field_email', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (87, N'field_phone', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (89, N'field_name', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (90, N'field_organizationTypeId', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (93, N'btn_submit', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (94, N'btn_filter', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (95, N'btn_add', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (96, N'grid_export_excel', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (97, N'grid_export_pdf', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (98, N'grid_delete', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (99, N'grid_edit', 6, 1, 1612276073, 1612276073)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (102, N'grid', 7, 1, 1612276121, 1612276121)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (103, N'grid_edit', 7, 1, 1612276121, 1612276121)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (104, N'grid_delete', 7, 1, 1612276121, 1612276121)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (105, N'grid_export_pdf', 7, 1, 1612276121, 1612276121)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (106, N'grid_export_excel', 7, 1, 1612276121, 1612276121)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (107, N'btn_add', 7, 1, 1612276121, 1612276121)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (108, N'btn_filter', 7, 1, 1612276121, 1612276121)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (109, N'btn_submit', 7, 1, 1612276121, 1612276121)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (110, N'field_name', 7, 1, 1612276121, 1612276121)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (111, N'field_code', 7, 1, 1612276121, 1612276121)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (112, N'field_peripheralTypeId', 7, 1, 1612276121, 1612276121)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (113, N'field_isActive', 7, 1, 1612276121, 1612276121)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (126, N'grid', 8, 1, 1612276226, 1612276226)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (127, N'grid_edit', 8, 1, 1612276226, 1612276226)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (128, N'grid_delete', 8, 1, 1612276226, 1612276226)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (129, N'grid_export_pdf', 8, 1, 1612276226, 1612276226)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (130, N'grid_export_excel', 8, 1, 1612276226, 1612276226)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (131, N'btn_add', 8, 1, 1612276226, 1612276226)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (132, N'btn_filter', 8, 1, 1612276226, 1612276226)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (133, N'btn_submit', 8, 1, 1612276226, 1612276226)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (134, N'field_name', 8, 1, 1612276226, 1612276226)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (135, N'field_code', 8, 1, 1612276226, 1612276226)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (136, N'field_isActive', 8, 1, 1612276226, 1612276226)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (137, N'grid', 9, 1, 1612276266, 1612276266)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (138, N'grid_edit', 9, 1, 1612276266, 1612276266)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (139, N'grid_delete', 9, 1, 1612276266, 1612276266)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (140, N'grid_export_pdf', 9, 1, 1612276266, 1612276266)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (141, N'grid_export_excel', 9, 1, 1612276266, 1612276266)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (142, N'btn_add', 9, 1, 1612276266, 1612276266)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (143, N'btn_filter', 9, 1, 1612276266, 1612276266)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (144, N'btn_submit', 9, 1, 1612276266, 1612276266)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (145, N'field_name', 9, 1, 1612276266, 1612276266)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (146, N'field_code', 9, 1, 1612276266, 1612276266)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (147, N'field_isActive', 9, 1, 1612276266, 1612276266)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (148, N'grid', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (149, N'btn_deleteImage', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (150, N'field_isActive', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (151, N'field_machineFamilyId', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (152, N'field_code', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (153, N'field_name', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (156, N'btn_addPeripheral', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (158, N'btn_submit', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (159, N'btn_filter', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (160, N'btn_add', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (161, N'grid_export_excel', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (162, N'grid_export_pdf', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (163, N'grid_delete', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (164, N'grid_edit', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (165, N'btn_uploadImage', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (166, N'btn_deletePeripheral', 10, 1, 1612276304, 1612276304)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (167, N'grid', 11, 1, 1612276342, 1612276342)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (174, N'field_productionDate', 11, 1, 1612276342, 1612276342)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (176, N'field_isActive', 11, 1, 1612276342, 1612276342)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (177, N'field_serialNumber', 11, 1, 1612276342, 1612276342)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (178, N'field_code', 11, 1, 1612276342, 1612276342)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (179, N'field_name', 11, 1, 1612276342, 1612276342)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (186, N'btn_submit', 11, 1, 1612276342, 1612276342)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (187, N'btn_filter', 11, 1, 1612276342, 1612276342)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (188, N'btn_add', 11, 1, 1612276342, 1612276342)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (189, N'grid_export_excel', 11, 1, 1612276342, 1612276342)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (190, N'grid_export_pdf', 11, 1, 1612276342, 1612276342)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (191, N'grid_delete', 11, 1, 1612276342, 1612276342)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (192, N'grid_edit', 11, 1, 1612276342, 1612276342)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (195, N'grid', 12, 1, 1612276384, 1612276384)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (196, N'grid_edit', 12, 1, 1612276384, 1612276384)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (197, N'grid_delete', 12, 1, 1612276384, 1612276384)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (198, N'grid_export_pdf', 12, 1, 1612276384, 1612276384)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (199, N'grid_export_excel', 12, 1, 1612276384, 1612276384)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (200, N'btn_add', 12, 1, 1612276384, 1612276384)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (201, N'btn_filter', 12, 1, 1612276384, 1612276384)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (202, N'btn_submit', 12, 1, 1612276384, 1612276384)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (203, N'field_organizationId', 12, 1, 1612276384, 1612276384)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (204, N'field_name', 12, 1, 1612276384, 1612276384)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (205, N'field_description', 12, 1, 1612276384, 1612276384)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (207, N'field_isActive', 12, 1, 1612276384, 1612276384)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (208, N'grid', 13, 1, 1612276425, 1612276425)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (209, N'grid_edit', 13, 1, 1612276425, 1612276425)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (210, N'grid_delete', 13, 1, 1612276425, 1612276425)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (211, N'grid_export_pdf', 13, 1, 1612276425, 1612276425)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (212, N'grid_export_excel', 13, 1, 1612276425, 1612276425)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (213, N'btn_add', 13, 1, 1612276425, 1612276425)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (214, N'btn_filter', 13, 1, 1612276425, 1612276425)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (215, N'btn_submit', 13, 1, 1612276425, 1612276425)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (216, N'field_organizationId', 13, 1, 1612276425, 1612276425)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (217, N'field_name', 13, 1, 1612276425, 1612276425)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (218, N'field_code', 13, 1, 1612276425, 1612276425)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (222, N'field_isActive', 13, 1, 1612276425, 1612276425)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (223, N'grid', 14, 1, 1612276469, 1612276469)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (224, N'grid_export_pdf', 14, 1, 1612276469, 1612276469)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (225, N'grid_export_excel', 14, 1, 1612276469, 1612276469)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (226, N'btn_filter', 14, 1, 1612276469, 1612276469)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (227, N'grid', 15, 1, 1612276490, 1612276490)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (228, N'grid_export_pdf', 15, 1, 1612276490, 1612276490)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (229, N'grid_export_excel', 15, 1, 1612276490, 1612276490)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (230, N'btn_filter', 15, 1, 1612276490, 1612276490)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (231, N'grid', 16, 1, 1612276509, 1612276509)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (232, N'grid_export_pdf', 16, 1, 1612276509, 1612276509)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (233, N'grid_export_excel', 16, 1, 1612276509, 1612276509)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (234, N'btn_filter', 16, 1, 1612276509, 1612276509)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (237, N'field_roles', 2, 1, 1612349020, 1612349020)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (239, N'field_screen', 3, 1, 1612349676, 1612349676)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (240, N'btn_screen_element', 3, 1, 1612349676, 1612349676)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (241, N'btn_screen_submit', 3, 1, 1612349676, 1612349676)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (242, N'field_element', 3, 1, 1612349676, 1612349676)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (243, N'btn_element_submit', 3, 1, 1612349676, 1612349676)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (265, N'field_images', 10, 1, 1612356210, 1612356210)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (270, N'grid_machineModelPeripheral', 10, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (271, N'btn_machineModelImageDelete', 10, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (273, N'serviceGroupTab_grid', 5, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (274, N'usersTab_grid', 5, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (275, N'field_configuration', 11, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (276, N'grid_duplicate', 12, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (277, N'holidayProfileDetail_add', 12, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (278, N'holidayProfileDetail_delete', 12, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (279, N'grid_duplicate', 13, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (280, N'btn_add', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (281, N'btn_filter', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (282, N'btn_submit', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (283, N'field_name', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (284, N'field_code', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (285, N'field_isActive', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (286, N'field_machineModelId', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (287, N'grid', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (288, N'grid_delete', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (289, N'grid_edit', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (290, N'grid_export_excel', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (291, N'grid_export_pdf', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (292, N'machineConfigurationPeripherals_add', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (293, N'machineConfigurationPeripherals_delete', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (294, N'grid_machineConfigurationPeripherals', 17, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (295, N'btn_add', 18, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (296, N'btn_filter', 18, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (297, N'btn_submit', 18, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (298, N'field_isActive', 18, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (299, N'grid', 18, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (300, N'grid_delete', 18, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (301, N'grid_edit', 18, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (302, N'grid_export_excel', 18, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (303, N'grid_export_pdf', 18, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (304, N'field_organizationId', 18, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (305, N'field_holidayProfileId', 18, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (306, N'field_workingSchdeuleId', 18, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (307, N'btn_add', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (308, N'btn_filter', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (309, N'btn_submit', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (310, N'field_name', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (311, N'field_code', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (312, N'field_isActive', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (313, N'field_userGroupId', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (314, N'grid', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (315, N'grid_delete', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (316, N'grid_edit', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (317, N'grid_export_excel', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (318, N'grid_export_pdf', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (319, N'btn_deleteServicePoints', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (320, N'btn_addServicePoints', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (321, N'grid_servicePoints', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (322, N'btn_add', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (323, N'btn_filter', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (324, N'btn_submit', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (325, N'field_name', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (326, N'field_code', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (327, N'field_ipAddress', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (328, N'field_computerName', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (329, N'field_activationDate', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (330, N'field_locationId', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (331, N'field_workingScheduleId', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (332, N'field_inactivationDate', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (333, N'field_holidayProfileId', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (334, N'field_isActive', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (335, N'field_machineId', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (336, N'field_inactivationReasonId', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (337, N'grid', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (338, N'grid_delete', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (339, N'grid_edit', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (340, N'grid_export_excel', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (341, N'grid_export_pdf', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (342, N'btn_addServiceGroup', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (343, N'btn_deleteServiceGroup', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (344, N'grid_serviceGroup', 20, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (345, N'grid_detail', 12, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (346, N'btn_screen_column', 3, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (347, N'btn_screen_column_submit', 3, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (348, N'btn_deleteUserGroups', 2, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (349, N'btn_addUserGroups', 2, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (350, N'grid_userGroup', 2, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (351, N'btn_addUser', 5, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (352, N'btn_deleteUser', 5, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (353, N'btn_addServiceGroup', 5, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (354, N'btn_deleteServiceGroup', 5, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (355, N'btn_deleteUserGroups', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (356, N'btn_addUserGroups', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (357, N'grid_userGroup', 19, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenElements] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --Seed screen columns
    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (1, 2, N'userName', 1, 0, 0, 1, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (2, 2, N'userType_name', 1, 0, 0, 2, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (4, 2, N'organization_name', 1, 0, 0, 4, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (5, 2, N'email', 1, 0, 0, 5, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (6, 3, N'roleDescription', 1, 0, 0, 6, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (9, 5, N'name', 1, 0, 0, 9, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (11, 6, N'name', 1, 0, 0, 11, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (12, 6, N'phone', 1, 0, 0, 12, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (13, 6, N'email', 1, 0, 0, 13, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (14, 6, N'organizationType_name', 1, 0, 0, 14, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (15, 6, N'fax', 1, 0, 0, 15, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (16, 7, N'name', 1, 0, 0, 16, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (17, 7, N'code', 1, 0, 0, 17, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (18, 7, N'peripheralType_name', 1, 0, 0, 18, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (19, 8, N'name', 1, 0, 0, 19, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (20, 8, N'code', 1, 0, 0, 20, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (21, 9, N'name', 1, 0, 0, 21, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (22, 9, N'code', 1, 0, 0, 22, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (23, 10, N'name', 1, 0, 0, 23, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (24, 10, N'code', 1, 0, 0, 24, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (25, 10, N'machineFamily_name', 1, 0, 0, 25, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (26, 11, N'name', 1, 0, 0, 26, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (27, 11, N'code', 1, 0, 0, 27, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (28, 11, N'serialNumber', 1, 0, 0, 28, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (29, 11, N'productionDate', 1, 0, 0, 29, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (30, 11, N'machineConfiguration_name', 1, 0, 0, 30, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (31, 12, N'name', 1, 0, 0, 31, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (32, 12, N'description', 1, 0, 0, 32, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (33, 12, N'organization_name', 1, 0, 0, 33, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (34, 13, N'name', 1, 0, 0, 34, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (35, 13, N'code', 1, 0, 0, 35, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (36, 13, N'organization_name', 1, 0, 0, 36, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (37, 14, N'name', 1, 0, 0, 37, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (38, 14, N'code', 1, 0, 0, 38, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (39, 15, N'name', 1, 0, 0, 39, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (40, 16, N'auditUser', 1, 0, 0, 40, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (41, 16, N'tableName', 1, 0, 0, 41, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (42, 16, N'auditType', 1, 0, 0, 42, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (43, 16, N'auditDateTimeUtc', 1, 0, 0, 43, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (44, 16, N'oldValues', 1, 0, 0, 44, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (45, 16, N'newValues', 1, 0, 0, 45, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (46, 17, N'name', 1, 0, 0, 46, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (47, 17, N'code', 1, 0, 0, 47, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (48, 17, N'machineModel_name', 1, 0, 0, 48, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (49, 18, N'address_countryName', 1, 0, 0, 49, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (50, 18, N'address_cityName', 1, 0, 0, 50, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (51, 18, N'address_streetName', 1, 0, 0, 51, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (52, 18, N'address_streetNumber', 1, 0, 0, 52, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (53, 18, N'address_postCode', 1, 0, 0, 53, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (54, 18, N'organization_name', 1, 0, 1624886529, 54, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (55, 19, N'name', 1, 0, 0, 55, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (56, 19, N'code', 1, 0, 0, 56, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (58, 20, N'name', 1, 0, 0, 58, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (59, 20, N'code', 1, 0, 0, 59, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (60, 20, N'ipAddress', 1, 0, 0, 60, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (61, 20, N'computerName', 1, 0, 0, 61, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (62, 20, N'activationDate', 1, 0, 0, 62, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (63, 20, N'inactivationDate', 1, 0, 0, 63, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (64, 5, N'description', 1, 0, 0, 64, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (65, 21, N'branch', 1, 0, 0, 1, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (66, 21, N'apsNumber', 1, 0, 0, 1, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (67, 21, N'terminalName', 1, 0, 0, 1, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (68, 21, N'dateAndTime', 1, 0, 0, 1, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (69, 21, N'product', 1, 0, 0, 1, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (70, 21, N'amount', 1, 0, 0, 1, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (71, 21, N'phoneNumber', 1, 0, 0, 1, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (72, 21, N'accountNumber', 1, 0, 0, 1, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (73, 21, N'serialNumber', 1, 0, 0, 1, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (74, 21, N'filler2', 1, 0, 0, 1, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (75, 16, N'keyValues', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (76, 16, N'changedColumns', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    --Seed column preferences for admin
    insert into [dbo].[ColumnPreferences]
    select 1, sc.ScreenId, sc.ColumnName, sc.IsActive, sc.CreatedAt, sc.UpdatedAt
    from [dbo].[ScreenColumns] sc

    --Seed inactivation reasons
    SET IDENTITY_INSERT [dbo].[tblCommonInactivationReasons] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonInactivationReasons] ([Id], [Name], [Code], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (1, N'Permanently Shut Down', N'CLOS', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonInactivationReasons] ([Id], [Name], [Code], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (2, N'Under Renovation', N'RENO', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonInactivationReasons] ([Id], [Name], [Code], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (3, N'Relocated', N'RELO', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonInactivationReasons] ([Id], [Name], [Code], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (4, N'Vandalised', N'VAND', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT [dbo].[tblCommonInactivationReasons] ([Id], [Name], [Code], [IsActive], [CreatedAt], [UpdatedAt]) VALUES (5, N'Under Construction', N'CONS', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblCommonInactivationReasons] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211125182643_SeedAuthData')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20211125182643_SeedAuthData', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211229094053_DetailedTransactionsScreenSeeded')
BEGIN


    --Database
    USE [CommonFoundation]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211229094053_DetailedTransactionsScreenSeeded')
BEGIN
    --Screens
    SET IDENTITY_INSERT [dbo].[Screens] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211229094053_DetailedTransactionsScreenSeeded')
BEGIN
exec sp_executesql N'
    INSERT[dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES(22, N''detailed_transactions'', 1, 0, 0, 2)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211229094053_DetailedTransactionsScreenSeeded')
BEGIN
    SET IDENTITY_INSERT [dbo].[Screens] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211229094053_DetailedTransactionsScreenSeeded')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20211229094053_DetailedTransactionsScreenSeeded', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (77, 22, N'branch', 1, 0, 0, 1, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (78, 22, N'apsNumber', 1, 0, 0, 2, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (79, 22, N'terminalName', 1, 0, 0, 3, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (80, 22, N'msgStatus', 1, 0, 0, 4, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (81, 22, N'product', 1, 0, 0, 5, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (82, 22, N'amount', 1, 0, 0, 6, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (83, 22, N'phoneNumber', 1, 0, 0, 7, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (84, 22, N'accountNumber', 1, 0, 0, 8, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (85, 22, N'serialNumber', 1, 0, 0, 9, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (86, 22, N'filler2', 1, 0, 0, 10, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (87, 22, N'date', 1, 0, 0, 11, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES (88, 22, N'time', 1, 0, 0, 12, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231063056_SeedTransactionDetailColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20211231063056_SeedTransactionDetailColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231072748_SeedColumnPreferencesForAdmin')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20211231072748_SeedColumnPreferencesForAdmin')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20211231072748_SeedColumnPreferencesForAdmin', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220103080638_UpdateScreenColumnNamesForSorting')
BEGIN

                    update [dbo].[ScreenColumns] set ColumnName = REPLACE(ColumnName, '_', '.')
                    update [dbo].[ColumnPreferences] set ColumnName = REPLACE(ColumnName, '_', '.')
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220103080638_UpdateScreenColumnNamesForSorting')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220103080638_UpdateScreenColumnNamesForSorting', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120070301_SeedTotalCareApplicationAndModule')
BEGIN

                    SET IDENTITY_INSERT [dbo].[Applications] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120070301_SeedTotalCareApplicationAndModule')
BEGIN
    insert into [dbo].[Applications] ([Id], [Name], [IsActive], [CreatedAt], [UpdatedAt])
                        values(3, 'total_care', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120070301_SeedTotalCareApplicationAndModule')
BEGIN
    SET IDENTITY_INSERT [dbo].[Applications] OFF 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120070301_SeedTotalCareApplicationAndModule')
BEGIN
    SET IDENTITY_INSERT [dbo].[Modules] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120070301_SeedTotalCareApplicationAndModule')
BEGIN
    insert into [dbo].[Modules] ([Id], [Name], [ApplicationId], [IsActive], [CreatedAt], [UpdatedAt])
                        values(3, 'total_care', 3, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120070301_SeedTotalCareApplicationAndModule')
BEGIN
    SET IDENTITY_INSERT [dbo].[Modules] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120070301_SeedTotalCareApplicationAndModule')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220120070301_SeedTotalCareApplicationAndModule', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120071212_SeedTotalCareScreens')
BEGIN

                    SET IDENTITY_INSERT [dbo].[Screens] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120071212_SeedTotalCareScreens')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) 
                    VALUES (23, N''consoles'', 1, 0, 0, 3),
                            (24, N''all_messages'', 1, 0, 0, 3),
                            (25, N''global_messages'', 1, 0, 0, 3),
                            (26, N''global_categories'', 1, 0, 0, 3),
                            (27, N''catalogue_configuration'', 1, 0, 0, 3),
                            (28, N''catalogue_message_configuration'', 1, 0, 0, 3)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120071212_SeedTotalCareScreens')
BEGIN
    SET IDENTITY_INSERT [dbo].[Screens] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220120071212_SeedTotalCareScreens')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220120071212_SeedTotalCareScreens', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220124103715_AddReplicationLogEntity')
BEGIN
    CREATE TABLE [ReplicationLog] (
        [Id] int NOT NULL IDENTITY,
        [TableName] nvarchar(max) NULL,
        [TableId] bigint NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_ReplicationLog] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220124103715_AddReplicationLogEntity')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220124103715_AddReplicationLogEntity', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126115551_SeedGlobalCatalogueColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126115551_SeedGlobalCatalogueColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (89, 27, N'name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126115551_SeedGlobalCatalogueColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (90, 27, N'description', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126115551_SeedGlobalCatalogueColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126115551_SeedGlobalCatalogueColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126115551_SeedGlobalCatalogueColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220126115551_SeedGlobalCatalogueColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126134231_SeedGlobalMessagesColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126134231_SeedGlobalMessagesColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (91, 25, N'globalcode', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126134231_SeedGlobalMessagesColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (92, 25, N'description', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126134231_SeedGlobalMessagesColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126134231_SeedGlobalMessagesColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220126134231_SeedGlobalMessagesColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220126134231_SeedGlobalMessagesColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127103752_UpdatatingColumnNameToglobalCode')
BEGIN

    update [screenColumns] set ColumnName = 'globalCode' where ColumnName = 'globalcode' and ScreenId = 25

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127103752_UpdatatingColumnNameToglobalCode')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220127103752_UpdatatingColumnNameToglobalCode', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127121243_SeedDescriptionsAndNamesScreen')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127121243_SeedDescriptionsAndNamesScreen')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (93, 25, N'globalCategory.description', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127121243_SeedDescriptionsAndNamesScreen')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (94, 25, N'severity.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127121243_SeedDescriptionsAndNamesScreen')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (95, 25, N'source.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127121243_SeedDescriptionsAndNamesScreen')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (96, 25, N'colour.colourB', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127121243_SeedDescriptionsAndNamesScreen')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127121243_SeedDescriptionsAndNamesScreen')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220127121243_SeedDescriptionsAndNamesScreen')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220127121243_SeedDescriptionsAndNamesScreen', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220131104544_SeedGlobalMessageCodeAndDescriptionColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220131104544_SeedGlobalMessageCodeAndDescriptionColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (97, 28, N'globalMessage.globalcode', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220131104544_SeedGlobalMessageCodeAndDescriptionColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (98, 28, N'globalMessage.description', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220131104544_SeedGlobalMessageCodeAndDescriptionColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220131104544_SeedGlobalMessageCodeAndDescriptionColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220131104544_SeedGlobalMessageCodeAndDescriptionColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220131104544_SeedGlobalMessageCodeAndDescriptionColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220204101327_SeedCatalogueMessageCodeAndDescriptionColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220204101327_SeedCatalogueMessageCodeAndDescriptionColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (99, 28, N'originacode', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220204101327_SeedCatalogueMessageCodeAndDescriptionColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (100, 28, N'description', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220204101327_SeedCatalogueMessageCodeAndDescriptionColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (101, 28, N'messageCatalogue.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220204101327_SeedCatalogueMessageCodeAndDescriptionColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220204101327_SeedCatalogueMessageCodeAndDescriptionColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220204101327_SeedCatalogueMessageCodeAndDescriptionColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220204101327_SeedCatalogueMessageCodeAndDescriptionColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220204110909_UpdateglobalcodeToglobalCode')
BEGIN

    update [screenColumns] set ColumnName = 'globalMessage.globalCode' where ColumnName = 'globalMessage.globalCode' and ScreenId = 28

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220204110909_UpdateglobalcodeToglobalCode')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220204110909_UpdateglobalcodeToglobalCode', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220204111156_UpdateOriginalcodeToCode')
BEGIN

    update [screenColumns] set ColumnName = 'code' where ColumnName = 'originacode' and ScreenId = 28

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220204111156_UpdateOriginalcodeToCode')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220204111156_UpdateOriginalcodeToCode', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220208064427_UpdatingCodeToOriginalCode')
BEGIN

    update [screenColumns] set ColumnName = 'originalCode' where ColumnName = 'code' and ScreenId = 28

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220208064427_UpdatingCodeToOriginalCode')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220208064427_UpdatingCodeToOriginalCode', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214084723_AddingIndexes')
BEGIN


    USE [CommonFoundation]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214084723_AddingIndexes')
BEGIN
    SET ANSI_PADDING ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214084723_AddingIndexes')
BEGIN
    /***** Object:  Index [NonClusteredIndex-RoleDescription]    Script Date: 10/2/2022 10:32:40 πμ *****/

    CREATE NONCLUSTERED INDEX [NonClusteredIndex-RoleDescription] ON [dbo].[Roles]

    (

                    [RoleDescription] ASC

    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214084723_AddingIndexes')
BEGIN
    /***** Object:  Index [NonClusteredIndex-UserId]    Script Date: 10/2/2022 9:54:48 πμ *****/

    CREATE NONCLUSTERED INDEX [NonClusteredIndex-UserId] ON [dbo].[AspNetUserRoles]

    (

                    [UserId] ASC

    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214084723_AddingIndexes')
BEGIN
    /***** Object:  Index [NonClusteredIndex-Name]    Script Date: 10/2/2022 10:31:35 πμ *****/

    CREATE NONCLUSTERED INDEX [NonClusteredIndex-Name] ON [dbo].[tblCommonUserTypes]

    (

                    [Name] ASC

    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214084723_AddingIndexes')
BEGIN
    /***** Object:  Index [NonClusteredIndex-Name]    Script Date: 10/2/2022 10:30:08 πμ *****/

    CREATE NONCLUSTERED INDEX [NonClusteredIndex-Name] ON [dbo].[tblCommonOrganizations]

    (

                    [Name] ASC

    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214084723_AddingIndexes')
BEGIN
    /***** Object:  Index [NonClusteredIndex-IsActive]    Script Date: 10/2/2022 10:28:18 πμ *****/

    CREATE NONCLUSTERED INDEX [NonClusteredIndex-IsActive] ON [dbo].[tblCommonUsers]

    (

                    [IsActive] ASC

    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214084723_AddingIndexes')
BEGIN
    /***** Object:  Index [NonClusteredIndex-NormalizedEmail]    Script Date: 10/2/2022 10:21:19 πμ *****/

    CREATE NONCLUSTERED INDEX [NonClusteredIndex-NormalizedEmail] ON [dbo].[AspNetUsers]

    (

                    [NormalizedEmail] ASC

    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214084723_AddingIndexes')
BEGIN
    /***** Object:  Index [NonClusteredIndex-NormalizedUserName]    Script Date: 10/2/2022 10:20:51 πμ *****/

    CREATE NONCLUSTERED INDEX [NonClusteredIndex-NormalizedUserName] ON [dbo].[AspNetUsers]

    (

                    [NormalizedUserName] ASC

    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214084723_AddingIndexes')
BEGIN
    /***** Object:  Index [NonClusteredIndex-Privilege]    Script Date: 10/2/2022 10:09:35 πμ *****/

    CREATE NONCLUSTERED INDEX [NonClusteredIndex-Privilege] ON [dbo].[RoleScreen]

    (

                    [Privilege] ASC

    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214084723_AddingIndexes')
BEGIN
    /***** Object:  Index [NonClusteredIndex-RoleId]    Script Date: 10/2/2022 10:05:24 πμ *****/

    CREATE NONCLUSTERED INDEX [NonClusteredIndex-RoleId] ON [dbo].[UserRoles]

    (

                    [RoleId] ASC

    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214084723_AddingIndexes')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220214084723_AddingIndexes', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214095630_SeedMessageCatalogueColumnInServicePointsScreen')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214095630_SeedMessageCatalogueColumnInServicePointsScreen')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (102, 20, N'messageCatalogue.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214095630_SeedMessageCatalogueColumnInServicePointsScreen')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (103, 20, N'holidayProfile.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214095630_SeedMessageCatalogueColumnInServicePointsScreen')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (104, 20, N'location.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214095630_SeedMessageCatalogueColumnInServicePointsScreen')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (105, 20, N'workingSchedule.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214095630_SeedMessageCatalogueColumnInServicePointsScreen')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (106, 20, N'inactivationReason.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214095630_SeedMessageCatalogueColumnInServicePointsScreen')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (107, 20, N'machine.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214095630_SeedMessageCatalogueColumnInServicePointsScreen')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214095630_SeedMessageCatalogueColumnInServicePointsScreen')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220214095630_SeedMessageCatalogueColumnInServicePointsScreen')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220214095630_SeedMessageCatalogueColumnInServicePointsScreen', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215134251_SeedConsoleScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215134251_SeedConsoleScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (108, 23, N'name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215134251_SeedConsoleScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (109, 23, N'description', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215134251_SeedConsoleScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (110, 23, N'addToDashboard', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215134251_SeedConsoleScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (111, 23, N'noOfServicePointsApplied', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215134251_SeedConsoleScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215134251_SeedConsoleScreenColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220215134251_SeedConsoleScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220215134251_SeedConsoleScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    INSERT [dbo].[ScreenColumns] 
    ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) 
    VALUES (123, 24, N'severity', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (124, 24, N'messageReceivedId', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (125, 24, N'additionalData', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (126, 24, N'messageReceived.requestBody', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (127, 24, N'globalMessageCode', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (128, 24, N'eventStarted', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (129, 24, N'eventStopped', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (130, 24, N'messageComment', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (131, 24, N'servicePointId', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (132, 24, N'servicePoints.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (133, 24, N'servicePoints.code', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (134, 24, N'servicePoints.location', 1, 0, 0, 0, 1),
    (135, 24, N'servicePoints.servicePointGroup', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222061829_SeedingScreenColumnsForAllMessages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220222061829_SeedingScreenColumnsForAllMessages', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222130934_SeedingConsoleDashboardScreenName')
BEGIN
exec sp_executesql N'
    INSERT INTO [dbo].[Screens]
               ([ScreenName]
               ,[IsActive]
               ,[CreatedAt]
               ,[UpdatedAt]
               ,[ModuleId])
         VALUES
               (''tc_dashboard''
               ,1
               ,2222022
               ,2222022
               ,1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220222130934_SeedingConsoleDashboardScreenName')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220222130934_SeedingConsoleDashboardScreenName', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223074014_UpdatingScreenColumnsForAllMessages')
BEGIN

    update [screenColumns] set ColumnName = 'severity.name' where ColumnName = 'severity' and ScreenId = 24
    update [screenColumns] set ColumnName = 'servicePoints.location.name' where ColumnName = 'servicePoints.location' and ScreenId = 24
    update [screenColumns] set ColumnName = 'servicePoints.servicePointGroup.name' where ColumnName = 'servicePoints.servicePointGroup' and ScreenId = 24
    DELETE FROM [screenColumns] WHERE ColumnName='servicePointId' and ScreenId = 24
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223074014_UpdatingScreenColumnsForAllMessages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220223074014_UpdatingScreenColumnsForAllMessages', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223174357_RemoveModulesEntity')
BEGIN
exec sp_executesql N'
    Update Screens set ModuleId = 3 where Id = 30'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223174357_RemoveModulesEntity')
BEGIN
    ALTER TABLE [Screens] DROP CONSTRAINT [FK_Screens_Modules_ModuleId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223174357_RemoveModulesEntity')
BEGIN
    DROP TABLE [Modules];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223174357_RemoveModulesEntity')
BEGIN
    DROP TABLE [ReplicationLog];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223174357_RemoveModulesEntity')
BEGIN
    EXEC sp_rename N'[Screens].[ModuleId]', N'ApplicationId', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223174357_RemoveModulesEntity')
BEGIN
    EXEC sp_rename N'[Screens].[IX_Screens_ModuleId]', N'IX_Screens_ApplicationId', N'INDEX';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223174357_RemoveModulesEntity')
BEGIN
    ALTER TABLE [Screens] ADD CONSTRAINT [FK_Screens_Applications_ApplicationId] FOREIGN KEY ([ApplicationId]) REFERENCES [Applications] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220223174357_RemoveModulesEntity')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220223174357_RemoveModulesEntity', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220301072232_SeedingViewTypeNameScreenColomnForConsole')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220301072232_SeedingViewTypeNameScreenColomnForConsole')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (136, 23, N'viewType.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220301072232_SeedingViewTypeNameScreenColomnForConsole')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220301072232_SeedingViewTypeNameScreenColomnForConsole')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220301072232_SeedingViewTypeNameScreenColomnForConsole')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220301072232_SeedingViewTypeNameScreenColomnForConsole', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220307110853_AddingApplicationIdInRoleTable')
BEGIN
    ALTER TABLE [Roles] ADD [DefaultApplicationId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220307110853_AddingApplicationIdInRoleTable')
BEGIN
exec sp_executesql N'CREATE INDEX [IX_Roles_DefaultApplicationId] ON [Roles] ([DefaultApplicationId])'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220307110853_AddingApplicationIdInRoleTable')
BEGIN
    ALTER TABLE [Roles] ADD CONSTRAINT [FK_Roles_Applications_DefaultApplicationId] FOREIGN KEY ([DefaultApplicationId]) REFERENCES [Applications] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220307110853_AddingApplicationIdInRoleTable')
BEGIN

exec sp_executesql N'UPDATE Roles SET DefaultApplicationId = 1;'

                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220307110853_AddingApplicationIdInRoleTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220307110853_AddingApplicationIdInRoleTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220307112952_AddingRoleApplicationTable')
BEGIN
    CREATE TABLE [RoleApplication] (
        [Id] int NOT NULL IDENTITY,
        [ApplicationId] int NOT NULL,
        [RoleId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_RoleApplication] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleApplication_Applications_ApplicationId] FOREIGN KEY ([ApplicationId]) REFERENCES [Applications] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RoleApplication_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220307112952_AddingRoleApplicationTable')
BEGIN
    CREATE INDEX [IX_RoleApplication_ApplicationId] ON [RoleApplication] ([ApplicationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220307112952_AddingRoleApplicationTable')
BEGIN
    CREATE INDEX [IX_RoleApplication_RoleId] ON [RoleApplication] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220307112952_AddingRoleApplicationTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220307112952_AddingRoleApplicationTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309105352_SeedingScreenElementsOfConsoles')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenElements] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309105352_SeedingScreenElementsOfConsoles')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
    (358, N'btn_add', 23, 1, 0, 0),
    (359, N'btn_filter', 23, 1, 0, 0),
    (360, N'btn_submit ', 23, 1, 0, 0),
    (361, N'field_name', 23, 1, 0, 0),
    (362, N'field_isActive', 23, 1, 0, 0),
    (363, N'field_description', 23, 1, 0, 0),
    (364, N'field_view_type', 23, 1, 0, 0),
    (365, N'field_color', 23, 1, 0, 0),
    (366, N'field_add_to_dashboard', 23, 1, 0, 0),
    (367, N'field_operational_status', 23, 1, 0, 0),
    (368, N'grid', 23, 1, 0, 0),
    (369, N'grid_delete', 23, 1, 0, 0),
    (370, N'grid_edit', 23, 1, 0, 0),
    (371, N'grid_export_excel', 23, 1, 0, 0),
    (372, N'grid_export_pdf', 23, 1, 0, 0),
    (373, N'grid_export_csv', 23, 1, 0, 0),
    (374, N'grid_duplicate', 23, 1, 0, 0),
    (375, N'btn_add_global_messages', 23, 1, 0, 0),
    (376, N'btn_delete_global_messages', 23, 1, 0, 0),
    (377, N'grid_global_Messages', 23, 1, 0, 0),
    (378, N'btn_add_location', 23, 1, 0, 0),
    (379, N'btn_delete_location', 23, 1, 0, 0),
    (380, N'grid_locations', 23, 1, 0, 0),
    (381, N'btn_add_service_groups', 23, 1, 0, 0),
    (382, N'btn_delete_service_groups', 23, 1, 0, 0),
    (383, N'grid_service_groups', 23, 1, 0, 0),
    (384, N'btn_add_service_points', 23, 1, 0, 0),
    (385, N'btn_delete_service_points', 23, 1, 0, 0),
    (386, N'grid_service_poi+A33:A51nts', 23, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309105352_SeedingScreenElementsOfConsoles')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenElements] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309105352_SeedingScreenElementsOfConsoles')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220309105352_SeedingScreenElementsOfConsoles', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309112246_SeedingScreenElementsOfAllMessages')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenElements] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309112246_SeedingScreenElementsOfAllMessages')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
    (387, N'btn_filter ', 24, 1, 0, 0),
    (388, N' btn_submit', 24, 1, 0, 0),
    (389, N'field_comment', 24, 1, 0, 0),
    (390, N' grid', 24, 1, 0, 0),
    (391, N'grid_add_button ', 24, 1, 0, 0),
    (392, N' grid_export_excel', 24, 1, 0, 0),
    (393, N' grid_export_pdf', 24, 1, 0, 0),
    (394, N' grid_export_csv', 24, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309112246_SeedingScreenElementsOfAllMessages')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenElements] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309112246_SeedingScreenElementsOfAllMessages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220309112246_SeedingScreenElementsOfAllMessages', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309114012_SeedingScreenElementsOfGlobalMessages')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenElements] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309114012_SeedingScreenElementsOfGlobalMessages')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
    (395, N'btn_add', 25, 1, 0, 0),
    (396, N'btn_filter', 25, 1, 0, 0),
    (397, N'btn_submit', 25, 1, 0, 0),
    (398, N'field_isActive', 25, 1, 0, 0),
    (399, N'field_global_code', 25, 1, 0, 0),
    (400, N'field_message_severity', 25, 1, 0, 0),
    (401, N'field_color', 25, 1, 0, 0),
    (402, N'field_message_type', 25, 1, 0, 0),
    (403, N'field_description', 25, 1, 0, 0),
    (404, N'dropdown_edit', 25, 1, 0, 0),
    (405, N'grid', 25, 1, 0, 0),
    (406, N'grid_delete', 25, 1, 0, 0),
    (407, N'grid_edit', 25, 1, 0, 0),
    (408, N'grid_export_excel', 25, 1, 0, 0),
    (409, N'grid_export_pdf', 25, 1, 0, 0),
    (410, N'grid_export_csv', 25, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309114012_SeedingScreenElementsOfGlobalMessages')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenElements] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309114012_SeedingScreenElementsOfGlobalMessages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220309114012_SeedingScreenElementsOfGlobalMessages', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309114726_SeedingScreenElementsOfCatalogueConfiguration')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenElements] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309114726_SeedingScreenElementsOfCatalogueConfiguration')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
    (411, N'btn_add', 27, 1, 0, 0),
    (412, N'btn_filter', 27, 1, 0, 0),
    (413, N'btn_submit', 27, 1, 0, 0),
    (414, N'field_name', 27, 1, 0, 0),
    (415, N'field_isActive', 27, 1, 0, 0),
    (416, N'field_description', 27, 1, 0, 0),
    (417, N'grid_export_csv ', 27, 1, 0, 0),
    (418, N'grid', 27, 1, 0, 0),
    (419, N'grid_delete', 27, 1, 0, 0),
    (420, N'grid_edit', 27, 1, 0, 0),
    (421, N'grid_export_excel', 27, 1, 0, 0),
    (422, N'grid_export_pdf', 27, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309114726_SeedingScreenElementsOfCatalogueConfiguration')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenElements] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309114726_SeedingScreenElementsOfCatalogueConfiguration')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220309114726_SeedingScreenElementsOfCatalogueConfiguration', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309115400_SeedingScreenElementsCatalogueMessageConfiguration')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenElements] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309115400_SeedingScreenElementsCatalogueMessageConfiguration')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
    (423, N'btn_add', 28, 1, 0, 0),
    (424, N'btn_filter', 28, 1, 0, 0),
    (425, N'btn_submit', 28, 1, 0, 0),
    (426, N'field_code', 28, 1, 0, 0),
    (427, N'field_isActive', 28, 1, 0, 0),
    (428, N'field_description', 28, 1, 0, 0),
    (429, N'field_global_message', 28, 1, 0, 0),
    (430, N'field_catalogue_configuration', 28, 1, 0, 0),
    (431, N'grid_global_messages', 28, 1, 0, 0),
    (432, N'btn_delete_global_messages', 28, 1, 0, 0),
    (433, N'btn_add_global_messages', 28, 1, 0, 0),
    (434, N'grid', 28, 1, 0, 0),
    (435, N'grid_delete', 28, 1, 0, 0),
    (436, N'grid_edit', 28, 1, 0, 0),
    (437, N'grid_export_excel', 28, 1, 0, 0),
    (438, N'grid_export_pdf', 28, 1, 0, 0),
    (439, N'grid_export_csv', 28, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309115400_SeedingScreenElementsCatalogueMessageConfiguration')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenElements] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309115400_SeedingScreenElementsCatalogueMessageConfiguration')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220309115400_SeedingScreenElementsCatalogueMessageConfiguration', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309121525_SeedingScreenElementsOfTcServicePoints')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenElements] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309121525_SeedingScreenElementsOfTcServicePoints')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
    (440, N'btn_add', 29, 1, 0, 0),
    (441, N'btn_filter', 29, 1, 0, 0),
    (442, N'btn_submit', 29, 1, 0, 0),
    (443, N'field_name', 29, 1, 0, 0),
    (444, N'field_code', 29, 1, 0, 0),
    (445, N'field_ip_address', 29, 1, 0, 0),
    (446, N'field_computer_name', 29, 1, 0, 0),
    (447, N'field_activation_date', 29, 1, 0, 0),
    (448, N'field_locationId', 29, 1, 0, 0),
    (449, N'field_workingScheduleId', 29, 1, 0, 0),
    (450, N'field_inactivation_date', 29, 1, 0, 0),
    (451, N'field_holidayProfileId', 29, 1, 0, 0),
    (452, N'field_isActive', 29, 1, 0, 0),
    (453, N'field_machineId', 29, 1, 0, 0),
    (454, N'field_inactivation_reasonId', 29, 1, 0, 0),
    (455, N'grid', 29, 1, 0, 0),
    (456, N'dropdown_edit', 29, 1, 0, 0),
    (457, N'grid_edit', 29, 1, 0, 0),
    (458, N'grid_export_excel', 29, 1, 0, 0),
    (459, N'grid_export_pdf', 29, 1, 0, 0),
    (460, N'btn_add_service_group', 29, 1, 0, 0),
    (461, N'btn_delete_service_group', 29, 1, 0, 0),
    (462, N'grid_service_group', 29, 1, 0, 0),
    (463, N'grid_export_csv', 29, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309121525_SeedingScreenElementsOfTcServicePoints')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenElements] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220309121525_SeedingScreenElementsOfTcServicePoints')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220309121525_SeedingScreenElementsOfTcServicePoints', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220311053218_SeedingScreenElementsOfSuspectTransaction')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenElements] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220311053218_SeedingScreenElementsOfSuspectTransaction')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
    (464, N'btn_filter', 21, 1, 0, 0),
    (465, N'action_manually_closed ', 21, 1, 0, 0),
    (466, N' action_repost', 21, 1, 0, 0),
    (467, N'grid', 21, 1, 0, 0),
    (468, N'  grid_export_csv', 21, 1, 0, 0),
    (469, N'grid_export_excel', 21, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220311053218_SeedingScreenElementsOfSuspectTransaction')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenElements] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220311053218_SeedingScreenElementsOfSuspectTransaction')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220311053218_SeedingScreenElementsOfSuspectTransaction', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220311054129_SeedingScreenElementsOfDeitailedTransactions')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenElements] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220311054129_SeedingScreenElementsOfDeitailedTransactions')
BEGIN
    INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
    (470, N'btn_filter', 22, 1, 0, 0),
    (471, N'grid', 22, 1, 0, 0),
    (472, N'grid_export_csv', 22, 1, 0, 0),
    (473, N'grid_export_excel', 22, 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220311054129_SeedingScreenElementsOfDeitailedTransactions')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenElements] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220311054129_SeedingScreenElementsOfDeitailedTransactions')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220311054129_SeedingScreenElementsOfDeitailedTransactions', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321100130_UpdateScreenElementsNames')
BEGIN


    UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'btn_submit' WHERE [Id] = 360;

    UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_service_points' WHERE [Id] = 386;

    UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'btn_filter' WHERE [Id] = 387;

    UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'btn_submit' WHERE [Id] = 388;

    UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid' WHERE [Id] = 390;

    UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_add_button' WHERE [Id] = 391;

    UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_export_excel' WHERE [Id] = 392;

    UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_export_pdf' WHERE [Id] = 393;

    UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_export_csv' WHERE [Id] = 394;

    UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_export_csv' WHERE [Id] = 417;

    UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'action_manually_closed' WHERE [Id] = 465;

    UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'action_repost' WHERE [Id] = 466;

    UPDATE [dbo].[ScreenElements] SET [ScreenElementName] = N'grid_export_csv' WHERE [Id] = 468;



END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321100130_UpdateScreenElementsNames')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220321100130_UpdateScreenElementsNames', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321132716_SeedingScreenColumnMessageStatusForAllMessages')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321132716_SeedingScreenColumnMessageStatusForAllMessages')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (137, 24, N'messageStatus', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321132716_SeedingScreenColumnMessageStatusForAllMessages')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321132716_SeedingScreenColumnMessageStatusForAllMessages')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220321132716_SeedingScreenColumnMessageStatusForAllMessages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220321132716_SeedingScreenColumnMessageStatusForAllMessages', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220401063350_SeedDefaultApplication')
BEGIN
exec sp_executesql N'
                    insert into RoleApplication
                      select
                      ApplicationId = r.DefaultApplicationId,
                      RoleId = r.Id,
                      IsActive = 1,
                      CreatedAt = 0,
                      UpdatedAt = 0
                      from Roles r
                      where r.DefaultApplicationId not in (select ra.ApplicationId from roleApplication ra where ra.RoleId = r.Id)'
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220401063350_SeedDefaultApplication')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220401063350_SeedDefaultApplication', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404055234_SeedingRulesAndServicesScreen')
BEGIN

                    SET IDENTITY_INSERT [dbo].[Screens] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404055234_SeedingRulesAndServicesScreen')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ApplicationId]) 
                    VALUES (31, N''services_and_rules'', 1, 0, 0, 3)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404055234_SeedingRulesAndServicesScreen')
BEGIN
    SET IDENTITY_INSERT [dbo].[Screens] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404055234_SeedingRulesAndServicesScreen')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220404055234_SeedingRulesAndServicesScreen', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404060043_SeedingColumnsForServicesAndRules')
BEGIN

                            SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404060043_SeedingColumnsForServicesAndRules')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
                            (138, 31, N'serviceShortDescription', 1, 0, 0, 0, 1),
                            (139, 31, N'critical', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404060043_SeedingColumnsForServicesAndRules')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404060043_SeedingColumnsForServicesAndRules')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220404060043_SeedingColumnsForServicesAndRules')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220404060043_SeedingColumnsForServicesAndRules', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220407055150_UpdateScreenColumnsForServicesAndRules')
BEGIN

                                update [screenColumns] set ColumnName = 'serviceName' where ColumnName = 'serviceShortDescription' and ScreenId = 31
                                update [screenColumns] set ColumnName = 'isCritical' where ColumnName = 'critical' and ScreenId = 31
                                            
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220407055150_UpdateScreenColumnsForServicesAndRules')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220407055150_UpdateScreenColumnsForServicesAndRules', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220415050544_AddingReportUILabelTable')
BEGIN
    CREATE TABLE [ReportUILabel] (
        [Id] int NOT NULL IDENTITY,
        [ReportName] nvarchar(max) NULL,
        [UILabel] nvarchar(max) NULL,
        [ApplicationId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_ReportUILabel] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ReportUILabel_Applications_ApplicationId] FOREIGN KEY ([ApplicationId]) REFERENCES [Applications] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220415050544_AddingReportUILabelTable')
BEGIN
    CREATE INDEX [IX_ReportUILabel_ApplicationId] ON [ReportUILabel] ([ApplicationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220415050544_AddingReportUILabelTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220415050544_AddingReportUILabelTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220419070724_AddReportRole')
BEGIN
    EXEC sp_rename N'[ReportUILabel].[UILabel]', N'DataSource', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220419070724_AddReportRole')
BEGIN
    ALTER TABLE [ReportUILabel] ADD [XmlContent] xml NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220419070724_AddReportRole')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220419070724_AddReportRole', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220419071513_AddReportRole2')
BEGIN
    CREATE TABLE [RolesReport] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ReportId] int NOT NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_RolesReport] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RolesReport_ReportUILabel_ReportId] FOREIGN KEY ([ReportId]) REFERENCES [ReportUILabel] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RolesReport_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220419071513_AddReportRole2')
BEGIN
    CREATE INDEX [IX_RolesReport_ReportId] ON [RolesReport] ([ReportId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220419071513_AddReportRole2')
BEGIN
    CREATE INDEX [IX_RolesReport_RoleId] ON [RolesReport] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220419071513_AddReportRole2')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220419071513_AddReportRole2', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220421051317_SeedingAdminReportsScreenName')
BEGIN

                    SET IDENTITY_INSERT [dbo].[Screens] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220421051317_SeedingAdminReportsScreenName')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ApplicationId]) 
                    VALUES (32, N''adminReports'', 1, 0, 0, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220421051317_SeedingAdminReportsScreenName')
BEGIN
    SET IDENTITY_INSERT [dbo].[Screens] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220421051317_SeedingAdminReportsScreenName')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220421051317_SeedingAdminReportsScreenName', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220421054757_removeXML')
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ReportUILabel]') AND [c].[name] = N'XmlContent');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [ReportUILabel] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [ReportUILabel] ALTER COLUMN [XmlContent] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220421054757_removeXML')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220421054757_removeXML', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220421091603_addDatasourceId')
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ReportUILabel]') AND [c].[name] = N'DataSource');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [ReportUILabel] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [ReportUILabel] DROP COLUMN [DataSource];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220421091603_addDatasourceId')
BEGIN
    ALTER TABLE [ReportUILabel] ADD [DataSourceId] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220421091603_addDatasourceId')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220421091603_addDatasourceId', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422052312_AddApplicationListToReports')
BEGIN
    ALTER TABLE [ReportUILabel] DROP CONSTRAINT [FK_ReportUILabel_Applications_ApplicationId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422052312_AddApplicationListToReports')
BEGIN
    DROP INDEX [IX_ReportUILabel_ApplicationId] ON [ReportUILabel];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422052312_AddApplicationListToReports')
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ReportUILabel]') AND [c].[name] = N'ApplicationId');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [ReportUILabel] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [ReportUILabel] DROP COLUMN [ApplicationId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422052312_AddApplicationListToReports')
BEGIN
    ALTER TABLE [ReportUILabel] ADD [ApplicationEntityId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422052312_AddApplicationListToReports')
BEGIN
    CREATE TABLE [ApplicationReportEntity] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ApplicationId] int NOT NULL,
        [ReportId] int NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_ApplicationReportEntity] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ApplicationReportEntity_Applications_ReportId] FOREIGN KEY ([ReportId]) REFERENCES [Applications] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ApplicationReportEntity_ReportUILabel_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [ReportUILabel] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422052312_AddApplicationListToReports')
BEGIN
exec sp_executesql N'
    CREATE INDEX [IX_ReportUILabel_ApplicationEntityId] ON [ReportUILabel] ([ApplicationEntityId]);'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422052312_AddApplicationListToReports')
BEGIN
    CREATE INDEX [IX_ApplicationReportEntity_ReportId] ON [ApplicationReportEntity] ([ReportId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422052312_AddApplicationListToReports')
BEGIN
    CREATE INDEX [IX_ApplicationReportEntity_RoleId] ON [ApplicationReportEntity] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422052312_AddApplicationListToReports')
BEGIN
    ALTER TABLE [ReportUILabel] ADD CONSTRAINT [FK_ReportUILabel_Applications_ApplicationEntityId] FOREIGN KEY ([ApplicationEntityId]) REFERENCES [Applications] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422052312_AddApplicationListToReports')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220422052312_AddApplicationListToReports', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422053204_AddApplicationListToReports2')
BEGIN
    ALTER TABLE [ApplicationReportEntity] DROP CONSTRAINT [FK_ApplicationReportEntity_Applications_ReportId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422053204_AddApplicationListToReports2')
BEGIN
    ALTER TABLE [ApplicationReportEntity] DROP CONSTRAINT [FK_ApplicationReportEntity_ReportUILabel_RoleId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422053204_AddApplicationListToReports2')
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ApplicationReportEntity]') AND [c].[name] = N'RoleId');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [ApplicationReportEntity] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [ApplicationReportEntity] ALTER COLUMN [RoleId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422053204_AddApplicationListToReports2')
BEGIN
exec sp_executesql N'
    DROP INDEX [IX_ApplicationReportEntity_ReportId] ON [ApplicationReportEntity];
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N''[ApplicationReportEntity]'') AND [c].[name] = N''ReportId'');
    IF @var4 IS NOT NULL EXEC(N''ALTER TABLE [ApplicationReportEntity] DROP CONSTRAINT ['' + @var4 + ''];'');
    ALTER TABLE [ApplicationReportEntity] ALTER COLUMN [ReportId] int NOT NULL;
    ALTER TABLE [ApplicationReportEntity] ADD DEFAULT 0 FOR [ReportId];
    CREATE INDEX [IX_ApplicationReportEntity_ReportId] ON [ApplicationReportEntity] ([ReportId]);'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422053204_AddApplicationListToReports2')
BEGIN
    ALTER TABLE [ApplicationReportEntity] ADD CONSTRAINT [FK_ApplicationReportEntity_Applications_ReportId] FOREIGN KEY ([ReportId]) REFERENCES [Applications] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422053204_AddApplicationListToReports2')
BEGIN
    ALTER TABLE [ApplicationReportEntity] ADD CONSTRAINT [FK_ApplicationReportEntity_ReportUILabel_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [ReportUILabel] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422053204_AddApplicationListToReports2')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220422053204_AddApplicationListToReports2', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422054532_AddApplicationListToReports3')
BEGIN
    ALTER TABLE [ApplicationReportEntity] DROP CONSTRAINT [FK_ApplicationReportEntity_Applications_ReportId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422054532_AddApplicationListToReports3')
BEGIN
    ALTER TABLE [ApplicationReportEntity] DROP CONSTRAINT [FK_ApplicationReportEntity_ReportUILabel_RoleId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422054532_AddApplicationListToReports3')
BEGIN
    DROP INDEX [IX_ApplicationReportEntity_RoleId] ON [ApplicationReportEntity];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422054532_AddApplicationListToReports3')
BEGIN
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ApplicationReportEntity]') AND [c].[name] = N'RoleId');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [ApplicationReportEntity] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [ApplicationReportEntity] DROP COLUMN [RoleId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422054532_AddApplicationListToReports3')
BEGIN
    CREATE INDEX [IX_ApplicationReportEntity_ApplicationId] ON [ApplicationReportEntity] ([ApplicationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422054532_AddApplicationListToReports3')
BEGIN
    ALTER TABLE [ApplicationReportEntity] ADD CONSTRAINT [FK_ApplicationReportEntity_Applications_ApplicationId] FOREIGN KEY ([ApplicationId]) REFERENCES [Applications] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422054532_AddApplicationListToReports3')
BEGIN
    ALTER TABLE [ApplicationReportEntity] ADD CONSTRAINT [FK_ApplicationReportEntity_ReportUILabel_ReportId] FOREIGN KEY ([ReportId]) REFERENCES [ReportUILabel] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422054532_AddApplicationListToReports3')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220422054532_AddApplicationListToReports3', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422115352_SeedingReportsColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422115352_SeedingReportsColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (140, 32, N'report_name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422115352_SeedingReportsColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (141, 32, N'data_source', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422115352_SeedingReportsColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422115352_SeedingReportsColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220422115352_SeedingReportsColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220422115352_SeedingReportsColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220427194149_ChangeDataSourceIdToName1')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220427194149_ChangeDataSourceIdToName1', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220427194735_ChangeDataSourceIdToName')
BEGIN
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ReportUILabel]') AND [c].[name] = N'DataSourceId');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [ReportUILabel] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [ReportUILabel] DROP COLUMN [DataSourceId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220427194735_ChangeDataSourceIdToName')
BEGIN
    ALTER TABLE [ReportUILabel] ADD [DataSourceName] nvarchar(100) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220427194735_ChangeDataSourceIdToName')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220427194735_ChangeDataSourceIdToName', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220427194907_UpdateDataSourceName')
BEGIN
exec sp_executesql N'
    update ReportUILabel set DataSourceName = ''LocalDb'''
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220427194907_UpdateDataSourceName')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220427194907_UpdateDataSourceName', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220510060538_AddPageSizeColumnInUserPreferences')
BEGIN
    ALTER TABLE [UserPreferences] ADD [PageSize] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220510060538_AddPageSizeColumnInUserPreferences')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220510060538_AddPageSizeColumnInUserPreferences', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220510094426_MakePeripheralTypeCodeToInt')
BEGIN

                                update [tblCommonPeripheralsTypes] set Code = Id
                                            
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220510094426_MakePeripheralTypeCodeToInt')
BEGIN
    DECLARE @var7 sysname;
    SELECT @var7 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonPeripheralsTypes]') AND [c].[name] = N'Code');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonPeripheralsTypes] DROP CONSTRAINT [' + @var7 + '];');
    ALTER TABLE [tblCommonPeripheralsTypes] ALTER COLUMN [Code] int NOT NULL;
    ALTER TABLE [tblCommonPeripheralsTypes] ADD DEFAULT 0 FOR [Code];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220510094426_MakePeripheralTypeCodeToInt')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220510094426_MakePeripheralTypeCodeToInt', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220510105355_RemoveCodeAndNameColumnsFromMachine')
BEGIN
    DECLARE @var8 sysname;
    SELECT @var8 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonMachines]') AND [c].[name] = N'Code');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonMachines] DROP CONSTRAINT [' + @var8 + '];');
    ALTER TABLE [tblCommonMachines] DROP COLUMN [Code];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220510105355_RemoveCodeAndNameColumnsFromMachine')
BEGIN
    DECLARE @var9 sysname;
    SELECT @var9 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonMachines]') AND [c].[name] = N'Name');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonMachines] DROP CONSTRAINT [' + @var9 + '];');
    ALTER TABLE [tblCommonMachines] DROP COLUMN [Name];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220510105355_RemoveCodeAndNameColumnsFromMachine')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220510105355_RemoveCodeAndNameColumnsFromMachine', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220510113637_MakePeripheralCodeToInt')
BEGIN

                                update [tblCommonPeripherals] set Code = Id
                                            
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220510113637_MakePeripheralCodeToInt')
BEGIN
    DECLARE @var10 sysname;
    SELECT @var10 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonPeripherals]') AND [c].[name] = N'Code');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonPeripherals] DROP CONSTRAINT [' + @var10 + '];');
    ALTER TABLE [tblCommonPeripherals] ALTER COLUMN [Code] int NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220510113637_MakePeripheralCodeToInt')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220510113637_MakePeripheralCodeToInt', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512084728_insertToReportType')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220512084728_insertToReportType', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512092822_AddReportTypeEntity')
BEGIN
    ALTER TABLE [ReportUILabel] ADD [Description] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512092822_AddReportTypeEntity')
BEGIN
    ALTER TABLE [ReportUILabel] ADD [IsActivated] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512092822_AddReportTypeEntity')
BEGIN
    ALTER TABLE [ReportUILabel] ADD [ReportMenuName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512092822_AddReportTypeEntity')
BEGIN
    ALTER TABLE [ReportUILabel] ADD [ReportTypeId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512092822_AddReportTypeEntity')
BEGIN
    CREATE TABLE [ReportType] (
        [Id] int NOT NULL IDENTITY,
        [Type] nvarchar(max) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_ReportType] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512092822_AddReportTypeEntity')
BEGIN
    EXEC(N'CREATE INDEX [IX_ReportUILabel_ReportTypeId] ON [ReportUILabel] ([ReportTypeId]) WHERE [ReportTypeId] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512092822_AddReportTypeEntity')
BEGIN
    ALTER TABLE [ReportUILabel] ADD CONSTRAINT [FK_ReportUILabel_ReportType_ReportTypeId] FOREIGN KEY ([ReportTypeId]) REFERENCES [ReportType] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512092822_AddReportTypeEntity')
BEGIN
exec sp_executesql N'
    insert into ReportType ([Type], IsActive, CreatedAt, UpdatedAt) values (''Static Reports'', 1, 0, 0)' 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512092822_AddReportTypeEntity')
BEGIN
exec sp_executesql N'
    update ReportUILabel set ReportTypeId = 1'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512092822_AddReportTypeEntity')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220512092822_AddReportTypeEntity', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
    ALTER TABLE [ApplicationReportEntity] DROP CONSTRAINT [FK_ApplicationReportEntity_ReportUILabel_ReportId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
    ALTER TABLE [RolesReport] DROP CONSTRAINT [FK_RolesReport_ReportUILabel_ReportId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
    ALTER TABLE [RolesReport] DROP CONSTRAINT [FK_RolesReport_Roles_RoleId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
    DROP TABLE [ReportUILabel];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
    DROP INDEX [IX_RolesReport_ReportId] ON [RolesReport];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
    DROP INDEX [IX_RolesReport_RoleId] ON [RolesReport];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
    DROP INDEX [IX_ApplicationReportEntity_ReportId] ON [ApplicationReportEntity];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
    ALTER TABLE [RolesReport] ADD [RoleEntityId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
    CREATE TABLE [Reports] (
        [Id] int NOT NULL IDENTITY,
        [ReportName] nvarchar(max) NULL,
        [XmlContent] nvarchar(max) NULL,
        [DataSourceName] nvarchar(100) NULL,
        [Description] nvarchar(max) NULL,
        [ReportMenuName] nvarchar(max) NULL,
        [IsActivated] bit NOT NULL,
        [ReportTypeId] int NOT NULL,
        [ApplicationEntityId] int NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_Reports] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Reports_Applications_ApplicationEntityId] FOREIGN KEY ([ApplicationEntityId]) REFERENCES [Applications] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Reports_ReportType_ReportTypeId] FOREIGN KEY ([ReportTypeId]) REFERENCES [ReportType] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
exec sp_executesql N'
    CREATE INDEX [IX_RolesReport_RoleEntityId] ON [RolesReport] ([RoleEntityId]);'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
    CREATE INDEX [IX_Reports_ApplicationEntityId] ON [Reports] ([ApplicationEntityId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
    CREATE INDEX [IX_Reports_ReportTypeId] ON [Reports] ([ReportTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
    ALTER TABLE [RolesReport] ADD CONSTRAINT [FK_RolesReport_Roles_RoleEntityId] FOREIGN KEY ([RoleEntityId]) REFERENCES [Roles] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152044_ChangeReportUILabelTableNameWithoutApps')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220512152044_ChangeReportUILabelTableNameWithoutApps', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152407_ChangeReportUILabelTableNameWithApps')
BEGIN

                    delete from ApplicationReportEntity
                    delete from RolesReport
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152407_ChangeReportUILabelTableNameWithApps')
BEGIN
    ALTER TABLE [RolesReport] DROP CONSTRAINT [FK_RolesReport_Roles_RoleEntityId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152407_ChangeReportUILabelTableNameWithApps')
BEGIN
    DROP INDEX [IX_RolesReport_RoleEntityId] ON [RolesReport];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152407_ChangeReportUILabelTableNameWithApps')
BEGIN
    DECLARE @var11 sysname;
    SELECT @var11 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RolesReport]') AND [c].[name] = N'RoleEntityId');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [RolesReport] DROP CONSTRAINT [' + @var11 + '];');
    ALTER TABLE [RolesReport] DROP COLUMN [RoleEntityId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152407_ChangeReportUILabelTableNameWithApps')
BEGIN
    ALTER TABLE [ApplicationReportEntity] ADD [ReportEntityId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152407_ChangeReportUILabelTableNameWithApps')
BEGIN
exec sp_executesql N'
    CREATE INDEX [IX_RolesReport_ReportId] ON [RolesReport] ([ReportId]);'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152407_ChangeReportUILabelTableNameWithApps')
BEGIN
exec sp_executesql N'
    CREATE INDEX [IX_RolesReport_RoleId] ON [RolesReport] ([RoleId]);'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152407_ChangeReportUILabelTableNameWithApps')
BEGIN
exec sp_executesql N'
    CREATE INDEX [IX_ApplicationReportEntity_ReportEntityId] ON [ApplicationReportEntity] ([ReportEntityId]);'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152407_ChangeReportUILabelTableNameWithApps')
BEGIN
    ALTER TABLE [ApplicationReportEntity] ADD CONSTRAINT [FK_ApplicationReportEntity_Reports_ReportEntityId] FOREIGN KEY ([ReportEntityId]) REFERENCES [Reports] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152407_ChangeReportUILabelTableNameWithApps')
BEGIN
    ALTER TABLE [RolesReport] ADD CONSTRAINT [FK_RolesReport_Reports_ReportId] FOREIGN KEY ([ReportId]) REFERENCES [Reports] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152407_ChangeReportUILabelTableNameWithApps')
BEGIN
    ALTER TABLE [RolesReport] ADD CONSTRAINT [FK_RolesReport_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152407_ChangeReportUILabelTableNameWithApps')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220512152407_ChangeReportUILabelTableNameWithApps', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512152849_DeleteReportsRelationalTablesData')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220512152849_DeleteReportsRelationalTablesData', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512154353_AddMissingRefWithReports')
BEGIN
    ALTER TABLE [ApplicationReportEntity] DROP CONSTRAINT [FK_ApplicationReportEntity_Reports_ReportEntityId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512154353_AddMissingRefWithReports')
BEGIN
    DROP INDEX [IX_ApplicationReportEntity_ReportEntityId] ON [ApplicationReportEntity];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512154353_AddMissingRefWithReports')
BEGIN
    DECLARE @var12 sysname;
    SELECT @var12 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ApplicationReportEntity]') AND [c].[name] = N'ReportEntityId');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [ApplicationReportEntity] DROP CONSTRAINT [' + @var12 + '];');
    ALTER TABLE [ApplicationReportEntity] DROP COLUMN [ReportEntityId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512154353_AddMissingRefWithReports')
BEGIN
exec sp_executesql N'
    CREATE INDEX [IX_ApplicationReportEntity_ReportId] ON [ApplicationReportEntity] ([ReportId]);'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512154353_AddMissingRefWithReports')
BEGIN
    ALTER TABLE [ApplicationReportEntity] ADD CONSTRAINT [FK_ApplicationReportEntity_Reports_ReportId] FOREIGN KEY ([ReportId]) REFERENCES [Reports] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512154353_AddMissingRefWithReports')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220512154353_AddMissingRefWithReports', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512220747_UpdateColumnlenghts')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD [ReportHeader1] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512220747_UpdateColumnlenghts')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD [ReportHeader2] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512220747_UpdateColumnlenghts')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD [ReportHeader3] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512220747_UpdateColumnlenghts')
BEGIN
    DECLARE @var13 sysname;
    SELECT @var13 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ReportType]') AND [c].[name] = N'Type');
    IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [ReportType] DROP CONSTRAINT [' + @var13 + '];');
    ALTER TABLE [ReportType] ALTER COLUMN [Type] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512220747_UpdateColumnlenghts')
BEGIN
    DECLARE @var14 sysname;
    SELECT @var14 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Reports]') AND [c].[name] = N'ReportName');
    IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [Reports] DROP CONSTRAINT [' + @var14 + '];');
    ALTER TABLE [Reports] ALTER COLUMN [ReportName] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512220747_UpdateColumnlenghts')
BEGIN
    DECLARE @var15 sysname;
    SELECT @var15 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Reports]') AND [c].[name] = N'ReportMenuName');
    IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [Reports] DROP CONSTRAINT [' + @var15 + '];');
    ALTER TABLE [Reports] ALTER COLUMN [ReportMenuName] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512220747_UpdateColumnlenghts')
BEGIN
    DECLARE @var16 sysname;
    SELECT @var16 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Reports]') AND [c].[name] = N'Description');
    IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [Reports] DROP CONSTRAINT [' + @var16 + '];');
    ALTER TABLE [Reports] ALTER COLUMN [Description] nvarchar(100) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512220747_UpdateColumnlenghts')
BEGIN
    DECLARE @var17 sysname;
    SELECT @var17 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Reports]') AND [c].[name] = N'DataSourceName');
    IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [Reports] DROP CONSTRAINT [' + @var17 + '];');
    ALTER TABLE [Reports] ALTER COLUMN [DataSourceName] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220512220747_UpdateColumnlenghts')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220512220747_UpdateColumnlenghts', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513054954_addFieldsToOrganization')
BEGIN
    DECLARE @var18 sysname;
    SELECT @var18 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonOrganizations]') AND [c].[name] = N'ReportHeader3');
    IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonOrganizations] DROP CONSTRAINT [' + @var18 + '];');
    ALTER TABLE [tblCommonOrganizations] ALTER COLUMN [ReportHeader3] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513054954_addFieldsToOrganization')
BEGIN
    DECLARE @var19 sysname;
    SELECT @var19 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonOrganizations]') AND [c].[name] = N'ReportHeader2');
    IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonOrganizations] DROP CONSTRAINT [' + @var19 + '];');
    ALTER TABLE [tblCommonOrganizations] ALTER COLUMN [ReportHeader2] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513054954_addFieldsToOrganization')
BEGIN
    DECLARE @var20 sysname;
    SELECT @var20 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonOrganizations]') AND [c].[name] = N'ReportHeader1');
    IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonOrganizations] DROP CONSTRAINT [' + @var20 + '];');
    ALTER TABLE [tblCommonOrganizations] ALTER COLUMN [ReportHeader1] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513054954_addFieldsToOrganization')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD [FilePath] nvarchar(256) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513054954_addFieldsToOrganization')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220513054954_addFieldsToOrganization', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513060101_chngXmlContentLength')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220513060101_chngXmlContentLength', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513063133_CreateServicePointActivationHistoryTable')
BEGIN
    CREATE TABLE [tblCommonServicePointActivationHistories] (
        [Id] int NOT NULL IDENTITY,
        [ServicePointId] int NOT NULL,
        [CurrentState] bit NOT NULL,
        [Since] bigint NOT NULL,
        [Until] bigint NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonServicePointActivationHistories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tblCommonServicePointActivationHistories_tblCommonServicePoints_ServicePointId] FOREIGN KEY ([ServicePointId]) REFERENCES [tblCommonServicePoints] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513063133_CreateServicePointActivationHistoryTable')
BEGIN
    CREATE INDEX [IX_tblCommonServicePointActivationHistories_ServicePointId] ON [tblCommonServicePointActivationHistories] ([ServicePointId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513063133_CreateServicePointActivationHistoryTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220513063133_CreateServicePointActivationHistoryTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513094058_SeedingServicePointStateColumn')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513094058_SeedingServicePointStateColumn')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (142, 20, N'state', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513094058_SeedingServicePointStateColumn')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513094058_SeedingServicePointStateColumn')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513094058_SeedingServicePointStateColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220513094058_SeedingServicePointStateColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513100344_SeedingAdminReportsColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513100344_SeedingAdminReportsColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (143, 32, N'reportMenuName', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513100344_SeedingAdminReportsColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (144, 32, N'isActivated', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513100344_SeedingAdminReportsColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (145, 32, N'reportType.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513100344_SeedingAdminReportsColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513100344_SeedingAdminReportsColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513100344_SeedingAdminReportsColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220513100344_SeedingAdminReportsColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513103228_RenameReportTypeToName')
BEGIN
    EXEC sp_rename N'[ReportType].[Type]', N'Name', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513103228_RenameReportTypeToName')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220513103228_RenameReportTypeToName', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513132759_RemovingActivationDateColumnFromSP')
BEGIN
    DECLARE @var21 sysname;
    SELECT @var21 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonServicePoints]') AND [c].[name] = N'ActivationDate');
    IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonServicePoints] DROP CONSTRAINT [' + @var21 + '];');
    ALTER TABLE [tblCommonServicePoints] DROP COLUMN [ActivationDate];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220513132759_RemovingActivationDateColumnFromSP')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220513132759_RemovingActivationDateColumnFromSP', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220516085306_AddingStableColumnInHolidayProfileDetail')
BEGIN
    ALTER TABLE [tblCommonHolidayProfilesDetail] ADD [Stable] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220516085306_AddingStableColumnInHolidayProfileDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220516085306_AddingStableColumnInHolidayProfileDetail', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220516101645_AddingIsActivatedColumnInServicePoint')
BEGIN
    ALTER TABLE [tblCommonServicePoints] ADD [IsActivated] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220516101645_AddingIsActivatedColumnInServicePoint')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220516101645_AddingIsActivatedColumnInServicePoint', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220517062918_UpdatingDataSourceName')
BEGIN

                        update [screenColumns] set ColumnName = 'dataSourceName' where ColumnName = 'dataSource.dataSourceName' and ScreenId = 32
                 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220517062918_UpdatingDataSourceName')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220517062918_UpdatingDataSourceName', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519094137_ChangedRelationshipOfReportTypes')
BEGIN
    DROP INDEX [IX_Reports_ReportTypeId] ON [Reports];
END;
GO

--IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519094137_ChangedRelationshipOfReportTypes')
--BEGIN
--    DECLARE @var22 sysname;
--    SELECT @var22 = [d].[name]
--    FROM [sys].[default_constraints] [d]
--    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
--    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ReportType]') AND [c].[name] = N'Type');
--    IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [ReportType] DROP CONSTRAINT [' + @var22 + '];');
--    ALTER TABLE [ReportType] DROP COLUMN [Type];
--END;
--GO

--IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519094137_ChangedRelationshipOfReportTypes')
--BEGIN
--    ALTER TABLE [tblCommonOrganizations] ADD [FilePath] nvarchar(256) NULL;
--END;
--GO

--IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519094137_ChangedRelationshipOfReportTypes')
--BEGIN
--    ALTER TABLE [tblCommonOrganizations] ADD [ReportHeader1] nvarchar(50) NULL;
--END;
--GO

--IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519094137_ChangedRelationshipOfReportTypes')
--BEGIN
--    ALTER TABLE [tblCommonOrganizations] ADD [ReportHeader2] nvarchar(50) NULL;
--END;
--GO

--IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519094137_ChangedRelationshipOfReportTypes')
--BEGIN
--    ALTER TABLE [tblCommonOrganizations] ADD [ReportHeader3] nvarchar(50) NULL;
--END;
--GO

--IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519094137_ChangedRelationshipOfReportTypes')
--BEGIN
--    ALTER TABLE [ReportType] ADD [Name] nvarchar(50) NULL;
--END;
--GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519094137_ChangedRelationshipOfReportTypes')
BEGIN
    DECLARE @var23 sysname;
    SELECT @var23 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Reports]') AND [c].[name] = N'ReportName');
    IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [Reports] DROP CONSTRAINT [' + @var23 + '];');
    ALTER TABLE [Reports] ALTER COLUMN [ReportName] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519094137_ChangedRelationshipOfReportTypes')
BEGIN
    DECLARE @var24 sysname;
    SELECT @var24 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Reports]') AND [c].[name] = N'ReportMenuName');
    IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [Reports] DROP CONSTRAINT [' + @var24 + '];');
    ALTER TABLE [Reports] ALTER COLUMN [ReportMenuName] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519094137_ChangedRelationshipOfReportTypes')
BEGIN
    DECLARE @var25 sysname;
    SELECT @var25 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Reports]') AND [c].[name] = N'Description');
    IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [Reports] DROP CONSTRAINT [' + @var25 + '];');
    ALTER TABLE [Reports] ALTER COLUMN [Description] nvarchar(100) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519094137_ChangedRelationshipOfReportTypes')
BEGIN
    DECLARE @var26 sysname;
    SELECT @var26 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Reports]') AND [c].[name] = N'DataSourceName');
    IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [Reports] DROP CONSTRAINT [' + @var26 + '];');
    ALTER TABLE [Reports] ALTER COLUMN [DataSourceName] nvarchar(50) NULL;
END;
GO

--IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519094137_ChangedRelationshipOfReportTypes')
--BEGIN
--exec sp_executesql N'
--    CREATE INDEX [IX_Reports_ReportTypeId] ON [Reports] ([ReportTypeId]);'
--END;
--GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519094137_ChangedRelationshipOfReportTypes')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220519094137_ChangedRelationshipOfReportTypes', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519123525_UpdatingMachinedotnameInScreenColumn')
BEGIN

                        update [screenColumns] set ColumnName = 'machine.serialNumber' where ColumnName = 'machine.name' and ScreenId = 29
                        update [screenColumns] set ColumnName = 'machine.serialNumber' where ColumnName = 'machine.name' and ScreenId = 20

                 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220519123525_UpdatingMachinedotnameInScreenColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220519123525_UpdatingMachinedotnameInScreenColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523061324_AddingDateFormatIdColumnInOrg')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD [DateFormatId] int NOT NULL DEFAULT 1;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523061324_AddingDateFormatIdColumnInOrg')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220523061324_AddingDateFormatIdColumnInOrg', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523062927_SeedingDateFormatIdColumnInScreenColumn')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523062927_SeedingDateFormatIdColumnInScreenColumn')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (146, 6, N'dateFormatId', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523062927_SeedingDateFormatIdColumnInScreenColumn')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523062927_SeedingDateFormatIdColumnInScreenColumn')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523062927_SeedingDateFormatIdColumnInScreenColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220523062927_SeedingDateFormatIdColumnInScreenColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523075204_RemovingDateFormatIdColumnInOrg')
BEGIN
    DECLARE @var27 sysname;
    SELECT @var27 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonOrganizations]') AND [c].[name] = N'DateFormatId');
    IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonOrganizations] DROP CONSTRAINT [' + @var27 + '];');
    ALTER TABLE [tblCommonOrganizations] DROP COLUMN [DateFormatId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523075204_RemovingDateFormatIdColumnInOrg')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220523075204_RemovingDateFormatIdColumnInOrg', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523081007_CraeatingDateFormatTbl')
BEGIN
    CREATE TABLE [tblCommonDateFormates] (
        [Id] int NOT NULL IDENTITY,
        [Format] nvarchar(50) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonDateFormates] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523081007_CraeatingDateFormatTbl')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220523081007_CraeatingDateFormatTbl', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523081222_SeedingInDateFormatTbl')
BEGIN

    SET IDENTITY_INSERT [dbo].[tblCommonDateFormates] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523081222_SeedingInDateFormatTbl')
BEGIN
    INSERT [dbo].[tblCommonDateFormates] ([Id]
          ,[Format]
          ,[IsActive]
          ,[CreatedAt]
          ,[UpdatedAt]) VALUES 
    (1, N'dd/MM/yyyy', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523081222_SeedingInDateFormatTbl')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblCommonDateFormates] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523081222_SeedingInDateFormatTbl')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220523081222_SeedingInDateFormatTbl', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523081919_MakingRealtionOfOrganizationWithDateFormat')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD [DateFormatId] int NOT NULL DEFAULT 1;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523081919_MakingRealtionOfOrganizationWithDateFormat')
BEGIN
exec sp_executesql N'
    CREATE INDEX [IX_tblCommonOrganizations_DateFormatId] ON [tblCommonOrganizations] ([DateFormatId]);'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523081919_MakingRealtionOfOrganizationWithDateFormat')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD CONSTRAINT [FK_tblCommonOrganizations_tblCommonDateFormates_DateFormatId] FOREIGN KEY ([DateFormatId]) REFERENCES [tblCommonDateFormates] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523081919_MakingRealtionOfOrganizationWithDateFormat')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220523081919_MakingRealtionOfOrganizationWithDateFormat', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523123745_CreatingThousandsSeparatorsTable')
BEGIN
    CREATE TABLE [tblCommonThousandSeparators] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NULL,
        [Separator] nvarchar(50) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonThousandSeparators] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523123745_CreatingThousandsSeparatorsTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220523123745_CreatingThousandsSeparatorsTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523124307_SeedingInThousandsSeparatorsTable')
BEGIN

    SET IDENTITY_INSERT [dbo].[tblCommonThousandSeparators] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523124307_SeedingInThousandsSeparatorsTable')
BEGIN
    INSERT [dbo].[tblCommonThousandSeparators] ([Id]
          ,[Name]
          ,[Separator]
          ,[IsActive]
          ,[CreatedAt]
          ,[UpdatedAt]) VALUES 
    (1, N'dot',N'.', 1, 0, 0),
    (2, N'comma',N',', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523124307_SeedingInThousandsSeparatorsTable')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblCommonThousandSeparators] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523124307_SeedingInThousandsSeparatorsTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220523124307_SeedingInThousandsSeparatorsTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523130220_SeedingInDateFormatTbl1')
BEGIN

    SET IDENTITY_INSERT [dbo].[tblCommonDateFormates] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523130220_SeedingInDateFormatTbl1')
BEGIN
    INSERT [dbo].[tblCommonDateFormates] ([Id]
          ,[Format]
          ,[IsActive]
          ,[CreatedAt]
          ,[UpdatedAt]) VALUES 
    (2, N'MM/dd/yyyy', 1, 0, 0)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523130220_SeedingInDateFormatTbl1')
BEGIN
    SET IDENTITY_INSERT [dbo].[tblCommonDateFormates] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523130220_SeedingInDateFormatTbl1')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220523130220_SeedingInDateFormatTbl1', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523130450_UpdateDateFormatIdColumnInScreenColumn')
BEGIN

                        update [screenColumns] set ColumnName = 'dateFormat.format' where ColumnName = 'dateFormatId' and ScreenId = 6

                 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523130450_UpdateDateFormatIdColumnInScreenColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220523130450_UpdateDateFormatIdColumnInScreenColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523132147_MakingThousandSeparatorRelationWithOrganization')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD [ThousandSeparatorId] int NOT NULL DEFAULT 1;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523132147_MakingThousandSeparatorRelationWithOrganization')
BEGIN
exec sp_executesql N'
    CREATE INDEX [IX_tblCommonOrganizations_ThousandSeparatorId] ON [tblCommonOrganizations] ([ThousandSeparatorId]);'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523132147_MakingThousandSeparatorRelationWithOrganization')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD CONSTRAINT [FK_tblCommonOrganizations_tblCommonThousandSeparators_ThousandSeparatorId] FOREIGN KEY ([ThousandSeparatorId]) REFERENCES [tblCommonThousandSeparators] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523132147_MakingThousandSeparatorRelationWithOrganization')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220523132147_MakingThousandSeparatorRelationWithOrganization', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523133027_SeedingThousandSeparatorIdColumnInScreenColumn')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523133027_SeedingThousandSeparatorIdColumnInScreenColumn')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (147, 6, N'thousandSeparator.name', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523133027_SeedingThousandSeparatorIdColumnInScreenColumn')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523133027_SeedingThousandSeparatorIdColumnInScreenColumn')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220523133027_SeedingThousandSeparatorIdColumnInScreenColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220523133027_SeedingThousandSeparatorIdColumnInScreenColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220524110443_CreatingLocalizationTable')
BEGIN
    CREATE TABLE [tblCommonLocalizations] (
        [Id] int NOT NULL IDENTITY,
        [English] nvarchar(500) NULL,
        [Greek] nvarchar(500) NULL,
        [Spanish] nvarchar(500) NULL,
        [IsActive] bit NULL,
        [CreatedAt] bigint NOT NULL,
        [UpdatedAt] bigint NOT NULL,
        CONSTRAINT [PK_tblCommonLocalizations] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220524110443_CreatingLocalizationTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220524110443_CreatingLocalizationTable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525084939_AddingTranslationScreen')
BEGIN

                    SET IDENTITY_INSERT [dbo].[Screens] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525084939_AddingTranslationScreen')
BEGIN
exec sp_executesql N'
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ApplicationId]) 
                    VALUES (33, N''translation'', 1, 0, 0, 1)'
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525084939_AddingTranslationScreen')
BEGIN
    SET IDENTITY_INSERT [dbo].[Screens] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525084939_AddingTranslationScreen')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220525084939_AddingTranslationScreen', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525091845_AddingColumnsInLocalization')
BEGIN
    ALTER TABLE [tblCommonLocalizations] ADD [IsConfigurationalData] bit NOT NULL DEFAULT CAST(1 AS bit);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525091845_AddingColumnsInLocalization')
BEGIN
    ALTER TABLE [tblCommonLocalizations] ADD [Key] nvarchar(500) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525091845_AddingColumnsInLocalization')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220525091845_AddingColumnsInLocalization', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525092206_SeedingKeyEqualToEnglish')
BEGIN
exec sp_executesql N'
                    UPDATE [dbo].[tblCommonLocalizations]
                    SET    [Key] = [English];'
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525092206_SeedingKeyEqualToEnglish')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220525092206_SeedingKeyEqualToEnglish', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525092658_SeedingTranslationScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525092658_SeedingTranslationScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (148, 33, N'english', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525092658_SeedingTranslationScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (149, 33, N'greek', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525092658_SeedingTranslationScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (150, 33, N'spanish', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525092658_SeedingTranslationScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525092658_SeedingTranslationScreenColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525092658_SeedingTranslationScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220525092658_SeedingTranslationScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525101736_SeedingStaticTranslations')
BEGIN

        INSERT [CommonFoundation].[dbo].[tblCommonLocalizations] ([Key]
                                  ,[English]
                                  ,[Greek]
                                  ,[IsActive]
                                  ,[CreatedAt]
                                  ,[UpdatedAt]
                                  ,[IsConfigurationalData]) VALUES 
                ('testing',' Hello in EN',' Hello in EL',1,0,0,0),
    ('dd/mm/yyyy','DD/MM/YYYY','HH/MM/EEEE',1,0,0,0),
    ('mm/dd/yyyy', 'MM/DD/YYYY', 'MM/HH/EEEE', 1, 0, 0, 0),
    ('sp_ code', ' SP Code', '', 1, 0, 0, 0),
    ('account_number', ' Account Number', ' Αριθμός λογαριασμού', 1, 0, 0, 0),
    ('actions', ' Actions', ' Ενέργειες', 1, 0, 0, 0),
    ('activation', ' Activation', ' Ενεργοποίηση', 1, 0, 0, 0),
    ('activation_date', ' Activation Date', ' Ημερομηνία ενεργοποίησης', 1, 0, 0, 0),
    ('activation_history', ' Activation History', ' Ιστορικό ενεργοποίησης', 1, 0, 0, 0),
    ('active', ' Active', ' Ενεργός', 1, 0, 0, 0),
    ('active_report', ' Active Report', ' Ενεργή αναφορά', 1, 0, 0, 0),
    ('add', ' Add', ' Προσθήκη', 1, 0, 0, 0),
    ('add_comment', ' Add Comment', ' Προσθήκη σχολίου', 1, 0, 0, 0),
    ('add_favorites', ' Add to Favorites', ' Προσθήκη στα αγαπημένα', 1, 0, 0, 0),
    ('add_new', ' Add New', ' Προσθεσε νεο', 1, 0, 0, 0),
    ('add_schedule', ' Add Schedule', ' Προσθήκη προγράμματος', 1, 0, 0, 0),
    ('add_to_dashboard', ' Add To Dashboard', ' Προσθήκη στον πίνακα ελέγχου', 1, 0, 0, 0),
    ('added_to_dashboard', ' Added to dashboard', ' Προστέθηκε στον πίνακα ελέγχου', 1, 0, 0, 0),
    ('additional_data', ' Additional Data', ' Πρόσθετα Δεδομένα', 1, 0, 0, 0),
    ('address', ' Address', ' Διεύθυνση', 1, 0, 0, 0),
    ('admin', ' Admin', ' διαχειριστής', 1, 0, 0, 0),
    ('all', ' All', ' Ολα', 1, 0, 0, 0),
    ('all_comment', ' All Comment', ' Όλα τα σχόλια', 1, 0, 0, 0),
    ('all_data', ' All Data', ' Ολα τα δεδομένα', 1, 0, 0, 0),
    ('all_fine', ' All fine', ' Ολα καλά', 1, 0, 0, 0),
    ('all_messages', ' All Messages', ' Όλα τα μηνύματα', 1, 0, 0, 0),
    ('allMessages', ' All Messages', ' Όλα τα μηνύματα', 1, 0, 0, 0),
    ('already_associated_service_points', ' Already Associated Service Points', ' Ήδη συσχετισμένα σημεία εξυπηρέτησης', 1, 0, 0, 0),
    ('amount', ' Amount', ' Ποσό', 1, 0, 0, 0),
    ('application', ' Application', ' Εφαρμογή', 1, 0, 0, 0),
    ('applications', ' Applications', ' Εφαρμογές', 1, 0, 0, 0),
    ('applied_categories', ' Applied Categories', ' Εφαρμοσμένες κατηγορίες', 1, 0, 0, 0),
    ('applied_messages', ' Applied Messages', ' Εφαρμοσμένα μηνύματα', 1, 0, 0, 0),
    ('apply_filter', ' Apply Filter', ' Εφαρμογή φίλτρου', 1, 0, 0, 0),
    ('aps_number', ' APS Number', ' Αριθμός APS', 1, 0, 0, 0),
    ('are_selected', ' item(s) on this page are selected', ' επιλέγονται στοιχεία σε αυτήν τη σελίδα', 1, 0, 0, 0),
    ('area_name', ' Area Name', ' Όνομα περιοχής', 1, 0, 0, 0),
    ('areas', ' Areas', ' Περιοχές', 1, 0, 0, 0),
    ('associated_entity', ' Some item(s) associated with other entity', ' Κάποια στοιχεία που σχετίζονται με άλλη οντότητα', 1, 0, 0, 0),
    ('associated_global_message', ' Associated Global Message', ' Συσχετισμένο παγκόσμιο μήνυμα', 1, 0, 0, 0),
    ('audit', ' Audit', ' Ελεγχος', 1, 0, 0, 0),
    ('author', ' Author', ' Συγγραφέας', 1, 0, 0, 0),
    ('branch', ' Branch', ' Κλαδί', 1, 0, 0, 0),
    ('branches', ' Branches', ' Κλαδια δεντρου', 1, 0, 0, 0),
    ('bulk_add', ' Bulk Add', ' Μαζική προσθήκη', 1, 0, 0, 0),
    ('bulk_edit', ' Bulk Edit', ' Μαζική επεξεργασία', 1, 0, 0, 0),
    ('business_director', ' Business Director', ' Διευθυντής Επιχειρήσεων', 1, 0, 0, 0),
    ('businessDirectorTab', ' Business Director', ' Διευθυντής Επιχειρήσεων', 1, 0, 0, 0),
    ('calculate_messages', ' Calculate Messages', ' Υπολογισμός μηνυμάτων', 1, 0, 0, 0),
    ('cancel', ' Cancel', ' Ματαίωση', 1, 0, 0, 0),
    ('catalogue_configuration', ' Monitoring Catalogue', ' Παρακολούθηση καταλόγου', 1, 0, 0, 0),
    ('catalogue_configurations', ' Monitoring Catalogues', '', 1, 0, 0, 0),
    ('catalogue_message_configuration', ' Source Message', ' Πηγή μηνύματος', 1, 0, 0, 0),
    ('catalogue_message_configurations', ' Source Messages', ' Πηγή Μηνύματα', 1, 0, 0, 0),
    ('catalogue_name', ' Catalogue Name', ' Όνομα καταλόγου', 1, 0, 0, 0),
    ('catalogueConfiguration', ' Monitoring Catalogue', ' Κατάλογος παρακολούθησης', 1, 0, 0, 0),
    ('catalogueConfigurations', ' Monitoring Catalogues', ' Παρακολούθηση καταλόγων', 1, 0, 0, 0),
    ('change_parent', ' Change Parent', ' Αλλαγή γονέα', 1, 0, 0, 0),
    ('change_password', ' Change Password', ' Άλλαξε κωδικό', 1, 0, 0, 0),
    ('change_view', ' Change View', ' Αλλαξε θέα', 1, 0, 0, 0),
    ('changed_columns', ' Changed Columns', ' Άλλαξαν στήλες', 1, 0, 0, 0),
    ('choose_color', ' Choose Color', ' Επιλογή χρώματος', 1, 0, 0, 0),
    ('cities', ' Cities', ' Πόλεις', 1, 0, 0, 0),
    ('city', ' City', ' Πόλη', 1, 0, 0, 0),
    ('city_name', ' City Name', ' Ονομα Πόλης', 1, 0, 0, 0),
    ('clear_selection', ' Clear Selection', ' Καθαρή επιλογή', 1, 0, 0, 0),
    ('close_tree', ' Collapse All', ' Σύμπτυξη όλων', 1, 0, 0, 0),
    ('closing_message', ' Closing Message', ' Κλείσιμο μηνύματος', 1, 0, 0, 0),
    ('code', ' Code', ' Κωδικός', 1, 0, 0, 0),
    ('color', ' Color', ' Χρώμα', 1, 0, 0, 0),
    ('columns', ' Columns', ' Στήλες', 1, 0, 0, 0),
    ('comment', ' Comment', ' Σχόλιο', 1, 0, 0, 0),
    ('common_foundation', ' Common Foundation', ' Κοινό Ίδρυμα', 1, 0, 0, 0),
    ('commonFoundationTab', ' Common Foundation', ' Κοινό Ίδρυμα', 1, 0, 0, 0),
    ('computer_name', ' Computer Name', ' Όνομα υπολογιστή', 1, 0, 0, 0),
    ('condensed', ' Condensed', ' Συμπυκνωμένο', 1, 0, 0, 0),
    ('condensed_view', ' Condensed View', ' Συμπυκνωμένη προβολή', 1, 0, 0, 0),
    ('configuration', ' Configuration', ' Διαμόρφωση', 1, 0, 0, 0),
    ('confirm_changes', ' Confirm Changes', ' Επιβεβαίωση αλλαγών', 1, 0, 0, 0),
    ('confirm_password', ' Confirm Password', ' Επιβεβαίωση Κωδικού', 1, 0, 0, 0),
    ('console', ' Console', ' Κονσόλα', 1, 0, 0, 0),
    ('consoles', ' Consoles', ' Κονσόλες', 1, 0, 0, 0),
    ('CONTAINS', ' CONTAINS', ' Περιέχει', 1, 0, 0, 0),
    ('counties', ' Counties', ' Νομοί', 1, 0, 0, 0),
    ('countries', ' Countries', ' Χώρες', 1, 0, 0, 0),
    ('country', ' Country', ' Χώρα', 1, 0, 0, 0),
    ('country_name', ' Country Name', ' Ονομα χώρας', 1, 0, 0, 0),
    ('critical', ' Critical', ' κρίσιμο', 1, 0, 0, 0),
    ('critical_service', ' Critical Service', ' Κρίσιμη υπηρεσία', 1, 0, 0, 0),
    ('CURRENT_MONTH', ' CURRENT MONTH', ' ΤΡΕΧΟΝΤΟΣ ΜΗΝΑΣ', 1, 0, 0, 0),
    ('current_state', ' Current State', ' Τρέχουσα κατάσταση', 1, 0, 0, 0),
    ('CURRENT_WEEK', ' CURRENT WEEK', ' ΤΡΕΧΟΝΤΑΣ ΕΒΔΟΜΑΔΑ', 1, 0, 0, 0),
    ('CURRENT_YEAR', ' CURRENT YEAR', ' ΤΡΕΧΟΝΤΟ ΕΤΟΣ', 1, 0, 0, 0),
    ('custom', ' Custom', ' Εθιμο', 1, 0, 0, 0),
    ('dashboard', ' Dashboard', ' Ταμπλό', 1, 0, 0, 0),
    ('data_source', ' Data Source', ' Πηγή δεδομένων', 1, 0, 0, 0),
    ('date', ' Date', ' Ημερομηνία', 1, 0, 0, 0),
    ('date_and_time', ' Date and Time', ' Ημερομηνία και ώρα', 1, 0, 0, 0),
    ('date_format', ' Date Format', ' Μορφή ημερομηνίας', 1, 0, 0, 0),
    ('day', ' Day', ' Ημέρα', 1, 0, 0, 0),
    ('default_application', ' Default Application', '', 1, 0, 0, 0),
    ('delete', ' Delete', ' Διαγράφω', 1, 0, 0, 0),
    ('delete_msg', ' Are you sure to delete this item ?', ' Είστε βέβαιοι ότι θα διαγράψετε αυτό το στοιχείο?', 1, 0, 0, 0),
    ('delete_success', ' Deleted Successfully.', ' Διαγράφηκε με επιτυχία.', 1, 0, 0, 0),
    ('description', ' Description', ' Περιγραφή', 1, 0, 0, 0),
    ('detail', ' Detail', ' Λεπτομέρεια', 1, 0, 0, 0),
    ('detail_of_service_points', ' Detail of Service Points', ' Λεπτομέρειες σημείων εξυπηρέτησης', 1, 0, 0, 0),
    ('detailed', ' Detailed', ' Λεπτομερής', 1, 0, 0, 0),
    ('detailed_transactions', ' Detailed Transactions', ' Αναλυτικές Συναλλαγές', 1, 0, 0, 0),
    ('detailed_view', ' Detailed View', ' Λεπτομερής προβολή', 1, 0, 0, 0),
    ('down', ' Down', ' Κάτω', 1, 0, 0, 0),
    ('download', ' Download', ' Λήψη', 1, 0, 0, 0),
    ('duplicate', ' Duplicate', ' Αντίγραφο', 1, 0, 0, 0),
    ('duplicate_value_exist', 'The item(s) cannot be add because duplicate value exist', 'Τα στοιχεία δεν μπορούν να προστεθούν επειδή υπάρχει διπλότυπη τιμή', 1, 0, 0, 0),
    ('edit', ' Edit', ' Επεξεργασία', 1, 0, 0, 0),
    ('element', ' Element', ' Στοιχείο', 1, 0, 0, 0),
    ('elements', ' Elements', ' Στοιχεία', 1, 0, 0, 0),
    ('email', ' Email', ' ΗΛΕΚΤΡΟΝΙΚΗ ΔΙΕΥΘΥΝΣΗ', 1, 0, 0, 0),
    ('email_is_invalid', ' Email is invalid.', ' Μη έγκυρη διεύθυνση e-mail.', 1, 0, 0, 0),
    ('email_is_taken', ' Email is already taken.', ' Το email υπάρχει ήδη.', 1, 0, 0, 0),
    ('email_msg', ' Are you sure to send Verification Email ?', ' Είστε βέβαιοι ότι θα στείλετε το Email επαλήθευσης;', 1, 0, 0, 0),
    ('email_not_found', ' Email address not found.', ' Η διεύθυνση email δεν βρέθηκε.', 1, 0, 0, 0),
    ('email_not_verified', ' Email address is not verified.', ' Η διεύθυνση email δεν έχει επαληθευτεί.', 1, 0, 0, 0),
    ('email_send', ' Email Sent Successfully.', ' Αποστολή email με επιτυχία.', 1, 0, 0, 0),
    ('email_sent_failure', ' Unable to send email confirmation link.', 'Δεν είναι δυνατή η αποστολή του συνδέσμου επιβεβαίωσης ηλεκτρονικού ταχυδρομείου.', 1, 0, 0, 0),
    ('email_sent_success', ' Email confirmation link sent successfully.', ' Ο σύνδεσμος επιβεβαίωσης email στάλθηκε με επιτυχία.', 1, 0, 0, 0),
    ('email_verification', ' Email Verification', ' Επαλήθευση email', 1, 0, 0, 0),
    ('end_date', ' End Date', ' Ημερομηνία λήξης', 1, 0, 0, 0),
    ('end_date_must_be_greaterthan_start_date', 'End date must be greater than Start date.', 'Η ημερομηνία λήξης πρέπει να είναι μεγαλύτερη από την ημερομηνία έναρξης.', 1, 0, 0, 0),
    ('end_time', ' End Time', ' Τέλος χρόνου', 1, 0, 0, 0),
    ('EQUALS', ' EQUALS', ' Ισούται', 1, 0, 0, 0),
    ('error', ' Error', ' Σφάλμα', 1, 0, 0, 0),
    ('event_started', ' Event Started', ' Η εκδήλωση ξεκίνησε', 1, 0, 0, 0),
    ('event_stopped', ' Event Stopped', ' Η εκδήλωση σταμάτησε', 1, 0, 0, 0),
    ('excel', ' Excel', ' Προέχω', 1, 0, 0, 0),
    ('export', ' Export', ' Εξαγωγή', 1, 0, 0, 0),
    ('export_type', ' Export Type', ' Τύπος εξαγωγής', 1, 0, 0, 0),
    ('fax', ' Fax', ' Φαξ', 1, 0, 0, 0),
    ('filler2', ' Filler 2', ' Γεμιστικό 2', 1, 0, 0, 0),
    ('filter', ' Filter', ' Φίλτρο', 1, 0, 0, 0),
    ('first_name', ' First Name', ' Ονομα', 1, 0, 0, 0),
    ('forgot', ' Forgot', ' Ξέχασα', 1, 0, 0, 0),
    ('forgot_password', ' forgot password?', ' Ξεχάσατε τον κωδικό σας;', 1, 0, 0, 0),
    ('foundation', ' Foundation', '', 1, 0, 0, 0),
    ('foundation_privileges', ' CF Privileges', ' Προνόμια CF', 1, 0, 0, 0),
    ('from_date', ' From Date', ' Από την ημερομηνία', 1, 0, 0, 0),
    ('full_control', ' FULL CONTROL', ' ΠΛΗΡΗΣ ΕΛΕΓΧΟΣ', 1, 0, 0, 0),
    ('gender', ' Gender', ' Γένος', 1, 0, 0, 0),
    ('general', ' General', ' Γενικός', 1, 0, 0, 0),
    ('geographical_dept', ' Geographical Department', ' Γεωγραφικό Τμήμα', 1, 0, 0, 0),
    ('global_categories', ' Global Categories', ' Παγκόσμιες Κατηγορίες', 1, 0, 0, 0),
    ('global_category', ' Global Category', ' Παγκόσμια κατηγορία', 1, 0, 0, 0),
    ('global_message', ' Global Message', ' Παγκόσμιο μήνυμα', 1, 0, 0, 0),
    ('global_message_code', ' Global Message Code', ' Κωδικός παγκόσμιου μηνύματος', 1, 0, 0, 0),
    ('global_message_description', ' Global Message Description', ' Περιγραφή καθολικού μηνύματος', 1, 0, 0, 0),
    ('global_messages', ' Global Messages', ' Παγκόσμια μηνύματα', 1, 0, 0, 0),
    ('globalCategory', ' Global Category', ' Παγκόσμια κατηγορία', 1, 0, 0, 0),
    ('globalCode', ' Global Code', ' Παγκόσμιος Κώδικας', 1, 0, 0, 0),
    ('GlobalMessages', ' Global Messages', ' Παγκόσμια μηνύματα', 1, 0, 0, 0),
    ('globalMessages', ' Global Messages', ' Παγκόσμια μηνύματα', 1, 0, 0, 0),
    ('go_to', ' Go To', ' Παω σε', 1, 0, 0, 0),
    ('google', ' Google map', ' Google Map', 1, 0, 0, 0),
    ('google_map', ' Google Map', ' Χάρτης Google', 1, 0, 0, 0),
    ('GREATER', ' GREATER', ' Μεγαλύτερος', 1, 0, 0, 0),
    ('GREATEREQUAL', ' GREATER THEN EQUAL', ' Μεγαλύτερος και ίσος', 1, 0, 0, 0),
    ('grid_data', ' Grid Data', ' Δεδομένα πλέγματος', 1, 0, 0, 0),
    ('hardware_configuration', ' Hardware Configuration', ' Διαμόρφωση υλικού', 1, 0, 0, 0),
    ('has_been_added', '  has been added.', '  έχει προστεθεί.', 1, 0, 0, 0),
    ('has_been_deleted', '  has been deleted.', '  έχει διαγραφεί.', 1, 0, 0, 0),
    ('has_been_updated', '  has been updated.', '  έχει ενημερωθεί.', 1, 0, 0, 0),
    ('holiday_details', ' Holiday Details', ' Λεπτομέρειες διακοπών', 1, 0, 0, 0),
    ('holiday_present', ' Holiday already present', '', 1, 0, 0, 0),
    ('holiday_present_range', ' Holiday already present in the selected range', '', 1, 0, 0, 0),
    ('holiday_profile', ' Holiday Profile', ' Προφίλ διακοπών', 1, 0, 0, 0),
    ('holiday_profiles', ' Holiday Profiles', ' Προφίλ διακοπών', 1, 0, 0, 0),
    ('icon', ' Icon', ' Εικόνισμα', 1, 0, 0, 0),
    ('icon_based_view', ' Icon Based View', ' Προβολή βάσει εικονιδίων', 1, 0, 0, 0),
    ('id', ' Id', '', 1, 0, 0, 0),
    ('image', ' Image', ' Εικόνα', 1, 0, 0, 0),
    ('images', ' Images', ' Εικόνες', 1, 0, 0, 0),
    ('import', ' Import', ' Εισαγωγή', 1, 0, 0, 0),
    ('in_active', ' InActive', ' Μη ενεργός', 1, 0, 0, 0),
    ('in_combination', ' In combination', ' Σε συνδυασμό', 1, 0, 0, 0),
    ('inactivation', ' Inactivation', ' Απενεργοποίηση', 1, 0, 0, 0),
    ('inactivation_date', ' Inactivation Date', ' Ημερομηνία ενεργοποίησης', 1, 0, 0, 0),
    ('inactivation_must_be_greaterthan_activation', 'Inactivation date must be greater than activation date.', 'Η ημερομηνία απενεργοποίησης πρέπει να είναι μεγαλύτερη από την ημερομηνία ενεργοποίησης.', 1, 0, 0, 0),
    ('inactivation_reason', ' Inactivation Reason', ' Λόγος απενεργοποίησης', 1, 0, 0, 0),
    ('inactive_with_same_name_exists', ' Item with this name is currently inActive', 'Το στοιχείο με αυτό το όνομα είναι επί του παρόντος ενεργό', 1, 0, 0, 0),
    ('individual', ' Individual', ' Ατομο', 1, 0, 0, 0),
    ('info', ' Info', ' Πληροφορίες', 1, 0, 0, 0),
    ('insert_success', ' Created Successfully.', ' Δημιουργήθηκε με επιτυχία.', 1, 0, 0, 0),
    ('invalid_input', ' Invalid Input Parameters.', ' Μη έγκυρες παράμετροι εισαγωγής', 1, 0, 0, 0),
    ('invalid_login', ' Login credentials are invalid.', ' Τα διαπιστευτήρια σύνδεσης δεν είναι έγκυρα.', 1, 0, 0, 0),
    ('invalid_token', ' Token is not valid.', ' Το κουπόνι δεν είναι έγκυρο.', 1, 0, 0, 0),
    ('ip_address', ' IP Address', ' Διεύθυνση IP', 1, 0, 0, 0),
    ('is_active', ' Is Active', ' Είναι ενεργό', 1, 0, 0, 0),
    ('items', ' items', ' αντικείμενα', 1, 0, 0, 0),
    ('items_are_selected', ' item(s) are selected', ' επιλέγονται αντικείμενα', 1, 0, 0, 0),
    ('key_values', ' Key Values', ' Βασικές Αξίες', 1, 0, 0, 0),
    ('kiosks', ' Kiosks', ' Περίπτερα', 1, 0, 0, 0),
    ('last_gm_created', ' Last G.M Created', ' Τελευταία δημιουργία G.M', 1, 0, 0, 0),
    ('last_name', ' Last Name', ' Επίθετο', 1, 0, 0, 0),
    ('last_open_dm_additional_data', ' Last Open D.M Additional Data', ' Τελευταίο άνοιγμα D.M Πρόσθετα δεδομένα', 1, 0, 0, 0),
    ('last_open_gm_code', ' Last Open G.M Code', ' Τελευταίο άνοιγμα G.M Code', 1, 0, 0, 0),
    ('last_open_gm_description', ' Last Open G.M Description', ' Τελευταίο άνοιγμα Περιγραφή G.M', 1, 0, 0, 0),
    ('last_open_message', ' Last Open Msg', ' Τελευταίο ανοιχτό μήνυμα', 1, 0, 0, 0),
    ('latitude', ' Latitude', ' Γεωγραφικό πλάτος', 1, 0, 0, 0),
    ('locale', ' Locale', ' Μικρός λοβός', 1, 0, 0, 0),
    ('location', ' Location', ' Τοποθεσία', 1, 0, 0, 0),
    ('locations', ' Locations', ' Τοποθεσίες', 1, 0, 0, 0),
    ('lockout_not_enabled', ' Lockout is not enabled for this user.', 'Το κλείδωμα δεν είναι ενεργοποιημένο για αυτόν τον χρήστη.', 1, 0, 0, 0),
    ('login', ' Login', ' Σύνδεση', 1, 0, 0, 0),
    ('login_form_title', ' Unixfor’s Self Service Solutions Platform', ' Πλατφόρμα Λύσεων Self Service της Unixfor', 1, 0, 0, 0),
    ('logout', ' Logout', ' Αποσύνδεση', 1, 0, 0, 0),
    ('longitute', ' Longitude', ' Γεωγραφικό μήκος', 1, 0, 0, 0),
    ('machine', ' Machine', ' Μηχανή', 1, 0, 0, 0),
    ('machine_bulk_add', ' Please add atleast one serial number', ' Προσθέστε τουλάχιστον έναν σειριακό αριθμό', 1, 0, 0, 0),
    ('machine_configuration', ' Machine Configuration', ' Διαμόρφωση μηχανήματος', 1, 0, 0, 0),
    ('machine_configurations', ' Machine Configurations', ' Διαμορφώσεις μηχανής', 1, 0, 0, 0),
    ('machine_families', ' Machine Families', ' Οικογένειες μηχανών', 1, 0, 0, 0),
    ('machine_family', ' Machine Family', ' Οικογένεια μηχανών', 1, 0, 0, 0),
    ('machine_model', ' Machine Model', ' Μοντέλο μηχανής', 1, 0, 0, 0),
    ('machine_model_change_message', 'Peripherals and Images are updated as per selected machine model.', 'Τα περιφερειακά και οι εικόνες ενημερώνονται σύμφωνα με το επιλεγμένο μοντέλο μηχανήματος.', 1, 0, 0, 0),
    ('machine_models', ' Machine Models', ' Μοντέλα μηχανών', 1, 0, 0, 0),
    ('machines', ' Machines', ' Μηχανές', 1, 0, 0, 0),
    ('manually_closed', ' Manually Closed', ' Κλειστό χειροκίνητα', 1, 0, 0, 0),
    ('manually_closed_successfully', ' Transaction(s) are closed successfully.', ' Οι συναλλαγές έκλεισαν με επιτυχία.', 1, 0, 0, 0),
    ('message_catalogue', ' Message Catalogue', ' Κατάλογος μηνυμάτων', 1, 0, 0, 0),
    ('message_categories', ' Message Categories', ' Κατηγορίες μηνυμάτων', 1, 0, 0, 0),
    ('message_code', ' Message Code', ' Κωδικός μηνύματος', 1, 0, 0, 0),
    ('message_comment', ' Message Comment', ' Μήνυμα Σχόλιο', 1, 0, 0, 0),
    ('message_configuration', ' Message Configuration', ' Διαμόρφωση μηνύματος', 1, 0, 0, 0),
    ('message_description', ' Message Description', ' Περιγραφή μηνύματος', 1, 0, 0, 0),
    ('message_id', ' MessageID', ' Αναγνωριστικό μηνύματος', 1, 0, 0, 0),
    ('message_severity', ' Message Severity', ' Σοβαρότητα μηνύματος', 1, 0, 0, 0),
    ('message_status', ' Message Status', ' Κατάσταση μηνύματος', 1, 0, 0, 0),
    ('message_type', ' Message Type', ' Τύπος μηνύματος', 1, 0, 0, 0),
    ('messages', ' Messages', ' Μηνύματα', 1, 0, 0, 0),
    ('monitoring', ' Monitoring', ' Παρακολούθηση', 1, 0, 0, 0),
    ('monitoring_console', ' Monitoring Console', ' Κονσόλα παρακολούθησης', 1, 0, 0, 0),
    ('monitoring_consoles', ' Monitoring Consoles', ' Κονσόλες παρακολούθησης', 1, 0, 0, 0),
    ('msg_status', ' Msg Status', ' Κατάσταση μηνύματος', 1, 0, 0, 0),
    ('msgs_will_be_shifted', ' Messages will be associated with the new leaf.', ' Τα μηνύματα θα συσχετιστούν με το νέο φύλλο.', 1, 0, 0, 0),
    ('multi_delete', '  was not deleted as it is associated with other entity', '', 1, 0, 0, 0),
    ('multi_delete_pt1', ' Are you sure to delete', ' Είστε βέβαιοι ότι θα διαγράψετε', 1, 0, 0, 0),
    ('multi_delete_pt2', ' items?', ' αντικείμενα?', 1, 0, 0, 0),
    ('name', ' Name', ' Όνομα', 1, 0, 0, 0),
    ('new_values', ' New Values', ' Νέες αξίες', 1, 0, 0, 0),
    ('next', ' Next', ' Επόμενο', 1, 0, 0, 0),
    ('no', ' No', ' Οχι', 1, 0, 0, 0),
    ('no_access', ' NO ACCESS', ' ΚΑΜΙΑ ΠΡΟΣΒΑΣΗ', 1, 0, 0, 0),
    ('no_application_allowed', ' No Application is assign to you.', ' Δεν σας έχουν ανατεθεί καμία εφαρμογή.', 1, 0, 0, 0),
    ('no_color', ' No Color', ' Χωρίς χρώμα', 1, 0, 0, 0),
    ('no_configured_elements', ' No Configured Elements for this Screen', 'Δεν υπάρχουν διαμορφωμένα στοιχεία για αυτήν την οθόνη', 1, 0, 0, 0),
    ('no_configured_screen', ' No Configured Screen', ' Χωρίς διαμορφωμένη οθόνη', 1, 0, 0, 0),
    ('no_images_message', ' No Images to show.', ' Δεν υπάρχουν εικόνες για εμφάνιση.', 1, 0, 0, 0),
    ('no_of_service_points', ' No of service points', ' Αριθμός σημείων εξυπηρέτησης', 1, 0, 0, 0),
    ('none', ' None', ' Κανένας', 1, 0, 0, 0),
    ('not_active', ' Data you requested is not active.', ' Τα δεδομένα που ζητήσατε δεν είναι ενεργά.', 1, 0, 0, 0),
    ('not_allowed', ' You are not allowed to perform this operation.', ' Δεν επιτρέπεται να εκτελέσετε αυτήν τη λειτουργία.', 1, 0, 0, 0),
    ('NOTCONTAINS', ' NOT CONTAINS', ' Δεν περιέχει', 1, 0, 0, 0),
    ('NOTEQUALS', ' NOT EQUALS', ' Όχι ίσο', 1, 0, 0, 0),
    ('object_not_exists', ' Requested record does not exists in database.', ' Η ζητούμενη εγγραφή δεν υπάρχει στη βάση δεδομένων.', 1, 0, 0, 0),
    ('of', 'of ', 'από ', 1, 0, 0, 0),
    ('ok', ' Ok', 'Εντάξει', 1, 0, 0, 0),
    ('old_values', 'Old Values', 'Παλαιές αξίες', 1, 0, 0, 0),
    ('open_tree', 'Expand All', 'Ανάπτυξη όλων', 1, 0, 0, 0),
    ('operational_status', 'Operational Status', 'Λειτουργική Κατάσταση', 1, 0, 0, 0),
    ('optimistic_concurrency_failure', 'Optimistic concurrency failure object has been modified.', 'Αισιόδοξη αστοχία ταυτότητας το αντικείμενο έχει τροποποιηθεί.', 1, 0, 0, 0),
    ('organization', 'Organization', 'Οργάνωση', 1, 0, 0, 0),
    ('organization_type', 'Organization Type', 'Τύπος οργανισμού', 1, 0, 0, 0),
    ('organization_types', 'Organization Types', 'Τύποι οργάνωσης', 1, 0, 0, 0),
    ('organizations', 'Organizations', 'Οργανισμοί', 1, 0, 0, 0),
    ('out_of', 'out of ', '', 1, 0, 0, 0),
    ('out_of_order', 'Out of order', 'Εκτός λειτουργίας', 1, 0, 0, 0),
    ('page', 'Page', 'PΣελίδαage', 1, 0, 0, 0),
    ('password', 'Password', 'Κωδικός πρόσβασης', 1, 0, 0, 0),
    ('password_incorrect', ' Password is incorrect.', 'Ο κωδικός πρόσβασης είναι λανθασμένος.', 1, 0, 0, 0),
    ('password_must_have_digit', 'Passwords must have at least one digit.', 'Οι κωδικοί πρόσβασης πρέπει να έχουν τουλάχιστον ένα ψηφίο.', 1, 0, 0, 0),
    ('password_must_have_lowercase', 'Passwords must have at least one lowercase.', 'Οι κωδικοί πρόσβασης πρέπει να έχουν τουλάχιστον ένα πεζά.', 1, 0, 0, 0),
    ('password_must_have_non_alphanumeric', 'Passwords must have at least one non alphanumeric character.', 'Οι κωδικοί πρόσβασης πρέπει να έχουν τουλάχιστον έναν μη αλφαριθμητικό χαρακτήρα.', 1, 0, 0, 0),
    ('password_must_have_uppercase', 'Passwords must have at least one uppercase.', 'Οι κωδικοί πρόσβασης πρέπει να έχουν τουλάχιστον ένα κεφαλαίο.', 1, 0, 0, 0),
    ('password_too_short', 'Passwords must be at least 6 characters.', 'Οι κωδικοί πρόσβασης πρέπει να έχουν τουλάχιστον 6 χαρακτήρες.', 1, 0, 0, 0),
    ('pdf', 'PDF', 'PDF', 1, 0, 0, 0),
    ('pending_message', 'Pending Msg', 'Μήνυμα σε εκκρεμότητα', 1, 0, 0, 0),
    ('pending_messages', 'Pending Messages', 'Μηνύματα σε εκκρεμότητα', 1, 0, 0, 0),
    ('peripheral', 'Peripheral', 'Περιφερειακός', 1, 0, 0, 0),
    ('peripheral_type', 'Peripheral Type', 'Περιφερειακός τύπος', 1, 0, 0, 0),
    ('peripheral_types', 'Peripheral Types', 'Τύποι περιφερειακών', 1, 0, 0, 0),
    ('peripherals', 'Peripherals', 'Περιφερειακά', 1, 0, 0, 0),
    ('peripherals_types', 'Peripheral Types', 'Τύποι περιφερειακών', 1, 0, 0, 0),
    ('phone', 'Phone', 'Τηλέφωνο', 1, 0, 0, 0),
    ('phone_number', 'Phone Number', 'Τηλεφωνικό νούμερο', 1, 0, 0, 0),
    ('please_add_schedule', 'Please Add Schedule', 'Προσθέστε χρονοδιάγραμμα', 1, 0, 0, 0),
    ('please_enter_date', 'Please Enter Date', 'Εισαγάγετε ημερομηνία', 1, 0, 0, 0),
    ('please_select_atleast_one_field', 'Please select atleast one field.', 'Επιλέξτε τουλάχιστον ένα πεδίο.', 1, 0, 0, 0),
    ('please_select_catalogue_configuration', 'Please select catalogue configuration', 'Παρακαλώ επιλέξτε διαμόρφωση καταλόγου', 1, 0, 0, 0),
    ('please_select_global_message', 'Please select global message', 'Επιλέξτε καθολικό μήνυμα', 1, 0, 0, 0),
    ('please_select_holiday_profile', 'Please Select Holiday Profile', 'Επιλέξτε προφίλ διακοπών', 1, 0, 0, 0),
    ('please_select_inactivationReason', 'Please select inactivation reason.', 'Επιλέξτε τον λόγο απενεργοποίησης.', 1, 0, 0, 0),
    ('please_select_location', 'Please Select Location', 'Επιλέξτε Τοποθεσία', 1, 0, 0, 0),
    ('please_select_machine', 'Please select machine.', 'Επιλέξτε μηχανή.', 1, 0, 0, 0),
    ('please_select_machine_configuration', 'Please select machine configuration', 'Επιλέξτε τη διαμόρφωση του μηχανήματος', 1, 0, 0, 0),
    ('please_select_machine_family', 'Please Select Machine Family', 'Επιλέξτε Οικογένεια μηχανήματος', 1, 0, 0, 0),
    ('please_select_machine_model', 'Please Select Machine Model', 'Επιλέξτε Μοντέλο μηχανήματος', 1, 0, 0, 0),
    ('please_select_organization', 'Please Select Organization', 'Επιλέξτε Οργανισμό', 1, 0, 0, 0),
    ('please_select_organization_type', 'Please Select Organization Type', 'Επιλέξτε τύπο οργανισμού', 1, 0, 0, 0),
    ('please_select_peripheral', 'Please Select Peripheral', 'Επιλέξτε Περιφερειακό', 1, 0, 0, 0),
    ('please_select_peripheral_type', 'Please Select Peripheral Type', 'Επιλέξτε Περιφερειακό τύπο', 1, 0, 0, 0),
    ('please_select_policy', 'Please Select Policy', 'Επιλέξτε Πολιτική', 1, 0, 0, 0),
    ('please_select_roles', 'Please select roles', 'Παρακαλώ επιλέξτε ρόλους', 1, 0, 0, 0),
    ('please_select_service_group', 'Please select service group', 'Επιλέξτε ομάδα υπηρεσιών', 1, 0, 0, 0),
    ('please_select_service_point', 'Please select service point', 'Επιλέξτε σημείο εξυπηρέτησης', 1, 0, 0, 0),
    ('please_select_services_rules', 'Please select services rules', 'Παρακαλώ επιλέξτε κανόνες υπηρεσιών', 1, 0, 0, 0),
    ('please_select_user', 'Please select user', 'Επιλέξτε χρήστη', 1, 0, 0, 0),
    ('please_select_user_group', 'Please Select User Group', 'Επιλέξτε Ομάδα χρηστών', 1, 0, 0, 0),
    ('please_select_user_type', 'Please Select User Type', 'Επιλέξτε τύπο χρήστη', 1, 0, 0, 0),
    ('please_select_working_schedule', 'Please Select Working Schedule', 'Επιλέξτε πρόγραμμα εργασίας', 1, 0, 0, 0),
    ('plz_contact_admin', 'Please Contact Admin', 'Επικοινωνήστε με τον διαχειριστή', 1, 0, 0, 0),
    ('plz_select_any_profile', 'Please select any Profile', 'Επιλέξτε οποιοδήποτε προφίλ', 1, 0, 0, 0),
    ('plz_select_any_user', 'Please select any user', 'Επιλέξτε οποιονδήποτε χρήστη', 1, 0, 0, 0),
    ('policies', 'Policies', 'Πολιτικές', 1, 0, 0, 0),
    ('policy', 'Policy', 'Πολιτική', 1, 0, 0, 0),
    ('post_code', 'Post Code', 'ΤΑΧΥΔΡΟΜΙΚΟΣ ΚΩΔΙΚΟΣ', 1, 0, 0, 0),
    ('preferences', 'Preferences', 'Προτιμήσεις', 1, 0, 0, 0),
    ('preview', 'Preview', 'Προεπισκόπηση', 1, 0, 0, 0),
    ('previous', 'Previous', 'Προηγούμενο', 1, 0, 0, 0),
    ('PREVIOUS_MONTH', 'PREVIOUS MONTH', 'ΠΡΟΗΓΟΥΜΕΝΟΣ ΜΗΝΑΣ', 1, 0, 0, 0),
    ('PREVIOUS_WEEK', 'PREVIOUS WEEK', 'ΠΡΟΗΓΟΥΜΕΝΗ ΕΒΔΟΜΑΔΑ', 1, 0, 0, 0),
    ('PREVIOUS_YEAR', 'PREVIOUS YEAR', 'ΠΡΟΗΓΟΥΜΕΝΟ ΕΤΟΣ', 1, 0, 0, 0),
    ('privileges', 'Privileges', 'Προνόμια', 1, 0, 0, 0),
    ('product', 'Product', 'Προϊόν', 1, 0, 0, 0),
    ('production_date', 'Production Date', 'ΗΜΕΡΟΜΗΝΙΑ ΠΑΡΑΓΩΓΗΣ', 1, 0, 0, 0),
    ('products', 'Products', 'Προϊόντα', 1, 0, 0, 0),
    ('profiles', 'Profiles', 'Προφίλ', 1, 0, 0, 0),
    ('public_holiday', 'Public Holiday', 'Δημόσιες διακοπές', 1, 0, 0, 0),
    ('read_only', 'READ ONLY', 'ΜΟΝΟ ΓΙΑ ΑΝΑΓΝΩΣΗ', 1, 0, 0, 0),
    ('related_entity', 'The item(s) cannot be deleted as it is associated with other entity', 'Τα στοιχεία δεν μπορούν να διαγραφούν καθώς σχετίζεται με άλλη οντότητα', 1, 0, 0, 0),
    ('remember_me', 'Remember Me', 'Θυμήσου με', 1, 0, 0, 0),
    ('remove_favourites', 'Remove from Favorites', 'Αφαίρεση από το Αγαπημένο', 1, 0, 0, 0),
    ('report', 'Report', 'Αναφορά', 1, 0, 0, 0),
    ('report_description', 'Report Description', 'Περιγραφή αναφοράς', 1, 0, 0, 0),
    ('report_menu_name', 'Report Menu Name', 'Όνομα μενού αναφοράς', 1, 0, 0, 0),
    ('report_name', 'Report Name', 'Όνομα αναφοράς', 1, 0, 0, 0),
    ('report_type', 'Report Type', 'Τύπος αναφοράς', 1, 0, 0, 0),
    ('report_viewer', 'Report Viewer', 'Προβολή αναφορών', 1, 0, 0, 0),
    ('reports', 'Reports', 'Αναφορές', 1, 0, 0, 0),
    ('reports_manager', 'Reports Manager', 'Διαχειριστής αναφορών', 1, 0, 0, 0),
    ('reportsManagerTab', 'Reports Manager', 'Διαχειριστής αναφορών', 1, 0, 0, 0),
    ('repost', 'Repost', 'Αναδημοσίευση', 1, 0, 0, 0),
    ('repost_successfully', 'Transaction(s) are repost successfully.', 'Οι συναλλαγές αναδημοσιεύονται με επιτυχία.', 1, 0, 0, 0),
    ('reposted', 'Reposted', 'Αναδημοσίευση', 1, 0, 0, 0),
    ('reset_password', 'Reset Password', 'Επαναφέρετε τον κωδικό πρόσβασης', 1, 0, 0, 0),
    ('results', 'Result', 'Αποτελέσματα', 1, 0, 0, 0),
    ('role', 'Role', 'Ρόλος', 1, 0, 0, 0),
    ('role_name_invalid', 'Role name is invalid.', 'Το όνομα ρόλου δεν είναι έγκυρο.', 1, 0, 0, 0),
    ('role_name_taken', 'Role name is already taken.', 'Το όνομα ρόλου έχει ήδη ληφθεί.', 1, 0, 0, 0),
    ('roles', 'Roles', 'Ρόλοι', 1, 0, 0, 0),
    ('rule_configuration', 'Rule Configuration', 'Διαμόρφωση κανόνων', 1, 0, 0, 0),
    ('rule_detailed_description', 'Rule Detailed Description', 'Λεπτομερής περιγραφή κανόνων', 1, 0, 0, 0),
    ('rule_short_description', 'Rule Short Description', 'Σύντομη περιγραφή κανόνων', 1, 0, 0, 0),
    ('rules', 'Rules', 'Κανόνες', 1, 0, 0, 0),
    ('save', 'Save', 'Αποθηκεύσετε', 1, 0, 0, 0),
    ('schedule', 'Schedule', 'Πρόγραμμα', 1, 0, 0, 0),
    ('screen', 'Screen', 'Οθόνη', 1, 0, 0, 0),
    ('screens', 'Screens', 'Οθόνες', 1, 0, 0, 0),
    ('select', 'Select', 'Επιλέγω', 1, 0, 0, 0),
    ('SELECT', 'SELECT', 'Επιλέγω', 1, 0, 0, 0),
    ('select_all', 'Select all', 'Επιλογή όλων', 1, 0, 0, 0),
    ('select_application', 'Select Application', 'Επιλογή εφαρμογής', 1, 0, 0, 0),
    ('select_country', 'Select country', 'Επιλογή χώρας', 1, 0, 0, 0),
    ('select_data_source', 'Select Data Source', 'Επιλογή πηγής δεδομένων', 1, 0, 0, 0),
    ('select_public_holiday', 'Select public holiday', 'Επιλογή αργίας', 1, 0, 0, 0),
    ('select_roles', 'Select Roles', 'Επιλέξτε Ρόλοι', 1, 0, 0, 0),
    ('selected_node_path', 'Selected Node Path', 'Επιλεγμένη διαδρομή κόμβου', 1, 0, 0, 0),
    ('selected_rows', 'Selected Rows', 'Επιλεγμένες σειρές', 1, 0, 0, 0),
    ('serial_number', 'Serial Number', 'Σειριακός αριθμός', 1, 0, 0, 0),
    ('service_configuration', 'Service Configuration', 'Διαμόρφωση υπηρεσίας', 1, 0, 0, 0),
    ('service_detailed_description', 'Service Detailed Description', 'Αναλυτική περιγραφή υπηρεσίας', 1, 0, 0, 0),
    ('service_details', 'Service Details', 'Στοιχεία υπηρεσίας', 1, 0, 0, 0),
    ('service_group', 'Service Group', 'Ομάδα εξυπηρέτησης', 1, 0, 0, 0),
    ('service_groups', 'Service Groups', 'Ομάδες υπηρεσιών', 1, 0, 0, 0),
    ('service_point', 'Service Point', 'Σημείο εξυπηρέτησης', 1, 0, 0, 0),
    ('service_point_groups', 'Service Groups', 'Ομάδες υπηρεσιών', 1, 0, 0, 0),
    ('service_points', 'Service Points', 'Σημεία εξυπηρέτησης', 1, 0, 0, 0),
    ('service_points_Bulk_Edit', 'Service Points Bulk Edit', 'Μαζική επεξεργασία σημείων υπηρεσίας', 1, 0, 0, 0),
    ('service_points_groups', 'Service Points Groups', 'Ομάδες σημείων υπηρεσίας', 1, 0, 0, 0),
    ('service_points_information', 'Service Points Information', 'Πληροφορίες σημείων εξυπηρέτησης', 1, 0, 0, 0),
    ('service_short_description', 'Service Short Description', 'Σύντομη περιγραφή υπηρεσίας', 1, 0, 0, 0),
    ('services_and_rules', 'Services and Rules', 'Υπηρεσίες και κανόνες', 1, 0, 0, 0),
    ('services_rules', 'Services Rules', 'Κανόνες υπηρεσιών', 1, 0, 0, 0),
    ('ServicesAndRules', 'Services and Rules', '', 1, 0, 0, 0),
    ('severity', 'Severity', 'αυστηρότητα', 1, 0, 0, 0),
    ('show', 'Show', 'προβολή', 1, 0, 0, 0),
    ('show_all', 'Show all', 'Εμφάνιση όλων', 1, 0, 0, 0),
    ('showing', 'Showing', 'Επίδειξη', 1, 0, 0, 0),
    ('since', 'Since', 'Από τότε', 1, 0, 0, 0),
    ('skype', 'Skype', 'Skype', 1, 0, 0, 0),
    ('SMALLER', 'SMALLER', 'Μικρότερος', 1, 0, 0, 0),
    ('SMALLEREQUAL', 'SMALLER THEN EQUAL', 'Μικρότερο και ίσο', 1, 0, 0, 0),
    ('something_went_wrong', 'Something went wrong.', 'Κάτι πήγε στραβά.', 1, 0, 0, 0),
    ('source_code', 'Source Code', 'Κωδικός πηγής', 1, 0, 0, 0),
    ('source_description', 'Source Description', 'Περιγραφή πηγής', 1, 0, 0, 0),
    ('source_message_code', 'Source Message Code', 'Πηγή κώδικα μηνύματος', 1, 0, 0, 0),
    ('source_message_description', 'Source Message Description', 'Περιγραφή μηνύματος πηγής', 1, 0, 0, 0),
    ('sp_code', 'SP Code', 'Κωδικός SP', 1, 0, 0, 0),
    ('sp_configuration', 'SP Configurations', 'Διαμορφώσεις SP', 1, 0, 0, 0),
    ('sp_description', 'SP Decription', 'Περιγραφή SP', 1, 0, 0, 0),
    ('sp_group', 'SP Group', 'Ομάδα SP', 1, 0, 0, 0),
    ('sp_groups', 'Service Point Groups', 'Ομάδες σημείων υπηρεσίας', 1, 0, 0, 0),
    ('sp_location', 'SP Location', 'Τοποθεσία SP', 1, 0, 0, 0),
    ('sp_name', 'SP Name', 'Όνομα SP', 1, 0, 0, 0),
    ('stable', 'Stable', 'Σταθερός', 1, 0, 0, 0),
    ('start_date', 'Start date', 'Ημερομηνία έναρξης', 1, 0, 0, 0),
    ('start_time', 'Start Time', 'Ωρα έναρξης', 1, 0, 0, 0),
    ('state', 'State', 'Πολιτεία', 1, 0, 0, 0),
    ('state_province_region', 'State / Province / Region', ' Πολιτεία / Επαρχία / Περιφέρεια', 1, 0, 0, 0),
    ('status', 'Status', 'Κατάσταση', 1, 0, 0, 0),
    ('status_badge', 'Status Badge', 'Σήμα κατάστασης', 1, 0, 0, 0),
    ('stop!', 'Stop!', 'Να σταματήσει!', 1, 0, 0, 0),
    ('street_name', 'Street Name', 'Ονομα δρόμου', 1, 0, 0, 0),
    ('street_number', 'Street Number', 'Αριθμός δρόμου', 1, 0, 0, 0),
    ('sub_nodes_level_up', 'Sub nodes will be transferred one level up.', 'Οι υποκόμβοι θα μεταφερθούν ένα επίπεδο πάνω.', 1, 0, 0, 0),
    ('submit', 'Submit', 'υποβάλλουν', 1, 0, 0, 0),
    ('suspect', 'Suspect', 'Υποπτος', 1, 0, 0, 0),
    ('suspect_transactions', 'Suspect Transactions', 'Ύποπτες Συναλλαγές', 1, 0, 0, 0),
    ('system', 'System', 'Σύστημα', 1, 0, 0, 0),
    ('table', 'Table', 'Τραπέζι', 1, 0, 0, 0),
    ('tc_dashboard', 'Dashboard', 'Πίνακας ελέγχου', 1, 0, 0, 0),
    ('tc_service_points', 'Service Points', 'Σημεία εξυπηρέτησης', 1, 0, 0, 0),
    ('terminal_name', 'Terminal Name', 'Όνομα τερματικού', 1, 0, 0, 0),
    ('thousands_separator', 'Thousands Separator', 'Διαχωριστικό χιλιάδων', 1, 0, 0, 0),
    ('time', 'Time', 'χρόνος', 1, 0, 0, 0),
    ('to', 'To', 'Προς το', 1, 0, 0, 0),
    ('to_date', 'To Date', 'Μέχρι σήμερα', 1, 0, 0, 0),
    ('TODAY', 'TODAY', 'ΣΗΜΕΡΑ', 1, 0, 0, 0),
    ('total_care', 'Total Care', 'Ολική Φροντίδα', 1, 0, 0, 0),
    ('total_care_privileges', 'TC Privileges', 'Προνόμια TC', 1, 0, 0, 0),
    ('totalCareTab', 'Total Care', 'Ολική Φροντίδα', 1, 0, 0, 0),
    ('transaction_server', 'Transaction Server', 'Διακομιστής συναλλαγών', 1, 0, 0, 0),
    ('transaction_server_privileges', 'TS Privileges', 'Προνόμια TS', 1, 0, 0, 0),
    ('transactionServerTab', 'Transaction Server', 'Διακομιστής συναλλαγών', 1, 0, 0, 0),
    ('type', 'Type', 'Τύπος', 1, 0, 0, 0),
    ('type_your_comment_below', 'Type Your Comment Below', 'Πληκτρολογήστε το σχόλιό σας παρακάτω', 1, 0, 0, 0),
    ('unable_to_access_server', 'Unable to access server.', 'Δεν είναι δυνατή η πρόσβαση στο διακομιστή.', 1, 0, 0, 0),
    ('unixfor_platform', 'Unixfor Platform', 'Unixfor Platform', 1, 0, 0, 0),
    ('unknown', 'Unknown', 'άγνωστο', 1, 0, 0, 0),
    ('unknown_failure', 'An unknown failure has occurred.', 'Παρουσιάστηκε άγνωστη αποτυχία.', 1, 0, 0, 0),
    ('until', 'Until', 'Μέχρι', 1, 0, 0, 0),
    ('up', 'Up', 'Πάνω', 1, 0, 0, 0),
    ('update', 'Update', 'Εκσυγχρονίζω', 1, 0, 0, 0),
    ('update_schedule', 'Update Schedule', 'Προσθήκη προγράμματος', 1, 0, 0, 0),
    ('update_success', 'Updated Successfully.', 'Ενημερώθηκε με επιτυχία.', 1, 0, 0, 0),
    ('upload_img', 'Upload Image', '', 1, 0, 0, 0),
    ('upload_report', 'Upload Report', 'Μεταφόρτωση αναφοράς', 1, 0, 0, 0),
    ('user', 'User', 'Χρήστης', 1, 0, 0, 0),
    ('user_already_exists', 'A user with this login already exists.', 'Υπάρχει ήδη χρήστης με αυτήν τη σύνδεση.', 1, 0, 0, 0),
    ('user_already_in_role', 'User already in role.', 'Ο χρήστης βρίσκεται ήδη στο ρόλο.', 1, 0, 0, 0),
    ('user_group', 'User Group', 'Ομάδα χρηστών', 1, 0, 0, 0),
    ('user_groups', 'User Groups', 'Ομάδες χρηστών', 1, 0, 0, 0),
    ('user_has_a_password_set', 'User already has a password set.', 'Ο χρήστης έχει ήδη οριστεί κωδικός πρόσβασης.', 1, 0, 0, 0),
    ('user_login_failed', 'Cannot login user.', 'Δεν είναι δυνατή η σύνδεση χρήστη.', 1, 0, 0, 0),
    ('user_name', 'User Name', 'Ονομα χρήστη', 1, 0, 0, 0),
    ('user_not_active', 'User has been deactivated.', 'Ο χρήστης έχει απενεργοποιηθεί.', 1, 0, 0, 0),
    ('user_not_in_role', 'User is not in role.', 'Ο χρήστης δεν είναι στο ρόλο.', 1, 0, 0, 0),
    ('user_registration_failed', 'Unable to register user.', 'Δεν είναι δυνατή η εγγραφή χρήστη.', 1, 0, 0, 0),
    ('user_type', 'User Type', 'Τύπος χρήστη', 1, 0, 0, 0),
    ('user_types', 'User Types', 'Τύποι χρηστών', 1, 0, 0, 0),
    ('user_updation_failed', 'Cannot update user.', 'Δεν είναι δυνατή η ενημέρωση του χρήστη.', 1, 0, 0, 0),
    ('username_incorrect', 'Username is incorrect.', 'Το όνομα χρήστη είναι λανθασμένο.', 1, 0, 0, 0),
    ('users', 'Users', 'Χρήστες', 1, 0, 0, 0),
    ('users_roles', 'Users & Roles', 'Χρήστες και ρόλοι', 1, 0, 0, 0),
    ('verifing', 'Verifing...', 'Επαλήθευση ...', 1, 0, 0, 0),
    ('view', 'View', 'Θέα', 1, 0, 0, 0),
    ('view_machine', 'View Machine', 'Προβολή μηχανή', 1, 0, 0, 0),
    ('view_type', 'View Type', 'Τύπος προβολής', 1, 0, 0, 0),
    ('warning', ' Warning', 'Προειδοποίηση', 1, 0, 0, 0),
    ('welcome_to', 'Welcome To  ', 'Καλωσόρισες στο  ', 1, 0, 0, 0),
    ('with_same_name_exists', 'Name is already taken', 'Το όνομα έχει ήδη ληφθεί', 1, 0, 0, 0),
    ('working_needs_attention', 'Working needs attention', 'Η εργασία θέλει προσοχή', 1, 0, 0, 0),
    ('working_schedule', 'Working Schedule', 'Πρόγραμμα εργασίας', 1, 0, 0, 0),
    ('working_schedules', 'Working Schedules', 'Προγράμματα εργασίας', 1, 0, 0, 0),
    ('working_with_errors', 'Working with errors', 'Εργασία με λάθη', 1, 0, 0, 0),
    ('yes', 'Yes', 'Ναί', 1, 0, 0, 0),
    ('YESTERDAY', 'YESTERDAY', 'ΕΧΘΕΣ', 1, 0, 0, 0)
                    
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220525101736_SeedingStaticTranslations')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220525101736_SeedingStaticTranslations', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220526060521_SeedingStaticTranslations1')
BEGIN

        INSERT [CommonFoundation].[dbo].[tblCommonLocalizations] ([Key]
                                  ,[English]
                                  ,[Greek]
                                  ,[IsActive]
                                  ,[CreatedAt]
                                  ,[UpdatedAt]
                                  ,[IsConfigurationalData]) VALUES 
                ('translation','Translation','Μετάφραση',1,0,0,0),
                ('translations','Translations','Μεταφράσεις',1,0,0,0),
                ('english', 'English', 'Αγγλικά', 1, 0, 0, 0),
                ('greek', 'Greek', 'Ελληνικά', 1, 0, 0, 0),
                ('spanish', 'Spanish', 'Ισπανικά', 1, 0, 0, 0)
                                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220526060521_SeedingStaticTranslations1')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220526060521_SeedingStaticTranslations1', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531112056_AddingDecimalSeparatorColumn')
BEGIN
    ALTER TABLE [tblCommonOrganizations] DROP CONSTRAINT [FK_tblCommonOrganizations_tblCommonThousandSeparators_ThousandSeparatorId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531112056_AddingDecimalSeparatorColumn')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD [DecimalSeparatorId] int NOT NULL DEFAULT 1;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531112056_AddingDecimalSeparatorColumn')
BEGIN
    CREATE INDEX [IX_tblCommonOrganizations_DecimalSeparatorId] ON [tblCommonOrganizations] ([DecimalSeparatorId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531112056_AddingDecimalSeparatorColumn')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD CONSTRAINT [FK_tblCommonOrganizations_tblCommonThousandSeparators] FOREIGN KEY ([ThousandSeparatorId]) REFERENCES [tblCommonThousandSeparators] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531112056_AddingDecimalSeparatorColumn')
BEGIN
    ALTER TABLE [tblCommonOrganizations] ADD CONSTRAINT [FK_tblCommonOrganizations_tblCommonThousandSeparators1] FOREIGN KEY ([DecimalSeparatorId]) REFERENCES [tblCommonThousandSeparators] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531112056_AddingDecimalSeparatorColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220531112056_AddingDecimalSeparatorColumn', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531124441_SeedingtcSPStateAndDecimalSeparatorScreenCulumns')
BEGIN

                SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531124441_SeedingtcSPStateAndDecimalSeparatorScreenCulumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
                (151, 6, N'decimalSeparator.name', 1, 0, 0, 0, 1),
                (152, 29, N'state', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531124441_SeedingtcSPStateAndDecimalSeparatorScreenCulumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531124441_SeedingtcSPStateAndDecimalSeparatorScreenCulumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531124441_SeedingtcSPStateAndDecimalSeparatorScreenCulumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220531124441_SeedingtcSPStateAndDecimalSeparatorScreenCulumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531130913_SeedingReportNamesScreens')
BEGIN

                    SET IDENTITY_INSERT [dbo].[Screens] ON 
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531130913_SeedingReportNamesScreens')
BEGIN
    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ApplicationId]) 
                    VALUES 
                    (34, N'daily_transactions', 1, 0, 0, 2),
                    (35, N'daily_card_payment_transactions', 1, 0, 0, 2),
                    (36, N'daily_requested_transactions', 1, 0, 0, 2),
                    (37, N'daily_dispensed_pieces_per_denomination', 1, 0, 0, 2)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531130913_SeedingReportNamesScreens')
BEGIN
    SET IDENTITY_INSERT [dbo].[Screens] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531130913_SeedingReportNamesScreens')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220531130913_SeedingReportNamesScreens', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531131807_SeedDailyTransactionsReportScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531131807_SeedDailyTransactionsReportScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (153, 34, N'totalDeliveredTransactions', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531131807_SeedDailyTransactionsReportScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (154, 34, N'prepaidTransactions', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531131807_SeedDailyTransactionsReportScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (155, 34, N'paymentTransactions', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531131807_SeedDailyTransactionsReportScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (156, 34, N'cashTransactions', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531131807_SeedDailyTransactionsReportScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (157, 34, N'collectedByCash', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531131807_SeedDailyTransactionsReportScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (158, 34, N'cardTransactions', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531131807_SeedDailyTransactionsReportScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (159, 34, N'collectedByCard', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531131807_SeedDailyTransactionsReportScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (160, 34, N'network', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531131807_SeedDailyTransactionsReportScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531131807_SeedDailyTransactionsReportScreenColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531131807_SeedDailyTransactionsReportScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220531131807_SeedDailyTransactionsReportScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531133314_SeedingStaticTranslations2')
BEGIN

        INSERT [CommonFoundation].[dbo].[tblCommonLocalizations] ([Key]
                                  ,[English]
                                  ,[Greek]
                                  ,[IsActive]
                                  ,[CreatedAt]
                                  ,[UpdatedAt]
                                  ,[IsConfigurationalData]) VALUES 
                ('daily_transactions','Daily Transactions','',1,0,0,0),
                ('daily_card_payment_transactions','Daily Card Payment Transactions','',1,0,0,0),
                ('daily_requested_transactions', 'Daily Requested Transactions', '', 1, 0, 0, 0),
                ('daily_dispensed_pieces_per_denomination', 'Daily Dispensed Pieces per denomination', '', 1, 0, 0, 0),
                ('total_delivered_transactions','Total Delivered Transactions','',1,0,0,0),
                ('prepaid_transactions','Prepaid Transactions','',1,0,0,0),
                ('payment_transactions', 'Payment Transactions', '', 1, 0, 0, 0),
                ('cash_transactions', 'Cash Transactions', '', 1, 0, 0, 0),

                ('collected_by_cash','Collected By Cash','',1,0,0,0),
                ('card_transactions','Card Transactions','',1,0,0,0),
                ('collected_by_card', 'Collected By Card', '', 1, 0, 0, 0),
                ('network', 'Network', '', 1, 0, 0, 0)
                                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220531133314_SeedingStaticTranslations2')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220531133314_SeedingStaticTranslations2', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220601054017_SeedingStaticTranslations3')
BEGIN

        INSERT [CommonFoundation].[dbo].[tblCommonLocalizations] ([Key]
                                  ,[English]
                                  ,[Greek]
                                  ,[IsActive]
                                  ,[CreatedAt]
                                  ,[UpdatedAt]
                                  ,[IsConfigurationalData]) VALUES 
                ('decimal_separator','Decimal Separator','',1,0,0,0)
                                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220601054017_SeedingStaticTranslations3')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220601054017_SeedingStaticTranslations3', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220601055528_AddingRtlColumnInUserPreferences')
BEGIN
    ALTER TABLE [UserPreferences] ADD [Rtl] nvarchar(50) NOT NULL DEFAULT N'ltr';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220601055528_AddingRtlColumnInUserPreferences')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220601055528_AddingRtlColumnInUserPreferences', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220601064955_SeedingStaticTranslations4')
BEGIN

        INSERT [CommonFoundation].[dbo].[tblCommonLocalizations] ([Key]
                                  ,[English]
                                  ,[Greek]
                                  ,[IsActive]
                                  ,[CreatedAt]
                                  ,[UpdatedAt]
                                  ,[IsConfigurationalData]) VALUES 
                ('configurational_data_field','contain only letters, numbers and spaces','περιέχει μόνο γράμματα, αριθμούς και κενά',1,0,0,0)
                                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220601064955_SeedingStaticTranslations4')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220601064955_SeedingStaticTranslations4', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602063713_ChangingColRtlToLanguageOrientation')
BEGIN
    DECLARE @var28 sysname;
    SELECT @var28 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[UserPreferences]') AND [c].[name] = N'Rtl');
    IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [UserPreferences] DROP CONSTRAINT [' + @var28 + '];');
    ALTER TABLE [UserPreferences] DROP COLUMN [Rtl];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602063713_ChangingColRtlToLanguageOrientation')
BEGIN
    ALTER TABLE [UserPreferences] ADD [LanguageOrientation] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602063713_ChangingColRtlToLanguageOrientation')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220602063713_ChangingColRtlToLanguageOrientation', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602063924_SeedingStaticTranslations5')
BEGIN

    update [tblCommonLocalizations] set [Key] = 'CURRENT_WEEK' where [Key] = 'currenT_WEEK' 
    update [tblCommonLocalizations] set [Key] = 'PREVIOUS_WEEK' where [Key] = 'previouS_WEEK' 
    update [tblCommonLocalizations] set [Key] = 'CURRENT_MONTH' where [Key] = 'currenT_MONTH' 
    update [tblCommonLocalizations] set [Key] = 'PREVIOUS_MONTH' where [Key] = 'previouS_MONTH' 
    update [tblCommonLocalizations] set [Key] = 'CURRENT_YEAR' where [Key] = 'currenT_YEAR' 
    update [tblCommonLocalizations] set [Key] = 'PREVIOUS_YEAR' where [Key] = 'previouS_YEAR' 
                                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602063924_SeedingStaticTranslations5')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220602063924_SeedingStaticTranslations5', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602125626_SeedingStaticTranslations6')
BEGIN

        INSERT [CommonFoundation].[dbo].[tblCommonLocalizations] ([Key]
                                  ,[English]
                                  ,[Greek]
                                  ,[IsActive]
                                  ,[CreatedAt]
                                  ,[UpdatedAt]
                                  ,[IsConfigurationalData]) VALUES 
                ('transaction_type','Transaction Type','Transaction Type',1,0,0,0),
                ('store','Store','Κατάστημα',1,0,0,0),
                ('pickup_terminal','Pickup Terminal','Τερματικό παραλαβής',1,0,0,0),
                ('payment_type','Payment Type','Τύπος πληρωμής',1,0,0,0),
                ('prepaid','Prepaid','Προπληρωμένο',1,0,0,0),
                ('payment','Payment','Πληρωμή',1,0,0,0),
                ('cash','Cash','Μετρητά',1,0,0,0),
                ('card','Card','Κάρτα',1,0,0,0),
                ('DATE_AFTER','DATE AFTER','ΗΜΕΡΟΜΗΝΙΑ ΜΕΤΑ',1,0,0,0),
                ('DATE_RANGE','DATE RANGE','Εύρος ΗΜΕΡΟΜΗΝΙΩΝ',1,0,0,0)
                                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602125626_SeedingStaticTranslations6')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220602125626_SeedingStaticTranslations6', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602131703_SeedingStaticTranslations7')
BEGIN

    update [tblCommonLocalizations] set [Key] = 'current_week' where [Key] = 'CURRENT_WEEK' 
    update [tblCommonLocalizations] set [Key] = 'previous_week' where [Key] = 'PREVIOUS_WEEK' 
    update [tblCommonLocalizations] set [Key] = 'current_month' where [Key] = 'CURRENT_MONTH' 
    update [tblCommonLocalizations] set [Key] = 'previous_month' where [Key] = 'PREVIOUS_MONTH' 
    update [tblCommonLocalizations] set [Key] = 'current_year' where [Key] = 'CURRENT_YEAR' 
    update [tblCommonLocalizations] set [Key] = 'previous_year' where [Key] = 'PREVIOUS_YEAR' 
                                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602131703_SeedingStaticTranslations7')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220602131703_SeedingStaticTranslations7', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602201701_AddedNullableScreenIdInLocalizationEntity')
BEGIN
    DECLARE @var29 sysname;
    SELECT @var29 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonLocalizations]') AND [c].[name] = N'Spanish');
    IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonLocalizations] DROP CONSTRAINT [' + @var29 + '];');
    ALTER TABLE [tblCommonLocalizations] ALTER COLUMN [Spanish] nvarchar(1000) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602201701_AddedNullableScreenIdInLocalizationEntity')
BEGIN
    DECLARE @var30 sysname;
    SELECT @var30 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonLocalizations]') AND [c].[name] = N'Key');
    IF @var30 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonLocalizations] DROP CONSTRAINT [' + @var30 + '];');
    ALTER TABLE [tblCommonLocalizations] ALTER COLUMN [Key] nvarchar(1000) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602201701_AddedNullableScreenIdInLocalizationEntity')
BEGIN
    DECLARE @var31 sysname;
    SELECT @var31 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonLocalizations]') AND [c].[name] = N'Greek');
    IF @var31 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonLocalizations] DROP CONSTRAINT [' + @var31 + '];');
    ALTER TABLE [tblCommonLocalizations] ALTER COLUMN [Greek] nvarchar(1000) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602201701_AddedNullableScreenIdInLocalizationEntity')
BEGIN
    DECLARE @var32 sysname;
    SELECT @var32 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonLocalizations]') AND [c].[name] = N'English');
    IF @var32 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonLocalizations] DROP CONSTRAINT [' + @var32 + '];');
    ALTER TABLE [tblCommonLocalizations] ALTER COLUMN [English] nvarchar(1000) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602201701_AddedNullableScreenIdInLocalizationEntity')
BEGIN
    ALTER TABLE [tblCommonLocalizations] ADD [ScreenId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602201701_AddedNullableScreenIdInLocalizationEntity')
BEGIN
    CREATE INDEX [IX_tblCommonLocalizations_ScreenId] ON [tblCommonLocalizations] ([ScreenId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602201701_AddedNullableScreenIdInLocalizationEntity')
BEGIN
    ALTER TABLE [tblCommonLocalizations] ADD CONSTRAINT [FK_tblCommonLocalizations_Screens_ScreenId] FOREIGN KEY ([ScreenId]) REFERENCES [Screens] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602201701_AddedNullableScreenIdInLocalizationEntity')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220602201701_AddedNullableScreenIdInLocalizationEntity', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602203744_SeedScreenNameColumnInLocalizationScreen')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602203744_SeedScreenNameColumnInLocalizationScreen')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (161, 33, N'screen.screenName', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602203744_SeedScreenNameColumnInLocalizationScreen')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602203744_SeedScreenNameColumnInLocalizationScreen')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602203744_SeedScreenNameColumnInLocalizationScreen')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220602203744_SeedScreenNameColumnInLocalizationScreen', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602220503_SetLocalizationEntityKeyAndEnglishColumnsNonNullable')
BEGIN
    DECLARE @var33 sysname;
    SELECT @var33 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonLocalizations]') AND [c].[name] = N'Key');
    IF @var33 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonLocalizations] DROP CONSTRAINT [' + @var33 + '];');
    ALTER TABLE [tblCommonLocalizations] ALTER COLUMN [Key] nvarchar(1000) NOT NULL;
    ALTER TABLE [tblCommonLocalizations] ADD DEFAULT N'' FOR [Key];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602220503_SetLocalizationEntityKeyAndEnglishColumnsNonNullable')
BEGIN
    DECLARE @var34 sysname;
    SELECT @var34 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblCommonLocalizations]') AND [c].[name] = N'English');
    IF @var34 IS NOT NULL EXEC(N'ALTER TABLE [tblCommonLocalizations] DROP CONSTRAINT [' + @var34 + '];');
    ALTER TABLE [tblCommonLocalizations] ALTER COLUMN [English] nvarchar(1000) NOT NULL;
    ALTER TABLE [tblCommonLocalizations] ADD DEFAULT N'' FOR [English];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220602220503_SetLocalizationEntityKeyAndEnglishColumnsNonNullable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220602220503_SetLocalizationEntityKeyAndEnglishColumnsNonNullable', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220603073247_SeedingStaticTranslations8')
BEGIN

    update [tblCommonLocalizations] set [Key] = 'CURRENT_WEEK' where [Key] = 'current_week' 
    update [tblCommonLocalizations] set [Key] = 'PREVIOUS_WEEK' where [Key] = 'previous_week' 
    update [tblCommonLocalizations] set [Key] = 'CURRENT_MONTH' where [Key] = 'current_month' 
    update [tblCommonLocalizations] set [Key] = 'PREVIOUS_MONTH' where [Key] = 'previous_month' 
    update [tblCommonLocalizations] set [Key] = 'CURRENT_YEAR' where [Key] = 'current_year' 
    update [tblCommonLocalizations] set [Key] = 'PREVIOUS_YEAR' where [Key] = 'previous_year' 
                                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220603073247_SeedingStaticTranslations8')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220603073247_SeedingStaticTranslations8', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220603124604_SeedingScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220603124604_SeedingScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (162, 32, N'description', 1, 0, 0, 0, 1),
    (163, 35, N'deliveredTransactions', 1, 0, 0, 0, 1),
    (164, 35, N'collectedByCardInTotal', 1, 0, 0, 0, 1),
    (165, 35, N'network', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220603124604_SeedingScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220603124604_SeedingScreenColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220603124604_SeedingScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220603124604_SeedingScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220605100207_SeedExistingConfigurationData1')
BEGIN

    --Delete existing Configurational data
    delete from tblCommonLocalizations where IsConfigurationalData = 1

    -- Peripheral Types
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select t.[Name], t.[Name], '', '', 1, 0, 0, 1, 8 --ScreenId 
    from tblCommonPeripheralsTypes t

    -- Organization Types
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select t.[Name], t.[Name], '', '', 1, 0, 0, 1, 14 --ScreenId 
    from tblCommonOrganizationType t

    -- Global Messages (Total Care database)
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select t.[Description], t.[Description], '', '', 1, 0, 0, 1, 25 --ScreenId 
    from [TotalCare].dbo.tblTCGlobalMessages t

    -- Global Categories (Total Care database)
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select t.[Description], t.[Description], '', '', 1, 0, 0, 1, 26 --ScreenId 
    from [TotalCare].dbo.tblTCGlobalCategories t

    -- Report Upload (Report Name, Menu Name, Report Description)
    -- Report Name
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select t.ReportName, t.ReportName, '', '', 1, 0, 0, 1, 32 --ScreenId 
    from Reports t

    -- Menu Name
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select t.ReportMenuName, t.ReportMenuName, '', '', 1, 0, 0, 1, 32 --ScreenId 
    from Reports t

    -- Report Description
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select t.[Description], t.[Description], '', '', 1, 0, 0, 1, 32 --ScreenId 
    from Reports t

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220605100207_SeedExistingConfigurationData1')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220605100207_SeedExistingConfigurationData1', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220605115320_SeedStaticLocalizationData1')
BEGIN

    --Delete existing Static data
    delete from tblCommonLocalizations where IsConfigurationalData <> 1 and ScreenId > 0

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripherals_types','Peripherals Types','','',1,0,0,0,8)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripheral_types_name','Name','','',1,0,0,0,8)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripheral_types_code','Code','','',1,0,0,0,8)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripherals','Peripherals','','',1,0,0,0,7)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripherals_name','Name','','',1,0,0,0,7)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripherals_code','Code','','',1,0,0,0,7)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_families','Machine Families','','',1,0,0,0,9)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_families_name','Name','','',1,0,0,0,9)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_families_code','Code','','',1,0,0,0,9)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_models','Machine Models','','',1,0,0,0,10)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_models_name','Name','','',1,0,0,0,10)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_models_code','Code','','',1,0,0,0,10)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_family ','Machine Family','','',1,0,0,0,10)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('images','Images','','',1,0,0,0,10)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('general','General','','',1,0,0,0,10)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_configuration','Machine Configuration','','',1,0,0,0,17)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_configurations','Machine Configurations','','',1,0,0,0,17)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_configuration_name','Name','','',1,0,0,0,17)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_configuration_code','Code','','',1,0,0,0,17)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_model','Machine Model','','',1,0,0,0,17)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machines','Machines','','',1,0,0,0,11)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_serial_number','Serial Number','','',1,0,0,0,11)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_production_date','Production Date','','',1,0,0,0,11)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_configuration','Configuration','','',1,0,0,0,11)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('role','Role','','',1,0,0,0,3)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('roles','Roles','','',1,0,0,0,3)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('role_description','Description','','',1,0,0,0,3)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('users','Users','','',1,0,0,0,2)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('users_user_name','User Name','','',1,0,0,0,2)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('user_groups','User Groups','','',1,0,0,0,5)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('user_groups_name','Name','','',1,0,0,0,5)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('user_groups_description','Description','','',1,0,0,0,5)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('user_types','User Types','','',1,0,0,0,15)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('user_types_name','Name','','',1,0,0,0,15)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organizations','Organizations','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organizations_name','Name','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organization_types','Organization Types','','',1,0,0,0,14)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organization_types_code','Code','','',1,0,0,0,14)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organization_types_name','Name','','',1,0,0,0,14)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_points','Service Points','','',1,0,0,0,20)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_points_name','Name','','',1,0,0,0,20)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_points_code','Code','','',1,0,0,0,20)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_point_groups','Service Groups','','',1,0,0,0,19)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_point_groups_name','Name','','',1,0,0,0,19)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_point_groups_code','Code','','',1,0,0,0,19)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('holiday_profiles','Holiday Profiles','','',1,0,0,0,12)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('holiday_profiles_name','Name','','',1,0,0,0,12)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('holiday_profiles_description','Description','','',1,0,0,0,12)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('working_schedules','Working Schedules','','',1,0,0,0,13)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('working_schedules_name','Name','','',1,0,0,0,13)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('working_schedules_code','Code','','',1,0,0,0,13)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('global_messages','Global Messages','','',1,0,0,0,25)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('global_messages_code','Code','','',1,0,0,0,25)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('global_messages_description','Description','','',1,0,0,0,25)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('catalogue_configuration_name','Name','','',1,0,0,0,27)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('catalogue_configuration_description','Description','','',1,0,0,0,27)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_messages_code','Code','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_messages_description','Description','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('consoles_name','Name','','',1,0,0,0,23)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('consoles_description','Description','','',1,0,0,0,23)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('tc_service_points_code','Code','','',1,0,0,0,29)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('tc_service_points_name','Name','','',1,0,0,0,29)
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220605115320_SeedStaticLocalizationData1')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220605115320_SeedStaticLocalizationData1', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220606112255_SeedingThirdReportScreenColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220606112255_SeedingThirdReportScreenColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (166, 36, N'notProcessed', 1, 0, 0, 0, 1),
    (167, 36, N'inProcess', 1, 0, 0, 0, 1),
    (168, 36, N'canceledByUser', 1, 0, 0, 0, 1),
    (169, 36, N'canceledByTimeout', 1, 0, 0, 0, 1),
    (170, 36, N'waitForDelivery', 1, 0, 0, 0, 1),
    (171, 36, N'completed', 1, 0, 0, 0, 1),
    (172, 36, N'refused', 1, 0, 0, 0, 1),
    (173, 36, N'unknown', 1, 0, 0, 0, 1),
    (174, 36, N'network', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220606112255_SeedingThirdReportScreenColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220606112255_SeedingThirdReportScreenColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220606112255_SeedingThirdReportScreenColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220606112255_SeedingThirdReportScreenColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220606133725_AppendingScreenIdInConfigurationalDataKeys')
BEGIN

                   Update [CommonFoundation].[dbo].[tblCommonLocalizations] Set [Key]= CONCAT([Key], '_',[ScreenId]) where [IsConfigurationalData] = 1 
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220606133725_AppendingScreenIdInConfigurationalDataKeys')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220606133725_AppendingScreenIdInConfigurationalDataKeys', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220606151256_SeedLocalizationStaticKeys2')
BEGIN

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('audit','Audit','','',1,0,0,0,16)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('audit_user','User','','',1,0,0,0,16)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('audit_table','Table','','',1,0,0,0,16)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('audit_type','Type','','',1,0,0,0,16)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('audit_date','Date','','',1,0,0,0,16)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('audit_key_values','Key Values','','',1,0,0,0,16)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('audit_old_values','Old Values','','',1,0,0,0,16)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('audit_changed_columns','Changed Columns','','',1,0,0,0,16)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('audit_new_values','New Values','','',1,0,0,0,16)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('holiday_profiles','Holiday Profiles','','',1,0,0,0,12)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('holiday_profiles_name','Name','','',1,0,0,0,12)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('holiday_profiles_description','Description','','',1,0,0,0,12)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('holiday_details_name','Name','','',1,0,0,0,12)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('holiday_details_date','Date','','',1,0,0,0,12)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('holiday_details_stable','Stable','','',1,0,0,0,12)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('locations','Locations','','',1,0,0,0,18)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('locations_country_name','Country Name','','',1,0,0,0,18)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('locations_city_name','City Name','','',1,0,0,0,18)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('locations_street_name','Street Name','','',1,0,0,0,18)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('locations_street_number','Street Number','','',1,0,0,0,18)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('locations_post_code','Post Code','','',1,0,0,0,18)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('locations_address','Address','','',1,0,0,0,18)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('locations_country','Country','','',1,0,0,0,18)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('locations_city','City','','',1,0,0,0,18)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('locations_state_province_region','State / Province / Region','','',1,0,0,0,18)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_configuration','Machine Configuration','','',1,0,0,0,17)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_configurations','Machine Configurations','','',1,0,0,0,17)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_configuration_name','Name','','',1,0,0,0,17)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_configuration_code','Code','','',1,0,0,0,17)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_families','Machine Families','','',1,0,0,0,9)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_families_name','Name','','',1,0,0,0,9)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_families_code','Code','','',1,0,0,0,9)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_models','Machine Models','','',1,0,0,0,10)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_models_name','Name','','',1,0,0,0,10)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_models_code','Code','','',1,0,0,0,10)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_models_images','Images','','',1,0,0,0,10)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machines','Machines','','',1,0,0,0,11)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_serial_number','Serial Number','','',1,0,0,0,11)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_production_date','Production Date','','',1,0,0,0,11)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organizations','Organizations','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organizations_name','Name','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organizations_phone','Phone','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organizations_email','Email','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organizations_fax','Fax','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organizations_date_format','Date Format','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organizations_thousands_separator','Thousands Separator','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organizations_decimal_separator','Decimal Separator','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organizations_phone_number','Phone Number','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organization_types','Organization Types','','',1,0,0,0,14)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organization_types_name','Name','','',1,0,0,0,14)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organization_types_code','Code','','',1,0,0,0,14)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripherals','Peripherals','','',1,0,0,0,7)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripherals_name','Name','','',1,0,0,0,7)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripherals_code','Code','','',1,0,0,0,7)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripherals_types','Peripheral Types','','',1,0,0,0,8)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripheral_types','Peripheral Types','','',1,0,0,0,8)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripheral_types_name','Name','','',1,0,0,0,8)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripheral_types_code','Code','','',1,0,0,0,8)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('role','Role','','',1,0,0,0,3)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('roles','Roles','','',1,0,0,0,3)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('role_description','Description','','',1,0,0,0,3)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('role_default_application','Default Application','','',1,0,0,0,3)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('role_applications','Applications','','',1,0,0,0,3)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_point_groups','Service Groups','','',1,0,0,0,19)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_point_groups_name','Name','','',1,0,0,0,19)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_point_groups_code','Code','','',1,0,0,0,19)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_points','Service Points','','',1,0,0,0,20)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_points_name','Name','','',1,0,0,0,20)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_points_code','Code','','',1,0,0,0,20)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_points_ip_address','IP Address','','',1,0,0,0,20)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_points_computer_name','Computer Name','','',1,0,0,0,20)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_points_inactivation_date','Inactivation Date','','',1,0,0,0,20)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_points_inactivation_reason','Inactivation Reason','','',1,0,0,0,20)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_points_state','State','','',1,0,0,0,20)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('translation','Translation','','',1,0,0,0,33)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('translation_english','English','','',1,0,0,0,33)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('translation_greek','Greek','','',1,0,0,0,33)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('translation_spanish','Spanish','','',1,0,0,0,33)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('user_groups','User Groups','','',1,0,0,0,5)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('user_groups_name','Name','','',1,0,0,0,5)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('user_groups_description','Description','','',1,0,0,0,5)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('users','Users','','',1,0,0,0,2)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('users_user_name','User Name','','',1,0,0,0,2)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('users_email','Email','','',1,0,0,0,2)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('user_types','User Types','','',1,0,0,0,15)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('user_types_name','Name','','',1,0,0,0,15)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('working_schedules','Working Schedules','','',1,0,0,0,13)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('working_schedules_name','Name','','',1,0,0,0,13)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('working_schedules_code','Code','','',1,0,0,0,13)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('global_messages','Global Messages','','',1,0,0,0,25)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('global_messages_code','Code','','',1,0,0,0,25)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('global_messages_description','Description','','',1,0,0,0,25)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('global_messages_severity','Severity','','',1,0,0,0,25)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('global_messages_message_type','Message Type','','',1,0,0,0,25)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('global_messages_color','Color','','',1,0,0,0,25)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('global_categories','Global Categories','','',1,0,0,0,26)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('catalogue_configuration','Monitoring Catalogue','','',1,0,0,0,27)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('catalogue_configurations','Monitoring Catalogues','','',1,0,0,0,27)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('catalogue_configuration_name','Name','','',1,0,0,0,27)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('catalogue_configuration_description','Description','','',1,0,0,0,27)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('catalogue_message_configuration','Source Messages','','',1,0,0,0,28)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('catalogue_message_configuration_source_code','Source Code','','',1,0,0,0,28)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('catalogue_message_configuration_source_description','Source Description','','',1,0,0,0,28)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('consoles','Monitoring Consoles','','',1,0,0,0,23)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('consoles_name','Name','','',1,0,0,0,23)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('consoles_description','Description','','',1,0,0,0,23)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('consoles_no_of_service_points','No of service points','','',1,0,0,0,23)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('consoles_added_to_dashboard','Added to dashboard','','',1,0,0,0,23)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('consoles_view_type','View Type','','',1,0,0,0,23)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('consoles_color','Color','','',1,0,0,0,23)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('consoles_add_to_dashboard','Add To Dashboard','','',1,0,0,0,23)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_messages','All Messages','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_messages_code','Code','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_messages_description','Description','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_messages_comment','Comment','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_messages_id','Id','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_messages_event_started','Event Started','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_messages_event_stopped','Event Started','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_messages_additional_data','Additional Data','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_messages_message_status','Message Status','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_comment_author','Author','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_comment_date_and_time','Date and Time','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_comment_comment','Comment','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('tc_service_points','Service Points','','',1,0,0,0,29)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('tc_service_points_code','Code','','',1,0,0,0,29)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('tc_service_points_name','Name','','',1,0,0,0,29)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('tc_service_ip_address','IP Address','','',1,0,0,0,29)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('tc_service_computer_name','Computer Name','','',1,0,0,0,29)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('tc_service_inactivation_date','Inactivation Date','','',1,0,0,0,29)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('tc_service_inactivation_reason','Inactivation Reason','','',1,0,0,0,29)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('services_and_rules','Services And Rules','','',1,0,0,0,31)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_short_description','Service Short Description','','',1,0,0,0,31)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_critical','Critical','','',1,0,0,0,31)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_critical_service','Critical Service','','',1,0,0,0,31)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_detailed_description','Service Detailed Description','','',1,0,0,0,31)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_rule_name','Name','','',1,0,0,0,31)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_rule_applied_categories','Applied Categories','','',1,0,0,0,31)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_rule_applied_messages','Applied Messages','','',1,0,0,0,31)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('rule_short_description','Rule Short Description','','',1,0,0,0,31)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('rule_detailed_description','Rule Detailed Description','','',1,0,0,0,31)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('suspect_transactions','Suspect Transactions','','',1,0,0,0,21)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('suspect_transactions_branch','Branch','','',1,0,0,0,21)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('suspect_transactions_aps_number','APS Number','','',1,0,0,0,21)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('suspect_transactions_terminal_name','Terminal Name','','',1,0,0,0,21)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('suspect_transactions_date_and_time','Date and Time','','',1,0,0,0,21)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('suspect_transactions_product','Product','','',1,0,0,0,21)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('suspect_transactions_amount','Amount','','',1,0,0,0,21)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('suspect_transactions_phone_number','Phone Number','','',1,0,0,0,21)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('suspect_transactions_account_number','Account Number','','',1,0,0,0,21)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('suspect_transactions_serial_number','Serial Number','','',1,0,0,0,21)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('suspect_transactions_filler2','Filler2','','',1,0,0,0,21)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('detailed_transactions','Detailed Transations','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('Detailed_branch','Branch','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('Detailed_aps_number','APS Number','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('Detailed_terminal_name','Terminal Name','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('Detailed_date','Date','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('Detailed_time','Time','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('Detailed_product','Product','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('Detailed_amount','Amount','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('Detailed_phone_number','Phone Number','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('Detailed_account_number','Account Number','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('Detailed_serial_number','Serial Number','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('Detailed_filler2','Filler2','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('Detailed_msg_status','Message Status','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_transactions','Daily Transactions','','',1,0,0,0,34)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_network','Network','','',1,0,0,0,34)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_location_code','Location Code','','',1,0,0,0,34)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_service_point_code','Service Point Code','','',1,0,0,0,34)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_total_delivered_transactions','Total Delivered Transaction','','',1,0,0,0,34)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_prepaid_transactions','Prepaid Transactions','','',1,0,0,0,34)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_payment_transactions','Payment Transactions','','',1,0,0,0,34)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_cash_transactions','Cash Transactions','','',1,0,0,0,34)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_card_transactions','Card Transactions','','',1,0,0,0,34)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_collected_by_cash','Collected By Cash','','',1,0,0,0,34)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_collected_by_card','Collected By Card','','',1,0,0,0,34)
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220606151256_SeedLocalizationStaticKeys2')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220606151256_SeedLocalizationStaticKeys2', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220606211658_ResetConfigurationalSeededData')
BEGIN

    --Delete existing Configurational data
    delete from tblCommonLocalizations where IsConfigurationalData = 1

    -- Peripheral Types
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select cast(t.[Id] as varchar) + '_8', t.[Name], '', '', 1, 0, 0, 1, 8 --ScreenId 
    from tblCommonPeripheralsTypes t

    -- Organization Types
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select cast(t.[Id] as varchar) + '_14', t.[Name], '', '', 1, 0, 0, 1, 14 --ScreenId 
    from tblCommonOrganizationType t

    -- Global Messages (Total Care database)
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select cast(t.[Id] as varchar) + '_25', t.[Description], '', '', 1, 0, 0, 1, 25 --ScreenId 
    from [TotalCare].dbo.tblTCGlobalMessages t

    -- Global Categories (Total Care database)
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select cast(t.[Id] as varchar) + '_26', t.[Description], '', '', 1, 0, 0, 1, 26 --ScreenId 
    from [TotalCare].dbo.tblTCGlobalCategories t

    -- Report Upload (Report Name, Menu Name, Report Description)
    -- Report Name
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select cast(t.[Id] as varchar) + '_1_32', t.ReportName, '', '', 1, 0, 0, 1, 32 --ScreenId 
    from Reports t

    -- Menu Name
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select cast(t.[Id] as varchar) + '_2_32', t.ReportMenuName, '', '', 1, 0, 0, 1, 32 --ScreenId 
    from Reports t

    -- Report Description
    INSERT INTO tblCommonLocalizations
    ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
    select cast(t.[Id] as varchar) + '_3_32', t.[Description], '', '', 1, 0, 0, 1, 32 --ScreenId 
    from Reports t

END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220606211658_ResetConfigurationalSeededData')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220606211658_ResetConfigurationalSeededData', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220607093059_SeedStaticKeysInLocalization2')
BEGIN

    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('audit','Audit','','',1,0,0,0,16)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('locations','Locations','','',1,0,0,0,18)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_configuration','Machine Configuration','','',1,0,0,0,17)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_configurations','Machine Configurations','','',1,0,0,0,17)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_families','Machine Families','','',1,0,0,0,9)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machine_models','Machine Models','','',1,0,0,0,10)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('machines','Machines','','',1,0,0,0,11)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organizations','Organizations','','',1,0,0,0,6)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('organization_types','Organization Types','','',1,0,0,0,14)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripherals','Peripherals','','',1,0,0,0,7)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripherals_types','Peripheral Types','','',1,0,0,0,8)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('peripheral_types','Peripheral Types','','',1,0,0,0,8)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('role','Role','','',1,0,0,0,3)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('roles','Roles','','',1,0,0,0,3)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_point_groups','Service Groups','','',1,0,0,0,19)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('service_points','Service Points','','',1,0,0,0,20)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('translation','Translation','','',1,0,0,0,33)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('user_groups','User Groups','','',1,0,0,0,5)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('users','Users','','',1,0,0,0,2)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('user_types','User Types','','',1,0,0,0,15)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('working_schedules','Working Schedules','','',1,0,0,0,13)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('global_messages','Global Messages','','',1,0,0,0,25)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('global_categories','Global Categories','','',1,0,0,0,26)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('catalogue_message_configuration','Source Messages','','',1,0,0,0,28)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('consoles','Monitoring Consoles','','',1,0,0,0,23)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('all_messages','All Messages','','',1,0,0,0,24)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('tc_service_points','Service Points','','',1,0,0,0,29)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('services_and_rules','Services And Rules','','',1,0,0,0,31)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('suspect_transactions','Suspect Transactions','','',1,0,0,0,21)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('detailed_transactions','Detailed Transations','','',1,0,0,0,22)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('daily_transactions','Daily Transactions','','',1,0,0,0,34)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('adminReports','Upload Report','','',1,0,0,0,32)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('report_name','Report Name','','',1,0,0,0,32)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('report_menu_name','Report Menu Name','','',1,0,0,0,32)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('report_description','Report Description','','',1,0,0,0,32)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('report_type','Report Type','','',1,0,0,0,32)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('active_report','Active Report','','',1,0,0,0,32)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('data_source','Data Source','','',1,0,0,0,32)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('report_applications','Applications','','',1,0,0,0,32)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('reports','Reports','','',1,0,0,0,32)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('report_active','Active','','',1,0,0,0,32)
    INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('report_in_active','InActive','','',1,0,0,0,32)
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220607093059_SeedStaticKeysInLocalization2')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220607093059_SeedStaticKeysInLocalization2', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220607093307_SeedLocalizationScreenNewColumns')
BEGIN

    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220607093307_SeedLocalizationScreenNewColumns')
BEGIN
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (175, 33, N'screens.screenName ', 1, 0, 0, 0, 1),
    (176, 33, N'isConfigurationalData', 1, 0, 0, 0, 1)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220607093307_SeedLocalizationScreenNewColumns')
BEGIN
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220607093307_SeedLocalizationScreenNewColumns')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220607093307_SeedLocalizationScreenNewColumns')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220607093307_SeedLocalizationScreenNewColumns', N'5.0.1');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220607110947_AddMissingProductionMigrations')
BEGIN

    exec sp_executesql N'
      update [Screens] set ScreenName = ''tc_service_points'', [ApplicationId] = 3 where ScreenName = ''tc_dashboard'' and Id = 29'

    if not exists (select * from Screens s where s.id = 30)
    begin
     SET IDENTITY_INSERT [dbo].[Screens] ON 
                    INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ApplicationId]) 
                    VALUES (30, N'tc_dashboard', 1, 0, 0, 3)
                    SET IDENTITY_INSERT [dbo].[Screens] OFF
    end

    if not exists (select * from ScreenColumns where id = 112)
    begin
    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (112, 29, N'holidayProfile.name', 1, 0, 0, 0, 1)
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
    end

    if not exists (select * from ScreenColumns where id = 113)
    begin
    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (113, 29, N'location.name', 1, 0, 0, 0, 1)
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
    end

    if not exists (select * from ScreenColumns where id = 114)
    begin
    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (114, 29, N'workingSchedule.name', 1, 0, 0, 0, 1)
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
    end

    if not exists (select * from ScreenColumns where id = 115)
    begin
    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (115, 29, N'inactivationReason.name', 1, 0, 0, 0, 1)
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
    end

    if not exists (select * from ScreenColumns where id = 116)
    begin
    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (116, 29, N'machine.name', 1, 0, 0, 0, 1)
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
    end

    if exists (select * from ScreenColumns where id = 102)
    begin
    -- Update Message Catalogue Screen Columns
    update [dbo].[ScreenColumns] set [ScreenId] = 29 where [Id] = 102 
    end


    if not exists (select * from ScreenColumns sc where sc.id = 117)
    begin
    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (117, 29, N'name', 1, 0, 0, 0, 1)
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
    end

    if not exists (select * from ScreenColumns sc where sc.id = 118)
    begin
    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (118, 29, N'code', 1, 0, 0, 0, 1)
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
    end

    if not exists (select * from ScreenColumns sc where sc.id = 119)
    begin
    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (119, 29, N'ipAddress', 1, 0, 0, 0, 1)
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
    end

    if not exists (select * from ScreenColumns sc where sc.id = 120)
    begin
    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (120, 29, N'computerName', 1, 0, 0, 0, 1)
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
    end

    if not exists (select * from ScreenColumns sc where sc.id = 121)
    begin
    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (121, 29, N'activationDate', 1, 0, 0, 0, 1)
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
    end

    if not exists (select * from ScreenColumns sc where sc.id = 122)
    begin
    SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
    INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
    (122, 29, N'inactivationDate', 1, 0, 0, 0, 1)
    SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
    end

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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20220607110947_AddMissingProductionMigrations')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20220607110947_AddMissingProductionMigrations', N'5.0.1');
END;
GO

if not exists (select * from [tblCommonLocalizations] where [key] = 'screenName')
begin
insert into [tblCommonLocalizations] ([English],[Greek],[Spanish],[IsActive],[CreatedAt],[UpdatedAt],[IsConfigurationalData],[Key],[ScreenId])
values ('Screen Name', '', '', 1, 0, 0, 0, 'screenName', 33)
end

if not exists (select * from [tblCommonLocalizations] where [key] = 'isConfigurationalData')
begin
insert into [tblCommonLocalizations] ([English],[Greek],[Spanish],[IsActive],[CreatedAt],[UpdatedAt],[IsConfigurationalData],[Key],[ScreenId])
values ('Is Configurational Data', '', '', 1, 0, 0, 0, 'isConfigurationalData', 33)
end

if not exists (select * from applications where id = 4)
begin
    insert into applications values ('reports_manager', 1, 0, 0)
end


if not exists (select * from RoleScreen where RoleId = 1 and ScreenId = 30)
begin
	insert into roleScreen values (1, 30, 1, 1, 0, 0)
end

COMMIT;
GO

