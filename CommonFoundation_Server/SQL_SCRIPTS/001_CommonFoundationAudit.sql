
USE [master]
GO

/****** Object:  Database [CommonFoundationAudit]    Script Date: 6/17/2022 5:28:04 PM ******/
CREATE DATABASE [CommonFoundationAudit]
GO


USE [CommonFoundationAudit]
GO


IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [CommonFoundationAudit].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO

ALTER DATABASE [CommonFoundationAudit] SET ANSI_NULL_DEFAULT OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET ANSI_NULLS OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET ANSI_PADDING OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET ANSI_WARNINGS OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET ARITHABORT OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET AUTO_CLOSE OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET AUTO_SHRINK OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET AUTO_UPDATE_STATISTICS ON 
GO

ALTER DATABASE [CommonFoundationAudit] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET CURSOR_DEFAULT  GLOBAL 
GO

ALTER DATABASE [CommonFoundationAudit] SET CONCAT_NULL_YIELDS_NULL OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET NUMERIC_ROUNDABORT OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET QUOTED_IDENTIFIER OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET RECURSIVE_TRIGGERS OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET  DISABLE_BROKER 
GO

ALTER DATABASE [CommonFoundationAudit] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET TRUSTWORTHY OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET PARAMETERIZATION SIMPLE 
GO

ALTER DATABASE [CommonFoundationAudit] SET READ_COMMITTED_SNAPSHOT OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET HONOR_BROKER_PRIORITY OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET RECOVERY SIMPLE 
GO

ALTER DATABASE [CommonFoundationAudit] SET  MULTI_USER 
GO

ALTER DATABASE [CommonFoundationAudit] SET PAGE_VERIFY CHECKSUM  
GO

ALTER DATABASE [CommonFoundationAudit] SET DB_CHAINING OFF 
GO

ALTER DATABASE [CommonFoundationAudit] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO

ALTER DATABASE [CommonFoundationAudit] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO

ALTER DATABASE [CommonFoundationAudit] SET DELAYED_DURABILITY = DISABLED 
GO

ALTER DATABASE [CommonFoundationAudit] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO

ALTER DATABASE [CommonFoundationAudit] SET QUERY_STORE = OFF
GO

ALTER DATABASE [CommonFoundationAudit] SET  READ_WRITE 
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

CREATE TABLE [Audits] (
    [Id] int NOT NULL IDENTITY,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAt] bigint NOT NULL,
    [UpdatedAt] bigint NOT NULL,
    [AuditDateTimeUtc] bigint NOT NULL,
    [AuditType] nvarchar(30) NOT NULL,
    [AuditUser] nvarchar(50) NOT NULL,
    [TableName] nvarchar(max) NOT NULL,
    [KeyValues] nvarchar(max) NOT NULL,
    [OldValues] nvarchar(max) NOT NULL,
    [NewValues] nvarchar(max) NOT NULL,
    [ChangedColumns] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Audits] PRIMARY KEY ([Id])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20201028092455_initial-structure', N'5.0.1');
GO

COMMIT;
GO

