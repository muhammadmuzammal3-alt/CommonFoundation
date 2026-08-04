




-- 		********************************************************
-- 		*                                                      *
-- 		*        CREATE 3 DEMO SERVICE POINTS                  *
--      *                                                      *
--      *    RUN this Script after Phase 1 script (if needed)  *
-- 		*                                                      *
-- 		********************************************************




--  https://tableconvert.com/excel-to-sql

print ''
print '>>>>>>>>> REQUIRE IIS RESTART <<<<<<<<<<<<<'
print ''

declare @id int,@id2 int,@count int,@extid int ,@code [nvarchar](150),@Description [nvarchar](150),@maxid int, @c int
declare @PeripheralCode [nvarchar](150), @MachineFamilyId int, @PeripheralId int,@FamilyCode [nvarchar](150)
declare @GlobalCategory [nvarchar](150), @Severity [nvarchar](150),@Source [nvarchar](150)
declare @SourceId int, @SeverityId int, @ColourId int, @GlobalCategoryId int

/**************************************************************
				 DELETIONS
**************************************************************/
use [CommonFoundation]

delete [tblCommonServicePointGroups]


delete tblCommonServicePointMachineHistory
delete [tblCommonMachines]
delete [tblCommonMachineConfigurations]

delete [tblCommonLocations]
delete [tblCommonAddresses]
delete [tblCommonCities]
delete [tblCommonCountries]


delete [tblCommonOrganizations]  where id>1

delete[tblCommonHolidayProfilesDetail]
delete[tblCommonHolidayProfiles]

delete [tblCommonServicePointGroups]
delete [tblCommonServicePoints]

delete [tblCommonWorkingSchedulesDetail]
delete [tblCommonWorkingSchedules]


use [TotalCare]

delete [tblTCServicePoints]






/**************************************************************
				Common Organizations
**************************************************************/
USE [CommonFoundation]

SET IDENTITY_INSERT dbo.[tblCommonOrganizations] ON; 

INSERT INTO [dbo].[tblCommonOrganizations]
           (Id
		   ,[OrganizationTypeId]
           ,[Name]
           ,[AddressId]
           ,[Phone]
           ,[Email]
           ,[Fax]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt]
           ,[ReportHeader1]
           ,[ReportHeader2]
           ,[ReportHeader3]
           ,[FilePath]
           ,[DateFormatId]
           ,[ThousandSeparatorId]
           ,[DecimalSeparatorId])
     VALUES 
	-- (1,	1,	'Unixfor',	1,	'2109987500',	'unixfor@unixfor.gr',	'2109987500',	1,	0,	0,	NULL,	NULL,	NULL,	NULL,	1,	1,	1),
	 (2,	6,	'ΔΕΗ'	,0,	'21011111111',	'gei@geigreece.gr',	'21022222222',	1,	1658479106,	1658479106,	NULL,	NULL,	NULL,	NULL,	2,	2,	1),
	 (3,	6,	'ΣΚΛ'	,0,	'21033333333',	'skl@sklgreece.gr',	'21044444444',	1,	1658479106,	1658479106,	NULL,	NULL,	NULL,	NULL,	1,	1,	1)

DBCC CHECKIDENT ([tblCommonOrganizations], RESEED, 4)

SET IDENTITY_INSERT dbo.[tblCommonOrganizations] OFF; 



/**************************************************************
				Common MachineConfigurations
**************************************************************/
USE [CommonFoundation]

SET IDENTITY_INSERT dbo.[tblCommonMachineConfigurations] ON; 


INSERT INTO [dbo].[tblCommonMachineConfigurations]
           (Id
		   ,[Name]
           ,[Code]
           ,[MachineModelId]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt])
     VALUES
           (1,	'OPT 1',	'OPT00001',	48,	1,	1658409959,	1658409959),
           (2,	'OPT 2',	'OPT00002',	48,	1,	1658409959,	1658409959)

DBCC CHECKIDENT ([tblCommonMachineConfigurations], RESEED, 3)

SET IDENTITY_INSERT dbo.[tblCommonMachineConfigurations] OFF; 

/**************************************************************
				Common Machines
**************************************************************/
USE [CommonFoundation]

SET IDENTITY_INSERT dbo.[tblCommonMachines] ON; 

INSERT INTO [dbo].[tblCommonMachines]
           (Id
		   ,[MachineConfigurationId]
           ,[SerialNumber]
           ,[ProductionDate]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt])
     VALUES
           (1,	1,	'SN0001234',	1656795600,	1,	1658409981,	1658409981),
		   (2,	2,	'SN0002235',	1656795600,	1,	1658409981,	1658409981)
GO

DBCC CHECKIDENT ([tblCommonMachines], RESEED, 3)

SET IDENTITY_INSERT dbo.[tblCommonMachines] OFF; 

/**************************************************************
				Common Countries
**************************************************************/

USE [CommonFoundation]

SET IDENTITY_INSERT dbo.[tblCommonCountries] ON; 

INSERT INTO [dbo].[tblCommonCountries]
           (Id
		   ,[Code]
           ,[Name]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt])
     VALUES
           (1,	'GR',	'Greece',	1,	1658409496,	1658409496),
		   (2,	'IT',	'Italy',	1,	1658409496,	1658409496)

DBCC CHECKIDENT ([tblCommonCountries], RESEED, 3)

 SET IDENTITY_INSERT dbo.[tblCommonCountries] OFF; 


 /**************************************************************
				Common Cities
**************************************************************/

USE [CommonFoundation]

SET IDENTITY_INSERT dbo.[tblCommonCities] ON; 

INSERT INTO [dbo].[tblCommonCities]
           (Id
		   ,[Name]
           ,[NameLatin]
           ,[CountyId]
           ,[CountryId]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt])
     VALUES
           (1,	'Athina', 'Athina',	NULL,	1,	1,	1658409496,	1658409496),
			(2,	'Athens','Athens',	NULL,	1,	1,	1658479640,	1658479640),
			(3,	'Marano Equo',	'Marano Equo',	NULL,	2,	1,	1658482140,	1658482140)

DBCC CHECKIDENT ([tblCommonCities], RESEED, 4)

 SET IDENTITY_INSERT dbo.[tblCommonCities] OFF; 


 /**************************************************************
				Common Addresses
**************************************************************/

USE [CommonFoundation]

SET IDENTITY_INSERT dbo.[tblCommonAddresses] ON; 

USE [CommonFoundation]
GO

INSERT INTO [dbo].[tblCommonAddresses]
           (Id
		   ,[StreetName]
           ,[StreetNumber]
           ,[PostCode]
           ,[AreaId]
           ,[CityId]
           ,[Longitude]
           ,[Latitude]
           ,[StateProvinceRegion]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt])
     VALUES
           (1,	'Κυθήρων', 	12,	'18876',	NULL,	NULL,	NULL,	NULL,	NULL,	1,	0,	0),
		(2,	'Κων/νου Μεταξά',	12,	'106 81',	NULL,	1,	NULL	,NULL	,'Αττική',	0,	1658409496,	1658481227),
		(3,	'Μητροπόλεως',	5,	'105 57',	NULL,	2,	NULL,	NULL,	'Αττική',	0,	1658479640,	1658479758),
		(4,	'Via Roma',	45	,'00020',	NULL,	3,	13.015325,	41.994426,	'',	1,	1658482140,	1658482140)

DBCC CHECKIDENT ([tblCommonAddresses], RESEED, 5)

 SET IDENTITY_INSERT dbo.[tblCommonAddresses] OFF; 


 
 /**************************************************************
				Common ServicePointGroups
**************************************************************/

USE [CommonFoundation]

SET IDENTITY_INSERT dbo.[tblCommonServicePointGroups] ON; 

INSERT INTO [dbo].[tblCommonServicePointGroups]
           (Id
		   ,[Code]
           ,[Name]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt])
     VALUES
           (1,	'SPGLC001',	'Local Service point  Group	1',1,	1658409334,	1658409334),
		   (2,	'SPGLC002',	'Local Service point  Group	2',1,	1658409334,	1658409334)

DBCC CHECKIDENT ([tblCommonServicePointGroups], RESEED, 3)

 SET IDENTITY_INSERT dbo.[tblCommonServicePointGroups] OFF; 



  /**************************************************************
				Common holidays Profiles
**************************************************************/

USE [CommonFoundation]

SET IDENTITY_INSERT dbo.[tblCommonHolidayProfiles] ON; 


INSERT INTO [dbo].[tblCommonHolidayProfiles]
           (id
		   ,[OrganizationId]
           ,[Name]
           ,[Description]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt])
     VALUES
           (1,	1,	'Greek Holiday Profile',	'Greek holiday Profile',	1,	1658409703,	1658409703)
GO


DBCC CHECKIDENT ([tblCommonHolidayProfiles], RESEED, 2)

 SET IDENTITY_INSERT dbo.[tblCommonHolidayProfiles] OFF; 



   /**************************************************************
				Common holidays Profiles Detail
**************************************************************/

USE [CommonFoundation]

SET IDENTITY_INSERT dbo.[tblCommonHolidayProfilesDetail] ON; 


INSERT INTO [dbo].[tblCommonHolidayProfilesDetail]
           (Id
		   ,[HolidayProfileId]
           ,[Name]
           ,[Date]
           ,[ToDate]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt]
           ,[Stable])
     VALUES
           (1,	1,	'Greek holiday Profile',	'1640988000',	NULL,	1,	1658409703,	1658409703,	1),
           (2,	1,	'National Day',	'1666904400',	NULL,	1,	1658409703,	1658409703,	1)
GO




DBCC CHECKIDENT ([tblCommonHolidayProfilesDetail], RESEED, 3)

 SET IDENTITY_INSERT dbo.[tblCommonHolidayProfilesDetail] OFF; 




  /**************************************************************
				Common WorkingSchedules
**************************************************************/

USE [CommonFoundation]

SET IDENTITY_INSERT dbo.[tblCommonWorkingSchedules] ON; 


INSERT INTO [dbo].[tblCommonWorkingSchedules]
           (Id
		   ,[OrganizationId]
           ,[Name]
           ,[Code]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt])
     VALUES
           (1,	1,	'Stores working Schedule',	'SWSA001',	1,	1658409807,	1658409807)



DBCC CHECKIDENT ([tblCommonWorkingSchedules], RESEED, 2)

 SET IDENTITY_INSERT dbo.[tblCommonWorkingSchedules] OFF; 

  /**************************************************************
				Common WorkingSchedules Detail
**************************************************************/

USE [CommonFoundation]

SET IDENTITY_INSERT dbo.[tblCommonWorkingSchedulesDetail] ON; 


INSERT INTO [dbo].[tblCommonWorkingSchedulesDetail]
           (Id
		   ,[WorkingScheduleId]
           ,[DayInWeek]
           ,[ScheduleType]
           ,[StartTime]
           ,[EndTime]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt])
     VALUES
           (1,	1,	1,	2,	'08:45',	'22:00',	1,	1658409807,	1658409807),
(2,	1,	2,	2,	'08:45',	'20:00',	1,	1658409807,	1658409807),
(3,	1,	3,	2,	'08:45',	'17:00',	1,	1658409807,	1658409807),
(4,	1,	4,	2,	'08:45',	'17:00',	1,	1658409807,	1658409807),
(5,	1,	5,	2,	'08:45',	'17:00',	1,	1658409807,	1658409807),
(6,	1,	6,	2,	'08:45',	'15:00',	1,	1658409807,	1658409807)
GO





DBCC CHECKIDENT ([tblCommonWorkingSchedulesDetail], RESEED, 7)

 SET IDENTITY_INSERT dbo.[tblCommonWorkingSchedulesDetail] OFF; 



 /**************************************************************
				Common Locations
**************************************************************/

USE [CommonFoundation]

SET IDENTITY_INSERT dbo.[tblCommonLocations] ON; 

INSERT INTO [dbo].[tblCommonLocations]
           ([Id]
		   ,[OrganizationId]
           ,[AddressId]
           ,[HolidayProfileId]
           ,[WorkingScheduleId]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt])
     VALUES (1,	1,	2,	1,	1,	1,	1658409496,	1658409496),
	        (2,	2,	3,	1,	1,	1,	1658479640,	1658479758)

DBCC CHECKIDENT ([tblCommonLocations], RESEED, 3)

 SET IDENTITY_INSERT dbo.[tblCommonLocations] OFF; 




  /**************************************************************
				Common ServicePoints
**************************************************************/

USE [CommonFoundation]

SET IDENTITY_INSERT dbo.[tblCommonServicePoints] ON; 

INSERT INTO [dbo].[tblCommonServicePoints]
           (Id
		   ,[Code]
           ,[Name]
           ,[LocationId]
           ,[WorkingScheduleId]
           ,[HolidayProfileId]
           ,[MachineId]
           ,[InactivationDate]
           ,[InactivationReasonId]
           ,[IPAddress]
           ,[ComputerName]
           ,[IsIPAddressSelected]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt]
           ,[IsActivated])
     VALUES
           (1,	'SP00001',	'First Service Point',	1,	1,	1,	1,	NULL,	NULL,	'192.168.1.1',	'ATHNA',	0,	1,	1658410044,	1658412496,	1),
		   (2,	'SP00002',	'Second Service Point',	1,	1,	1,	1,	NULL,	NULL,	'192.168.1.2',	'ATHNA',	0,	1,	1658410044,	1658412496,	1),
		   (3,	'SP00003',	'Third Service Point',	1,	1,	1,	1,	NULL,	NULL,	'192.168.1.3',	'ATHNA',	0,	1,	1658410044,	1658412496,	1)

DBCC CHECKIDENT ([tblCommonServicePoints], RESEED, 4)

 SET IDENTITY_INSERT dbo.[tblCommonServicePoints] OFF; 


  /**************************************************************
				TotalCare ServicePoints
**************************************************************/

USE [TotalCare]

SET IDENTITY_INSERT dbo.[tblTCServicePoints] ON; 



INSERT INTO [dbo].[tblTCServicePoints]
           (Id
		   ,[ServicePointId]
           ,[Code]
           ,[Status]
           ,[MessageCatalogueId]
           ,[TimeStatusChanged]
           ,[CreatedAt]
           ,[IsActive]
           ,[UpdatedAt]
           ,[DowntimeMessageCategoryId])
     VALUES
           (1,	1,	'SP00001',	0,	1,	'2022-07-21 17:08:16.107',	1658412496,	1,	1658412496,	NULL),
		    (2,	2,	'SP00002',	0,	1,	'2022-07-21 17:08:16.107',	1658412496,	1,	1658412496,	NULL),
			(3,	3,	'SP00003',	0,	1,	'2022-07-21 17:08:16.107',	1658412496,	1,	1658412496,	NULL)

DBCC CHECKIDENT ([tblTCServicePoints], RESEED, 4)

 SET IDENTITY_INSERT dbo.[tblTCServicePoints] OFF; 


/**************************************************************
				 SET IDENTITY_INSERT  OFF
**************************************************************/
USE [CommonFoundation]
SET IDENTITY_INSERT dbo.[tblCommonServicePointGroups] OFF; 
SET IDENTITY_INSERT dbo.[tblCommonLocations] OFF; 
 SET IDENTITY_INSERT dbo.[tblCommonOrganizations] OFF;
  SET IDENTITY_INSERT dbo.[tblCommonCountries] OFF; 
   SET IDENTITY_INSERT dbo.[tblCommonCities] OFF; 
   SET IDENTITY_INSERT dbo.[tblCommonAddresses] OFF; 

    SET IDENTITY_INSERT dbo.[tblCommonLocations] OFF; 
    SET IDENTITY_INSERT dbo.[tblCommonServicePointGroups] OFF; 
	 
	SET IDENTITY_INSERT dbo.[tblCommonMachineConfigurations] OFF; 

	SET IDENTITY_INSERT dbo.[tblCommonMachines] OFF; 
	SET IDENTITY_INSERT dbo.[tblCommonServicePoints] OFF; 
	 SET IDENTITY_INSERT dbo.[tblCommonHolidayProfilesDetail] OFF; 


	 SET IDENTITY_INSERT dbo.[tblCommonWorkingSchedules] OFF; 
	 SET IDENTITY_INSERT dbo.[tblCommonWorkingSchedulesDetail] OFF; 


	 USE [TotalCare]
	  SET IDENTITY_INSERT dbo.[tblTCServicePoints] OFF; 

print ''
print '>>>>>>>>> REQUIRE IIS RESTART <<<<<<<<<<<<<'
print ''



