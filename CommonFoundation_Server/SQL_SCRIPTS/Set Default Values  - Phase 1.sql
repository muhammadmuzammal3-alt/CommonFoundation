



-- *******************************************************************************
-- *         							                                         *
-- *    FILL TABLES WITH INITIAL VALUES, COMMON VALUES FOR EVERY INSTALLATION    *
-- *																			 *
-- *    tables: MachineModels, Peripherals, PeripheralsTypes, MachineFamilies    *
-- *            GlobalMessages, MessageCloseBy, MessageCatalogueMapping          *
-- *                                                                             *
-- *     RUN this Script after the scripts that create the DB structure          *
-- *                              							                     *
-- *******************************************************************************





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

delete [tblCommonMachineModelPeripherals]
delete tblCommonMachineModels
delete [tblCommonPeripherals]
delete tblCommonPeripheralsTypes
delete [tblCommonLocalizations] where ScreenId=8 and IsConfigurationalData=1 -- Peripheral Types Localized strings
delete [tblCommonMachineFamilies]
delete [tblCommonLocalizations] where ScreenId=26 and IsConfigurationalData=1 -- Global Categories Localized strings

use [TotalCare]

delete tblTCMessageCloseBy
delete tblTCMessageCatalogueMapping
delete tblTCGlobalMessages

delete [tblTCGlobalCategories]
delete [tblTCMessageCatalogues]


/**************************************************************
				 PeripheralsTypes
**************************************************************/

use [CommonFoundation]
DECLARE @tableCommonPeripheralsTypes TABLE (
    [Id] [int] ,
	[Code] [int] NOT NULL,
	[Name] [nvarchar](50) NULL,
	[IsActive] [bit] NULL,
	[CreatedAt] [bigint] NOT NULL,
	[UpdatedAt] [bigint] NOT NULL)

INSERT INTO @tableCommonPeripheralsTypes (Id,Code,Name,IsActive,CreatedAt,UpdatedAt)
VALUES
   ('1', '300110', 'BANKNOTE ACCEPTORS', '1', '1657698550', '1657698550'),
    ('2', '300111', 'BNA/R ACCESSORIES', '1', '1657698550', '1657698550'),
    ('3', '300112', 'BNA/R REPAIR MATERIALS', '1', '1657698550', '1657698550'),
    ('4', '300120', 'BANKNOTE RECYCLERS', '1', '1657698550', '1657698550'),
    ('5', '300130', 'BANKNOTE DISPENSERS', '1', '1657698550', '1657698550'),
    ('6', '300131', 'BND ACCESSORIES', '1', '1657698550', '1657698550'),
    ('7', '300132', 'BND REPAIR MATERIALS', '1', '1657698550', '1657698550'),
    ('8', '300501', 'COIN ACCEPTORS', '1', '1657698550', '1657698550'),
    ('9', '300502', 'COIN DISPENSERS', '1', '1657698550', '1657698550'),
    ('10', '300503', 'COIN SORTERS', '1', '1657698550', '1657698550'),
    ('11', '300504', 'COIN RECYCLERS', '1', '1657698550', '1657698550'),
    ('12', '300510', 'COIN DEVICES ACCESSORIES', '1', '1657698550', '1657698550'),
    ('13', '300511', 'COIN DEVICES REPAIR MATERIALS', '1', '1657698550', '1657698550'),
    ('14', '301001', 'EMV DEVICES', '1', '1657698550', '1657698550'),
    ('15', '301501', 'CONTACт CARD READERS', '1', '1657698550', '1657698550'),
    ('16', '301502', 'CONTACтLESS CARD READERS', '1', '1657698550', '1657698550'),
    ('17', '301503', 'FINGERPRINT READERS', '1', '1657698550', '1657698550'),
    ('18', '302001', 'DELIVERY CARD DISPENSERS', '1', '1657698550', '1657698550'),
    ('19', '302002', 'PRINT&DELIVERY CARD DISPENSERS', '1', '1657698550', '1657698550'),
    ('20', '302501', 'CARD SCANNERS', '1', '1657698550', '1657698550'),
    ('21', '302502', 'BARCODE SCANNERS', '1', '1657698550', '1657698550'),
    ('22', '302503', 'DOCUMENT SCANNERS', '1', '1657698550', '1657698550'),
    ('23', '302505', 'SIGNATURE PADS', '1', '1657698550', '1657698550'),
    ('24', '302506', 'SCANNERS REPAIR MATERIALS', '1', '1657698550', '1657698550'),
    ('25', '302507', 'SCANNERS ACCESSORIES', '1', '1657698550', '1657698550'),
    ('26', '303001', 'RECEIPT PRINTERS', '1', '1657698550', '1657698550'),
    ('27', '303002', 'TICKET PRINTERS', '1', '1657698550', '1657698550'),
    ('28', '303003', 'LOG PRINTERS', '1', '1657698550', '1657698550'),
    ('29', '303004', 'LASER PRINTERS', '1', '1657698550', '1657698550'),
    ('30', '303005', 'PASSBOOK PRINTERS', '1', '1657698550', '1657698550'),
    ('31', '303095', 'PRINTERS ACCESSORIES', '1', '1657698550', '1657698550'),
    ('32', '303096', 'PRINTERS REPAIR MATERIALS', '1', '1657698550', '1657698550'),
    ('33', '303501', 'NON TOUCH MONITORS', '1', '1657698550', '1657698550'),
    ('34', '303502', 'TOUCH MONITORS', '1', '1657698550', '1657698550'),
    ('35', '303503', 'TOUCH WIDE MONITORS', '1', '1657698550', '1657698550'),
    ('36', '303504', 'TOUCH ANTIVANDAL MONITORS', '1', '1657698550', '1657698550'),
    ('37', '304001', 'DESKTOP PC', '1', '1657698550', '1657698550'),
    ('38', '304005', 'INDUSTRIAL PC', '1', '1657698550', '1657698550'),
    ('39', '304010', 'MOTHERBOARDS', '1', '1657698550', '1657698550'),
    ('40', '304015', 'сйкгяои дисйои', '1', '1657698550', '1657698550'),
    ('41', '304020', 'лмглес', '1', '1657698550', '1657698550'),
    ('42', '304025', 'епенеяцастес', '1', '1657698550', '1657698550'),
    ('43', '304030', 'йаятес цяажийым', '1', '1657698550', '1657698550'),
    ('44', '304035', 'йаятес дийтуоу', '1', '1657698550', '1657698550'),
    ('45', '304040', 'йаятес гвоу', '1', '1657698550', '1657698550'),
    ('46', '304045', 'CDROM', '1', '1657698550', '1657698550'),
    ('47', '304060', 'MODEM - ROUTER', '1', '1657698550', '1657698550'),
    ('48', '304065', 'MOUSE', '1', '1657698550', '1657698550'),
    ('49', '304501', 'UPS', '1', '1657698550', '1657698550'),
    ('50', '304502', 'KEYBOARDS', '1', '1657698550', '1657698550'),
    ('51', '304503', 'тяожодотийа', '1', '1657698550', '1657698550'),
    ('52', '304504', 'лотея', '1', '1657698550', '1657698550'),
    ('53', '304505', 'амелистгяес', '1', '1657698550', '1657698550'),
    ('54', '304506', 'алоятисея', '1', '1657698550', '1657698550'),
    ('55', '304507', 'лецажыма', '1', '1657698550', '1657698550'),
    ('56', '304508', 'йкеидаяиес', '1', '1657698550', '1657698550'),
    ('57', '304509', 'сусйеуес еидийым пяодиацяажым', '1', '1657698550', '1657698550'),
    ('58', '304510', 'аисхгтгяес', '1', '1657698550', '1657698550'),
    ('59', '304511', 'амтеммес', '1', '1657698550', '1657698550'),
    ('60', '304513', 'йалеяес', '1', '1657698550', '1657698550');

SET IDENTITY_INSERT dbo.[tblCommonPeripheralsTypes] ON; 

insert into [tblCommonPeripheralsTypes](Id,Code,Name,IsActive,CreatedAt,UpdatedAt) select * from @tableCommonPeripheralsTypes

set @id =1
select @count=count(*) from [tblCommonPeripheralsTypes]
while @id<=@count
begin
		select @Description=[Name] from [tblCommonPeripheralsTypes] where id=@id
		insert into [CommonFoundation].[dbo].[tblCommonLocalizations] ([English],[Greek],[Spanish],[IsActive],[CreatedAt],[UpdatedAt],[IsConfigurationalData],[Key],[ScreenId]) values(@Description,@Description,@Description,1,'1657710979','1657710979',1,convert(nvarchar(20), @id)+'_8',8)
		--update [tblCommonPeripheralsTypes] set [Name]=convert(nvarchar(20), @id)+'_8' where id=@id
		set @id=@id+1
end

select @maxid=max(Id)+1 from @tableCommonPeripheralsTypes
DBCC CHECKIDENT ([tblCommonPeripheralsTypes], RESEED, @maxid)

SET IDENTITY_INSERT dbo.[tblCommonPeripheralsTypes] OFF; 


/**************************************************************
				 Peripherals
**************************************************************/

use [CommonFoundation]
DECLARE @tableCommonPeripherals TABLE (
    [Id] [int] ,
	[Code] [nvarchar](50) NOT NULL,
	[Name] [nvarchar](50) NULL,
	[IsActive] [bit] NULL,
	[CreatedAt] [bigint] NOT NULL,
	[UpdatedAt] [bigint] NOT NULL,
	PeripheralTypeCode [nvarchar](150)NOT NULL,
	PeripheralTypeName [nvarchar](150)NOT NULL
	)

INSERT INTO @tableCommonPeripherals (Id,PeripheralTypeCode,PeripheralTypeName,Code,Name,IsActive,CreatedAt,UpdatedAt)
VALUES
    ('1', '300110', 'BANKNOTE ACCEPTORS', '000005', 'амацмыстгс ваят/тым бил-2060', '1', '0', '0'),
    ('2', '300110', 'BANKNOTE ACCEPTORS', '000006', 'амацмыстгс ваят/тым бил-2020', '1', '0', '0'),
    ('3', '300110', 'BANKNOTE ACCEPTORS', '000012', 'амацмыстгс ваят/тым FRONT LOAD CC', '1', '0', '0'),
    ('4', '300110', 'BANKNOTE ACCEPTORS', '003525', 'амацмыстгс ваят/тым BIM-2060 FACELIFT', '1', '0', '0'),
    ('5', '300110', 'BANKNOTE ACCEPTORS', '003786', 'амацмыстгс ваят/тым BIM-2020 FACELIFT', '1', '0', '0'),
    ('6', '300110', 'BANKNOTE ACCEPTORS', '006979', 'амацмыстгс ваят/тым SC8307 RS232', '1', '0', '0'),
    ('7', '300110', 'BANKNOTE ACCEPTORS', '007189', 'амацмыстгс ваят/тым UNIVERSAL ONE PL CC', '1', '0', '0'),
    ('8', '300110', 'BANKNOTE ACCEPTORS', '008056', 'амацмыстгс ваят/тым SCNL8327R', '1', '0', '0'),
    ('9', '300110', 'BANKNOTE ACCEPTORS', '008294', 'амацмыстгс ваят/тым SCN8327R RS232', '1', '0', '0'),
    ('10', '300110', 'BANKNOTE ACCEPTORS', '008530', 'амацмыстгс ваят/тым SCNL8527R', '1', '0', '0'),
    ('11', '300110', 'BANKNOTE ACCEPTORS', '008859', 'амацмыстгс ваят/тым SCNXL8327R', '1', '0', '0'),
    ('12', '300110', 'BANKNOTE ACCEPTORS', '010284', 'амацмыстгс ваят/тым NV200 SPECTRAL', '1', '0', '0'),
    ('13', '300110', 'BANKNOTE ACCEPTORS', '011233', 'амацм.ваят/тым CI NOTE LINE CI-20-00C', '1', '0', '0'),
    ('14', '300110', 'BANKNOTE ACCEPTORS', '012908', 'BANKNOTE ACCEPTOR MRX-SNF+CB', '1', '0', '0'),
    ('15', '300110', 'BANKNOTE ACCEPTORS', '012998', 'CI NOTE LINE CI-20-00S without CASHBOX', '1', '0', '0'),
    ('16', '300111', 'BNA/R ACCESSORIES', '000013', 'йасета 1000 ваят/тым MFL CC', '1', '0', '0'),
    ('17', '300111', 'BNA/R ACCESSORIES', '000291', 'йежакг амацмыстг ваятомолислатым CC', '1', '0', '0'),
    ('18', '300111', 'BNA/R ACCESSORIES', '006148', 'METAL BEZEL (CASHCODE)', '1', '0', '0'),
    ('19', '300111', 'BNA/R ACCESSORIES', '006980', 'UNIVERSAL BEZEL BLACK 84MM FOR MEI', '1', '0', '0'),
    ('20', '300111', 'BNA/R ACCESSORIES', '007078', 'MEMORY STICK-MFL CC', '1', '0', '0'),
    ('21', '300111', 'BNA/R ACCESSORIES', '008057', 'CASSETTE 1200 NOTES FOR SCNL8327R', '1', '0', '0'),
    ('22', '300111', 'BNA/R ACCESSORIES', '008059', 'METAL BEZEL FOR BNA', '1', '0', '0'),
    ('23', '300111', 'BNA/R ACCESSORIES', '008371', 'PLASTIC BEZEL FOR BNA BULK24', '1', '0', '0'),
    ('24', '300111', 'BNA/R ACCESSORIES', '008747', 'BANKNOTE FEEDER UNIT', '1', '0', '0'),
    ('25', '300111', 'BNA/R ACCESSORIES', '008748', 'MOUNTING BRACKET FOR BNF', '1', '0', '0'),
    ('26', '300111', 'BNA/R ACCESSORIES', '008749', 'UNIVERSAL NOTE TRAY FOR BNF MW', '1', '0', '0'),
    ('27', '300111', 'BNA/R ACCESSORIES', '008867', 'SCxx CAM (G) (R) (bulk50)', '1', '0', '0'),
    ('28', '300111', 'BNA/R ACCESSORIES', '009769', 'CASSETTE 2200 NOTES FOR SCNXL 8327R', '1', '0', '0'),
    ('29', '300111', 'BNA/R ACCESSORIES', '010097', 'CASSETTE 600 NOTES FOR SCN8327R', '1', '0', '0'),
    ('30', '300111', 'BNA/R ACCESSORIES', '010243', 'NV200, 85mm METAL BEZEL', '1', '0', '0'),
    ('31', '300111', 'BNA/R ACCESSORIES', '010282', 'SELF ALIGNING BEZEL FOR NV200', '1', '0', '0'),
    ('32', '300111', 'BNA/R ACCESSORIES', '010283', 'BUNCH NOTE FEEDER', '1', '0', '0'),
    ('33', '300111', 'BNA/R ACCESSORIES', '010286', 'SMART PAYOUT TO THE HOST CABLE', '1', '0', '0'),
    ('34', '300111', 'BNA/R ACCESSORIES', '010431', 'пяосоьг амацм.ваят/тым CI-20-00', '1', '0', '0'),
    ('35', '300111', 'BNA/R ACCESSORIES', '010616', 'CASHBOX 2200 BANKNOTES FOR NV200 SPECTRA', '1', '0', '0'),
    ('36', '300111', 'BNA/R ACCESSORIES', '010675', 'UPPER SENSOR FOR MFL', '1', '0', '0'),
    ('37', '300111', 'BNA/R ACCESSORIES', '010676', 'LOWER SENSOR FOR MFL', '1', '0', '0'),
    ('38', '300111', 'BNA/R ACCESSORIES', '010677', 'GUIDE ASSEMBLY FOR MFL 0200055', '1', '0', '0'),
    ('39', '300111', 'BNA/R ACCESSORIES', '010678', 'GUIDE ASSEMBLY FOR MFL 0200057', '1', '0', '0'),
    ('40', '300111', 'BNA/R ACCESSORIES', '010680', 'CONTROLLER BOARD FOR MFL', '1', '0', '0'),
    ('41', '300111', 'BNA/R ACCESSORIES', '010684', 'LARGE DEPOSIT CASSETTE FOR CI NOTE LINE', '1', '0', '0'),
    ('42', '300111', 'BNA/R ACCESSORIES', '010975', 'POWER SUPPLY FOR CRM9250N', '1', '0', '0'),
    ('43', '300111', 'BNA/R ACCESSORIES', '011061', 'LOCK BARREL + RED KEY FOR CHASSIS', '1', '0', '0'),
    ('44', '300111', 'BNA/R ACCESSORIES', '011062', 'LOCK BARREL+YELLOW KEY FOR DEPOSIT CASSE', '1', '0', '0'),
    ('45', '300111', 'BNA/R ACCESSORIES', '011445', 'SPECTRAL PAYOUT MODULE', '1', '0', '0'),
    ('46', '300111', 'BNA/R ACCESSORIES', '011473', 'METAL BEZEL WITH BLUE LED', '1', '0', '0'),
    ('47', '300111', 'BNA/R ACCESSORIES', '011530', 'MRX BNF BANKNOTE - HEAD UNIT', '1', '0', '0'),
    ('48', '300111', 'BNA/R ACCESSORIES', '011531', 'MRX BANKNOTE RECYCLER - RECYCLER MODULE', '1', '0', '0'),
    ('49', '300111', 'BNA/R ACCESSORIES', '011532', 'CASH BOX MODULE - MRX BANKNOTE', '1', '0', '0'),
    ('50', '300111', 'BNA/R ACCESSORIES', '011533', 'LOADING BOX - MRX BANKNOTE', '1', '0', '0'),
    ('51', '300111', 'BNA/R ACCESSORIES', '011534', 'CASH BOX - MRX BANKNOTE', '1', '0', '0'),
    ('52', '300111', 'BNA/R ACCESSORIES', '011540', 'LOCK DOM 1 FOR CHA WAFER TYPE', '1', '0', '0'),
    ('53', '300111', 'BNA/R ACCESSORIES', '011541', 'LOCK DOM 2 FOR DCU WAFER TYPE', '1', '0', '0'),
    ('54', '300111', 'BNA/R ACCESSORIES', '011544', 'INNER COVER CHASSIS RIGHT', '1', '0', '0'),
    ('55', '300111', 'BNA/R ACCESSORIES', '011547', 'SAFETY SWITCH PLUG', '1', '0', '0'),
    ('56', '300111', 'BNA/R ACCESSORIES', '011553', 'CI NOTE HEAD UNIT C', '1', '0', '0'),
    ('57', '300111', 'BNA/R ACCESSORIES', '011554', 'CI NOTE TRANSPORT UNIT 20', '1', '0', '0'),
    ('58', '300111', 'BNA/R ACCESSORIES', '011564', 'MRX SNF BANKNOTE - HEAD UNIT', '1', '0', '0'),
    ('59', '300111', 'BNA/R ACCESSORIES', '011565', 'MRX BANKNOTE - LOADING MODULE', '1', '0', '0'),
    ('60', '300111', 'BNA/R ACCESSORIES', '011567', 'TRANSPORT UNIT 12', '1', '0', '0'),
    ('61', '300111', 'BNA/R ACCESSORIES', '011568', 'DISPENSE CASSETTE - CI NOTE LINE', '1', '0', '0'),
    ('62', '300111', 'BNA/R ACCESSORIES', '011569', 'STANDARD DEPOSIT CASSETTE - CI NOTE LINE', '1', '0', '0'),
    ('63', '300111', 'BNA/R ACCESSORIES', '011634', 'CASHBOX 1000 NOTES NV200', '1', '0', '0'),
    ('64', '300111', 'BNA/R ACCESSORIES', '011641', 'NV200 DOCKING INTERFACE', '1', '0', '0'),
    ('65', '300111', 'BNA/R ACCESSORIES', '011642', 'NV200S CHASSIS ASSY W/Fastener', '1', '0', '0'),
    ('66', '300111', 'BNA/R ACCESSORIES', '011644', 'NV200 SPECTRAL WITH UAP N', '1', '0', '0'),
    ('67', '300111', 'BNA/R ACCESSORIES', '011656', 'TRANSPORT UNIT 11', '1', '0', '0'),
    ('68', '300111', 'BNA/R ACCESSORIES', '011657', 'TRANSPORT UNIT 21', '1', '0', '0'),
    ('69', '300111', 'BNA/R ACCESSORIES', '011658', 'RECYCLING MODULE - CI NOTE LINE', '1', '0', '0'),
    ('70', '300111', 'BNA/R ACCESSORIES', '012457', 'CI NOTE HEAD UNIT F', '1', '0', '0'),
    ('71', '300111', 'BNA/R ACCESSORIES', '012458', 'TRANSPORT UNIT 22', '1', '0', '0'),
    ('72', '300111', 'BNA/R ACCESSORIES', '012477', 'CI NOTE GRAVITY LEVER', '1', '0', '0'),
    ('73', '300111', 'BNA/R ACCESSORIES', '012499', 'CASHBOX 1000NOTES NV200 (+CHASSIS)', '1', '0', '0'),
    ('74', '300111', 'BNA/R ACCESSORIES', '012500', 'MEI HEAD UNIT', '1', '0', '0'),
    ('75', '300111', 'BNA/R ACCESSORIES', '012645', 'CI NOTE TRANSPORT UNIT 13', '1', '0', '0'),
    ('76', '300111', 'BNA/R ACCESSORIES', '012901', 'HOUSING FOR MFL', '1', '0', '0'),
    ('77', '300111', 'BNA/R ACCESSORIES', '012902', 'POWER INTERFACE FOR MFL', '1', '0', '0'),
    ('78', '300111', 'BNA/R ACCESSORIES', '012985', 'CHASSIS CASH BOX - MRX BANKNOTE', '1', '0', '0'),
    ('79', '300111', 'BNA/R ACCESSORIES', '012986', 'CHASSIS LOADING/ RECYCER BOX - MRX', '1', '0', '0'),
    ('80', '300111', 'BNA/R ACCESSORIES', '012987', 'RECYCLER BOX - MRX BANKNOTE', '1', '0', '0'),
    ('81', '300111', 'BNA/R ACCESSORIES', '013016', 'LOCK DOM 3', '1', '0', '0'),
    ('82', '300111', 'BNA/R ACCESSORIES', '911658', 'RECYCLING MODULE - CI NOTE LINE', '1', '0', '0'),
    ('83', '300112', 'BNA/R REPAIR MATERIALS', '003075', 'BIM-2020 SPARE PARTS FOR CLUTCH.', '1', '0', '0'),
    ('84', '300112', 'BNA/R REPAIR MATERIALS', '003198', 'BIM 2020/2060 ALIGNMENT MOTOR', '1', '0', '0'),
    ('85', '300112', 'BNA/R REPAIR MATERIALS', '003199', 'BIM 2020/2060 CONTROL & DRIVER PC BOARD.', '1', '0', '0'),
    ('86', '300112', 'BNA/R REPAIR MATERIALS', '003202', 'BIM 2020/2060 SHUTTER STRIP ASSEMBLY', '1', '0', '0'),
    ('87', '300112', 'BNA/R REPAIR MATERIALS', '003204', 'BIM 2020/2060 CLOCK PHOTODETECTOR', '1', '0', '0'),
    ('88', '300112', 'BNA/R REPAIR MATERIALS', '003205', 'BIM 2020/2060 INPUT PHOTO DETECTOR', '1', '0', '0'),
    ('89', '300112', 'BNA/R REPAIR MATERIALS', '003206', 'BIM 2020/2060 PHOTODETECTOR CASH BOX PD8', '1', '0', '0'),
    ('90', '300112', 'BNA/R REPAIR MATERIALS', '003207', 'BIM 2020/2060 PHOTODETECTOR PD6+7', '1', '0', '0'),
    ('91', '300112', 'BNA/R REPAIR MATERIALS', '003208', 'BIM 2020/2060 COMB PLATE-4 ASSEMBLY', '1', '0', '0'),
    ('92', '300112', 'BNA/R REPAIR MATERIALS', '003209', 'BIM 2020/2060 GATE WING ASSY', '1', '0', '0'),
    ('93', '300112', 'BNA/R REPAIR MATERIALS', '003326', 'BIM 2020/2060 RETURN BUFFLE PLATE', '1', '0', '0'),
    ('94', '300112', 'BNA/R REPAIR MATERIALS', '003327', 'BIM 2020/2060 FRONT FRAME CLOSED', '1', '0', '0'),
    ('95', '300112', 'BNA/R REPAIR MATERIALS', '003328', 'BIM 2020/2060 CLOCK WHEEL (10mm)', '1', '0', '0'),
    ('96', '300112', 'BNA/R REPAIR MATERIALS', '003403', 'BIM 2020/2060 CONNECTOR PC BOARD ASSY.', '1', '0', '0'),
    ('97', '300112', 'BNA/R REPAIR MATERIALS', '003404', 'BIM 2020/2060 MAIN MOTOR ASSY', '1', '0', '0'),
    ('98', '300112', 'BNA/R REPAIR MATERIALS', '003405', 'BIM 2020/2060 ACTUATINGSOLENOID ASSY GA', '1', '0', '0'),
    ('99', '300112', 'BNA/R REPAIR MATERIALS', '003406', 'BIM 2020/2060 ACTUATING SOLENOID ASSY', '1', '0', '0'),
    ('100', '300112', 'BNA/R REPAIR MATERIALS', '003408', 'BIM 2020/2060 TENSION SPRING', '1', '0', '0'),
    ('101', '300112', 'BNA/R REPAIR MATERIALS', '004017', 'BELT SET TRANSITION BIM-2020', '1', '0', '0'),
    ('102', '300112', 'BNA/R REPAIR MATERIALS', '004585', 'CONNECTOR I/O BIM FACELIFT', '1', '0', '0'),
    ('103', '300112', 'BNA/R REPAIR MATERIALS', '004586', 'MAIN BOARD SUPPLY FACELIFT', '1', '0', '0'),
    ('104', '300112', 'BNA/R REPAIR MATERIALS', '008058', 'LOCKING MECHANISM FOR SCNx', '1', '0', '0'),
    ('105', '300112', 'BNA/R REPAIR MATERIALS', '009243', 'BIM 2020/2060 CLOCK WHEEL (8mm)', '1', '0', '0'),
    ('106', '300112', 'BNA/R REPAIR MATERIALS', '009461', 'BIM 2020 S08 TENSION SPRING', '1', '0', '0'),
    ('107', '300112', 'BNA/R REPAIR MATERIALS', '009710', 'DRIVE UNIT 2020 S08', '1', '0', '0'),
    ('108', '300112', 'BNA/R REPAIR MATERIALS', '009731', 'BIM 2020 S08 TRANSITION LEFT', '1', '0', '0'),
    ('109', '300112', 'BNA/R REPAIR MATERIALS', '010531', 'ACTUATING SOLENOID ASSY (INPUT)', '1', '0', '0'),
    ('110', '300112', 'BNA/R REPAIR MATERIALS', '010532', 'CLUTCH 2020 FACELIFT', '1', '0', '0'),
    ('111', '300112', 'BNA/R REPAIR MATERIALS', '010533', 'COMB PLATE 3', '1', '0', '0'),
    ('112', '300112', 'BNA/R REPAIR MATERIALS', '010535', 'SLIDE HOOK ASSY 2020', '1', '0', '0'),
    ('113', '300112', 'BNA/R REPAIR MATERIALS', '010545', 'UNIVERSAL LICENSE,200 DEN.PIDSY,12 YEARS', '1', '0', '0'),
    ('114', '300112', 'BNA/R REPAIR MATERIALS', '010630', 'INTERLOCKING S1.3 FOR CI NOTE LINE', '1', '0', '0'),
    ('115', '300112', 'BNA/R REPAIR MATERIALS', '010679', 'REMOVING TOOL FOR MFL', '1', '0', '0'),
    ('116', '300112', 'BNA/R REPAIR MATERIALS', '011116', 'DMO PLASTIC COVER FOR CR90', '1', '0', '0'),
    ('117', '300112', 'BNA/R REPAIR MATERIALS', '011536', 'INTERLOCKING VER.2', '1', '0', '0'),
    ('118', '300112', 'BNA/R REPAIR MATERIALS', '011537', 'CASHBOX GUIDE SHEET FOR CI NOTE', '1', '0', '0'),
    ('119', '300112', 'BNA/R REPAIR MATERIALS', '011538', 'BASIC BEZEL', '1', '0', '0'),
    ('120', '300112', 'BNA/R REPAIR MATERIALS', '011539', 'PUNCH PLATE Cpl IOM', '1', '0', '0'),
    ('121', '300112', 'BNA/R REPAIR MATERIALS', '011542', 'SWITCH CAM', '1', '0', '0'),
    ('122', '300112', 'BNA/R REPAIR MATERIALS', '011543', 'SOCKET INTERLOCKING AXIS', '1', '0', '0'),
    ('123', '300112', 'BNA/R REPAIR MATERIALS', '011546', 'BEARING CUM', '1', '0', '0'),
    ('124', '300112', 'BNA/R REPAIR MATERIALS', '011548', 'LATCHING WIRE CLIP', '1', '0', '0'),
    ('125', '300112', 'BNA/R REPAIR MATERIALS', '012569', 'LOCKING LEVER DEPOSIT CASSETTE', '1', '0', '0'),
    ('126', '300112', 'BNA/R REPAIR MATERIALS', '012570', 'YELLOW HANDLE DEPOSIT CASSETTE LARGE', '1', '0', '0'),
    ('127', '300112', 'BNA/R REPAIR MATERIALS', '012924', 'CI NOTE CHASSIS LARGE', '1', '0', '0'),
    ('128', '300112', 'BNA/R REPAIR MATERIALS', '012999', 'CI NOTE CHASSIS MEDIUM', '1', '0', '0'),
    ('129', '300112', 'BNA/R REPAIR MATERIALS', '013000', 'CI NOTE CHASSIS SMALL', '1', '0', '0'),
    ('130', '300112', 'BNA/R REPAIR MATERIALS', '013014', 'SEEGER RING G3', '1', '0', '0'),
    ('131', '300112', 'BNA/R REPAIR MATERIALS', '013015', 'LOCK REMOVAL TOOL', '1', '0', '0'),
    ('132', '300120', 'BANKNOTE RECYCLERS', '000399', 'амацм.ваят/тым CI NOTE LINE CI-21-10F', '1', '0', '0'),
    ('133', '300120', 'BANKNOTE RECYCLERS', '009683', 'BANKNOTE RECYCLER CI NOTE LINE CI-12-11C', '1', '0', '0'),
    ('134', '300120', 'BANKNOTE RECYCLERS', '009684', 'BANKNOTE RECYCLER CI NOTE LINE CI-11-10C', '1', '0', '0'),
    ('135', '300120', 'BANKNOTE RECYCLERS', '009685', 'BANKNOTE RECYCLER CI NOTE LINE CI-12-20C', '1', '0', '0'),
    ('136', '300120', 'BANKNOTE RECYCLERS', '009686', 'BANKNOTE RECYCLER CI NOTE LINE CI-21-10C', '1', '0', '0'),
    ('137', '300120', 'BANKNOTE RECYCLERS', '010115', 'BANKNOTE RECYCLER iPRO-RC, 800 C/B', '1', '0', '0'),
    ('138', '300120', 'BANKNOTE RECYCLERS', '010761', 'BANKNOTE RECYCLER BNR2-10-M', '1', '0', '0'),
    ('139', '300120', 'BANKNOTE RECYCLERS', '010973', 'BANKNOTE RECYCLER CRM9250N, 2+1,5', '1', '0', '0'),
    ('140', '300120', 'BANKNOTE RECYCLERS', '010974', 'BANKNOTE RECYCLER CRM9250N, 4+1,5', '1', '0', '0'),
    ('141', '300120', 'BANKNOTE RECYCLERS', '010993', 'BANKNOTE RECYCLER CI-21-10 C SENSOR,PB', '1', '0', '0'),
    ('142', '300120', 'BANKNOTE RECYCLERS', '011441', 'BANKNOTE RECYCLER JCM MRX', '1', '0', '0'),
    ('143', '300120', 'BANKNOTE RECYCLERS', '011562', 'BANKNOTE DISPENSER MRX 2L BNF', '1', '0', '0'),
    ('144', '300120', 'BANKNOTE RECYCLERS', '011563', 'BANKNOTE DISPENSER MRX SNF', '1', '0', '0'),
    ('145', '300120', 'BANKNOTE RECYCLERS', '011566', 'CI NOTE DISPENSER CI 12-02 C', '1', '0', '0'),
    ('146', '300120', 'BANKNOTE RECYCLERS', '012456', 'BANKNOTE RECYCLER CI NOTE CI 22-11-F', '1', '0', '0'),
    ('147', '300120', 'BANKNOTE RECYCLERS', '012460', 'BANKNOTE DISPENSER CI NOTE CI 22-02-C', '1', '0', '0'),
    ('148', '300120', 'BANKNOTE RECYCLERS', '012488', 'BANKNOTE DISPENSER MRX CIS MODULE', '1', '0', '0'),
    ('149', '300120', 'BANKNOTE RECYCLERS', '012644', 'BANKNOTE DISPENSER CI NOTE CI 13-03-C', '1', '0', '0'),
    ('150', '300120', 'BANKNOTE RECYCLERS', '012648', 'BANKNOTE DISPENSER CI NOTE CI 13-12-C', '1', '0', '0'),
    ('151', '300120', 'BANKNOTE RECYCLERS', '012968', 'BANKNOTE RECYCLER MRX-SNF+1LC+1RC+CB', '1', '0', '0'),
    ('152', '300130', 'BANKNOTE DISPENSERS', '000082', 'диахетгс ваят/тым NMD100 2 DENOMиматиом', '1', '0', '0'),
    ('153', '300130', 'BANKNOTE DISPENSERS', '000084', 'диахетгс ваят/тым NMD100 4 DENOMиматиом', '1', '0', '0'),
    ('154', '300130', 'BANKNOTE DISPENSERS', '000175', 'диахетгс ваят/тым SDD REAR SERVICE', '1', '0', '0'),
    ('155', '300130', 'BANKNOTE DISPENSERS', '004505', 'диахетгс ваят/тым MINIMECH', '1', '0', '0'),
    ('156', '300130', 'BANKNOTE DISPENSERS', '007289', 'диахетгс ваят/тым MULTIMECH', '1', '0', '0'),
    ('157', '300130', 'BANKNOTE DISPENSERS', '010911', 'диахетгс ваят/тым F56', '1', '0', '0'),
    ('158', '300131', 'BND ACCESSORIES', '000290', 'BRACKET FOR NMD 100 BANKNOTE DISPENSER', '1', '0', '0'),
    ('159', '300131', 'BND ACCESSORIES', '001042', 'йасета диахетг ваят/тым SDD', '1', '0', '0'),
    ('160', '300131', 'BND ACCESSORIES', '006616', 'INTERFACE NQ ASSY (MINIMECH)', '1', '0', '0'),
    ('161', '300131', 'BND ACCESSORIES', '006619', 'PC-BOARD ASSY SENSOR PULSE DISC', '1', '0', '0'),
    ('162', '300131', 'BND ACCESSORIES', '006624', 'PCB ASSY MMC 020  (MINIMECH)', '1', '0', '0'),
    ('163', '300131', 'BND ACCESSORIES', '007127', 'SHUTTER KIT циа NMD 100', '1', '0', '0'),
    ('164', '300131', 'BND ACCESSORIES', '007329', 'йасета диахетг ваят/тым NMD100 (LONG)', '1', '0', '0'),
    ('165', '300131', 'BND ACCESSORIES', '009929', 'MULTIMECH CONTROL PCB', '1', '0', '0'),
    ('166', '300131', 'BND ACCESSORIES', '010912', 'йасета 500 ваят/тым циа F56 диахетг ваят', '1', '0', '0'),
    ('167', '300131', 'BND ACCESSORIES', '010990', 'SHUTTER циа F56 диахетг ваят/тым', '1', '0', '0'),
    ('168', '300131', 'BND ACCESSORIES', '010992', 'сет йакыдиым циа F56 диахетг ваят/тым', '1', '0', '0'),
    ('169', '300131', 'BND ACCESSORIES', '011199', 'йасета 500 ваят/тым циа F5x выяис саси', '1', '0', '0'),
    ('170', '300131', 'BND ACCESSORIES', '012580', 'REJECT CASSETTE FOR NMD100', '1', '0', '0'),
    ('171', '300131', 'BND ACCESSORIES', '013034', 'POWER SUPPLY FOR NMD100', '1', '0', '0'),
    ('172', '300132', 'BND REPAIR MATERIALS', '006613', 'C-CLIP, RS 5 (MINIMECH)', '1', '0', '0'),
    ('173', '300132', 'BND REPAIR MATERIALS', '006614', 'иламтас ENDLESS 10X410X0.65 (MINIMECH)', '1', '0', '0'),
    ('174', '300132', 'BND REPAIR MATERIALS', '006615', 'PIN CYL CP 1,5X10 M6 A1 (MINIMECH)', '1', '0', '0'),
    ('175', '300132', 'BND REPAIR MATERIALS', '006617', 'SEP 020 (MINIMECH)', '1', '0', '0'),
    ('176', '300132', 'BND REPAIR MATERIALS', '006618', 'PICKING SHAFT (MINIMECH)', '1', '0', '0'),
    ('177', '300132', 'BND REPAIR MATERIALS', '006620', 'иламтас ENDLESS SEMISTRETCH-UPPER', '1', '0', '0'),
    ('178', '300132', 'BND REPAIR MATERIALS', '006621', 'иламтас ENDLESS SEMISTRETCH-LOWER', '1', '0', '0'),
    ('179', '300132', 'BND REPAIR MATERIALS', '006622', 'ATTACHMENT, BEARING (MINIMECH)', '1', '0', '0'),
    ('180', '300132', 'BND REPAIR MATERIALS', '006623', 'PRISMATIC ASSY (MINIMECH)', '1', '0', '0'),
    ('181', '300132', 'BND REPAIR MATERIALS', '006625', 'SPRING LOCK-WIRE HANDLE (MINIMECH)', '1', '0', '0'),
    ('182', '300132', 'BND REPAIR MATERIALS', '006998', 'пеияос ME KAOYTсоуй (MINIMECH)', '1', '0', '0'),
    ('183', '300132', 'BND REPAIR MATERIALS', '013001', 'BELT 733X12лл', '1', '0', '0'),
    ('184', '300132', 'BND REPAIR MATERIALS', '013002', 'BELT 273X12MM', '1', '0', '0'),
    ('185', '300132', 'BND REPAIR MATERIALS', '013003', 'ROLLER PRISMATIC', '1', '0', '0'),
    ('186', '300132', 'BND REPAIR MATERIALS', '013004', 'DIVERTER', '1', '0', '0'),
    ('187', '300132', 'BND REPAIR MATERIALS', '013033', 'MAIN CONTROLLER PCBA', '1', '0', '0'),
    ('188', '300501', 'COIN ACCEPTORS', '000324', 'COIN ACCEPTOR SIDE ENTRY EAGLE(BOTSWANA)', '1', '0', '0'),
    ('189', '300501', 'COIN ACCEPTORS', '000351', 'йеялатодейтгс COLIBRI', '1', '0', '0'),
    ('190', '300501', 'COIN ACCEPTORS', '000354', 'йеялатодейтгс FALCON', '1', '0', '0'),
    ('191', '300501', 'COIN ACCEPTORS', '008757', 'йеялатодейтгс TOP ENTRY V2 EAGLE EURO', '1', '0', '0'),
    ('192', '300501', 'COIN ACCEPTORS', '008758', 'йеялатодейтгс SIDE ENTRY V2 EAGLE EURO', '1', '0', '0'),
    ('193', '300501', 'COIN ACCEPTORS', '009639', 'йеялатодейтгс V2 EAGLE W/O SHORTER', '1', '0', '0'),
    ('194', '300501', 'COIN ACCEPTORS', '010201', 'йеялатодейтгс TOP ENTRY G-13 BOTS', '1', '0', '0'),
    ('195', '300501', 'COIN ACCEPTORS', '010229', 'йеялатодейтгс TOP ENTRY G-13 EURO', '1', '0', '0'),
    ('196', '300501', 'COIN ACCEPTORS', '012927', 'йеялатодейтгс TOP ENTRY G-13 EURO - USB', '1', '0', '0'),
    ('197', '300501', 'COIN ACCEPTORS', '013019', 'COIN ACCEPTOR TOP ENTRY EMP 830', '1', '0', '0'),
    ('198', '300501', 'COIN ACCEPTORS', '900533', 'йеялатодейтгс FRONT ENTRY SR5i BODY', '1', '0', '0'),
    ('199', '300501', 'COIN ACCEPTORS', '908758', 'йеялатодейтгс SIDE ENTRY V2 EAGLE EURO', '1', '0', '0'),
    ('200', '300502', 'COIN DISPENSERS', '000021', 'CUBE HOPPER 10-1700-20 (0.10 EURO)', '1', '0', '0'),
    ('201', '300502', 'COIN DISPENSERS', '000022', 'CUBE HOPPER 10-1700-25 (0.20 EURO)', '1', '0', '0'),
    ('202', '300502', 'COIN DISPENSERS', '000023', 'CUBE HOPPER 10-1700-99', '1', '0', '0'),
    ('203', '300502', 'COIN DISPENSERS', '005379', 'йакыдио RS232 циа RM5', '1', '0', '0'),
    ('204', '300502', 'COIN DISPENSERS', '006647', 'SMART HOPPER', '1', '0', '0'),
    ('205', '300502', 'COIN DISPENSERS', '007202', 'CUBE HOPPER 10-1700-10 (0.01)', '1', '0', '0'),
    ('206', '300502', 'COIN DISPENSERS', '011394', 'CUBE HOPPER 10-1700-41', '1', '0', '0'),
    ('207', '300502', 'COIN DISPENSERS', '011395', 'CUBE HOPPER 10-1700-40', '1', '0', '0'),
    ('208', '300502', 'COIN DISPENSERS', '011466', 'SMART HOPPER TYPE F', '1', '0', '0'),
    ('209', '300502', 'COIN DISPENSERS', '012893', 'SMART HOPPER 4, TYPE E', '1', '0', '0'),
    ('210', '300503', 'COIN SORTERS', '000063', 'диавыяистгс йеялатым 8-WAY MANIFOLD', '1', '0', '0'),
    ('211', '300504', 'COIN RECYCLERS', '009614', 'SMART COIN SYSTEM eSSP EUR05', '1', '0', '0'),
    ('212', '300504', 'COIN RECYCLERS', '009652', 'CASH FLOW 7900', '1', '0', '0'),
    ('213', '300504', 'COIN RECYCLERS', '010950', 'TWIN SMART COIN SYSTEM', '1', '0', '0'),
    ('214', '300504', 'COIN RECYCLERS', '011442', 'COIN SYSTEM CLS ADVANCE', '1', '0', '0'),
    ('215', '300504', 'COIN RECYCLERS', '012491', 'SMART COIN SYSTEM - TYPE G', '1', '0', '0'),
    ('216', '300510', 'COIN DEVICES ACCESSORIES', '000024', 'дисйос HOPPER CUBE 20.50 CENT,1,2 SUZO', '1', '0', '0'),
    ('217', '300510', 'COIN DEVICES ACCESSORIES', '000025', 'дисйос HOPPERCUBE 10 CENT  SUZO', '1', '0', '0'),
    ('218', '300510', 'COIN DEVICES ACCESSORIES', '003134', 'пяосоьг йеял/дейтг OVAL BEZEL,SILVER', '1', '0', '0'),
    ('219', '300510', 'COIN DEVICES ACCESSORIES', '006769', 'COIN FEEDER', '1', '0', '0'),
    ('220', '300510', 'COIN DEVICES ACCESSORIES', '007175', 'CUBE HOPPER EXTENSION', '1', '0', '0'),
    ('221', '300510', 'COIN DEVICES ACCESSORIES', '007176', 'CUBE HOPPER COVER', '1', '0', '0'),
    ('222', '300510', 'COIN DEVICES ACCESSORIES', '007599', 'STEEL RING FOR COIN EXIT', '1', '0', '0'),
    ('223', '300510', 'COIN DEVICES ACCESSORIES', '007600', 'COIN EXIT', '1', '0', '0'),
    ('224', '300510', 'COIN DEVICES ACCESSORIES', '009523', 'SMART HOPPER TO IF17 CABLE', '1', '0', '0'),
    ('225', '300510', 'COIN DEVICES ACCESSORIES', '009615', 'INTERFACE USB IF17', '1', '0', '0'),
    ('226', '300510', 'COIN DEVICES ACCESSORIES', '012658', 'LOCK CAM FOR SMART HOPPER', '1', '0', '0'),
    ('227', '300510', 'COIN DEVICES ACCESSORIES', '012659', 'LOCK CAM FOR SMART COIN SYSTEM', '1', '0', '0'),
    ('228', '300510', 'COIN DEVICES ACCESSORIES', '012907', 'ELECTRONIC ANTIPIN SYSTEM', '1', '0', '0'),
    ('229', '300510', 'COIN DEVICES ACCESSORIES', '012915', 'COIN ESCROW', '1', '0', '0'),
    ('230', '300510', 'COIN DEVICES ACCESSORIES', '909523', 'SMART HOPPER TO IF17 CABLE', '1', '0', '0'),
    ('231', '300511', 'COIN DEVICES REPAIR MATERIALS', '009522', 'SMART HOPPER PCB', '1', '0', '0'),
    ('232', '300511', 'COIN DEVICES REPAIR MATERIALS', '010833', '84 TEETH ESCALATOR BELT', '1', '0', '0'),
    ('233', '300511', 'COIN DEVICES REPAIR MATERIALS', '010834', 'INNER SINGULATOR', '1', '0', '0'),
    ('234', '300511', 'COIN DEVICES REPAIR MATERIALS', '010835', 'OUTER SINGULATOR', '1', '0', '0'),
    ('235', '300511', 'COIN DEVICES REPAIR MATERIALS', '010836', 'LOCK CAM (H1)', '1', '0', '0'),
    ('236', '300511', 'COIN DEVICES REPAIR MATERIALS', '010837', 'HOPPER DISK WITH PINS', '1', '0', '0'),
    ('237', '300511', 'COIN DEVICES REPAIR MATERIALS', '010838', 'HOPPER MK3 ST BOARD', '1', '0', '0'),
    ('238', '300511', 'COIN DEVICES REPAIR MATERIALS', '010839', 'BASE MOUNT BLOCK', '1', '0', '0'),
    ('239', '300511', 'COIN DEVICES REPAIR MATERIALS', '010840', 'BOWL', '1', '0', '0'),
    ('240', '300511', 'COIN DEVICES REPAIR MATERIALS', '010841', 'LIGHTPIPE TOP', '1', '0', '0'),
    ('241', '300511', 'COIN DEVICES REPAIR MATERIALS', '010842', 'SINGULATOR SPRING LH', '1', '0', '0'),
    ('242', '300511', 'COIN DEVICES REPAIR MATERIALS', '010843', 'SINGULATOR SPRING RH', '1', '0', '0'),
    ('243', '300511', 'COIN DEVICES REPAIR MATERIALS', '010844', 'HOPPER ANTI BOUNCE SPRING', '1', '0', '0'),
    ('244', '300511', 'COIN DEVICES REPAIR MATERIALS', '010845', 'ANTI BOUNCE RIGHT', '1', '0', '0'),
    ('245', '300511', 'COIN DEVICES REPAIR MATERIALS', '010846', 'SPRING CLIP HOPPER', '1', '0', '0'),
    ('246', '300511', 'COIN DEVICES REPAIR MATERIALS', '010847', 'TX COIL', '1', '0', '0'),
    ('247', '300511', 'COIN DEVICES REPAIR MATERIALS', '010875', 'OUTER SINGULATOR EURO TYPE E', '1', '0', '0'),
    ('248', '300511', 'COIN DEVICES REPAIR MATERIALS', '011303', 'FRONT COVER FOR SMART HOPPER', '1', '0', '0'),
    ('249', '300511', 'COIN DEVICES REPAIR MATERIALS', '011305', 'RX COIL', '1', '0', '0'),
    ('250', '300511', 'COIN DEVICES REPAIR MATERIALS', '011306', 'BLACK PLASTIC OF HOPPER MAIN DISC', '1', '0', '0'),
    ('251', '300511', 'COIN DEVICES REPAIR MATERIALS', '011307', 'MOTOR ASSEMBLY SH4', '1', '0', '0'),
    ('252', '300511', 'COIN DEVICES REPAIR MATERIALS', '011309', 'BLACK PLASTIC FOR UPPER SOLENOID', '1', '0', '0'),
    ('253', '300511', 'COIN DEVICES REPAIR MATERIALS', '011455', 'DRIVE GEAR 5', '1', '0', '0'),
    ('254', '300511', 'COIN DEVICES REPAIR MATERIALS', '011457', 'DRIVE GEAR ASSEMBLY', '1', '0', '0'),
    ('255', '300511', 'COIN DEVICES REPAIR MATERIALS', '011458', 'DRIVE GEAR 2 ASSEMBLY', '1', '0', '0'),
    ('256', '300511', 'COIN DEVICES REPAIR MATERIALS', '011645', 'MAIN PCB -UNIT', '1', '0', '0'),
    ('257', '300511', 'COIN DEVICES REPAIR MATERIALS', '011646', 'SINGLE HOPPER BIN', '1', '0', '0'),
    ('258', '300511', 'COIN DEVICES REPAIR MATERIALS', '011647', 'SORTING SPIRAL COMPLETE -UNIT', '1', '0', '0'),
    ('259', '300511', 'COIN DEVICES REPAIR MATERIALS', '011651', 'LAYER 3 - WITHOUT GEAR DRIVE', '1', '0', '0'),
    ('260', '300511', 'COIN DEVICES REPAIR MATERIALS', '011652', 'LAYER 3 GEAR DRIVE', '1', '0', '0'),
    ('261', '300511', 'COIN DEVICES REPAIR MATERIALS', '011653', 'BEARING & BELT', '1', '0', '0'),
    ('262', '300511', 'COIN DEVICES REPAIR MATERIALS', '011654', 'CLS L2 ZENTRIFUGE_KPL', '1', '0', '0'),
    ('263', '300511', 'COIN DEVICES REPAIR MATERIALS', '011655', 'CLS VALIDATOR - CALIBRATE', '1', '0', '0'),
    ('264', '300511', 'COIN DEVICES REPAIR MATERIALS', '012990', 'LIFT PATH ASSEMBLY', '1', '0', '0'),
    ('265', '300511', 'COIN DEVICES REPAIR MATERIALS', '012991', 'LIFT CHASSIS ASSEMBLY', '1', '0', '0'),
    ('266', '300511', 'COIN DEVICES REPAIR MATERIALS', '012992', 'HOPPER 4 SOLENOID ASSY - PAYOUT SOLENOID', '1', '0', '0'),
    ('267', '300511', 'COIN DEVICES REPAIR MATERIALS', '012993', 'HOPPER 4 SOLENOID ASSY-SMART  EMPTY SOL.', '1', '0', '0'),
    ('268', '300511', 'COIN DEVICES REPAIR MATERIALS', '012994', 'PM02864 PLASTIC COVER', '1', '0', '0'),
    ('269', '300511', 'COIN DEVICES REPAIR MATERIALS', '012995', 'HOPPER MAIN CABLE + DOLPHIN', '1', '0', '0'),
    ('270', '300511', 'COIN DEVICES REPAIR MATERIALS', '012997', 'HOPPER DISC WITH GRUB SCREW', '1', '0', '0'),
    ('271', '301001', 'EMV DEVICES', '008460', 'амацмыстгс йаятым YONEO CONTACTLESS', '1', '0', '0'),
    ('272', '301001', 'EMV DEVICES', '008759', 'амацмыстгс йаятым + KEYPAD XENTEO', '1', '0', '0'),
    ('273', '301001', 'EMV DEVICES', '009492', 'йакыдио iUN USB', '1', '0', '0'),
    ('274', '301001', 'EMV DEVICES', '009552', 'ANTENNA 4 B GSM GC300M', '1', '0', '0'),
    ('275', '301001', 'EMV DEVICES', '011413', 'PINPAD, iUN, PCI PTS V4', '1', '0', '0'),
    ('276', '301001', 'EMV DEVICES', '011414', 'амацмыстгс йаятым,iUN HYBRID, PCI PTS V4', '1', '0', '0'),
    ('277', '301001', 'EMV DEVICES', '011415', 'амацмыстгс йаятым CONTACTLESS PCI PTS V4', '1', '0', '0'),
    ('278', '301001', 'EMV DEVICES', '011454', 'POWER SUPPLY UNIT + PRIMARY CABLE', '1', '0', '0'),
    ('279', '301001', 'EMV DEVICES', '011500', 'KEYPAD XENTEO', '1', '0', '0'),
    ('280', '301001', 'EMV DEVICES', '011503', 'CARD READER XENTEO', '1', '0', '0'),
    ('281', '301001', 'EMV DEVICES', '011550', 'EMV SELF 4000  PCI5', '1', '0', '0'),
    ('282', '301001', 'EMV DEVICES', '013028', 'амацмыстгс йаятым iSELF7000', '1', '0', '0'),
    ('283', '301001', 'EMV DEVICES', '013029', 'PIN PAD iSELF 8000', '1', '0', '0'),
    ('284', '301001', 'EMV DEVICES', '013030', 'IUN POWER SUPPLY UNIT', '1', '0', '0'),
    ('285', '301501', 'CONTACт CARD READERS', '000026', 'амацмыстгс йаятым ICT3Q5-3A0188 HYBRID', '1', '0', '0'),
    ('286', '301501', 'CONTACт CARD READERS', '000247', 'амацмыстгс йаятым 862-т22(w/o metal bez)', '1', '0', '0'),
    ('287', '301501', 'CONTACт CARD READERS', '003001', 'амацмыстгс йаятым INT65 CHIP INSERT', '1', '0', '0'),
    ('288', '301501', 'CONTACт CARD READERS', '004376', 'амацмыстгс йаятым ICT3K5-3R6940', '1', '0', '0'),
    ('289', '301501', 'CONTACт CARD READERS', '005278', 'ROLLER MRG421501 циа ICT3Q5', '1', '0', '0'),
    ('290', '301501', 'CONTACт CARD READERS', '006777', 'пяосоьг убяидийоу амацмыстг йаятым', '1', '0', '0'),
    ('291', '301501', 'CONTACт CARD READERS', '008467', 'амацмыстгс йаятым 862-т22 WITH METAL BEZ', '1', '0', '0'),
    ('292', '301501', 'CONTACт CARD READERS', '011078', 'CARD READER CRT-310 USB', '1', '0', '0'),
    ('293', '301501', 'CONTACт CARD READERS', '011081', 'CARD READER CRT-310 RS232', '1', '0', '0'),
    ('294', '301502', 'CONTACтLESS CARD READERS', '000350', 'амацмыстгс йаятым 5122 оел', '1', '0', '0'),
    ('295', '301502', 'CONTACтLESS CARD READERS', '006406', 'амацмыстгс йаятым RFID RS232+USB ен.йея', '1', '0', '0'),
    ('296', '301502', 'CONTACтLESS CARD READERS', '008959', 'RFID READER 5021-CL', '1', '0', '0'),
    ('297', '301502', 'CONTACтLESS CARD READERS', '008978', 'амацмыстгс йаятым pcProx Plus Enroll WM', '1', '0', '0'),
    ('298', '301502', 'CONTACтLESS CARD READERS', '009033', 'pcProx PLUS ENROLL USB READER(WALL MOUN)', '1', '0', '0'),
    ('299', '301502', 'CONTACтLESS CARD READERS', '009141', 'NFC READER TWN4 WITH INTEGRATED ANTENNA', '1', '0', '0'),
    ('300', '301502', 'CONTACтLESS CARD READERS', '009154', 'NFC READER TWN4 CABLE', '1', '0', '0'),
    ('301', '301502', 'CONTACтLESS CARD READERS', '009309', 'RFID READER PROXIMITY 125 10D B', '1', '0', '0'),
    ('302', '301502', 'CONTACтLESS CARD READERS', '009721', 'RFID READER 5022 DARK BLUE', '1', '0', '0'),
    ('303', '301502', 'CONTACтLESS CARD READERS', '010048', 'OMNIKEY MOUNTING BRACKET 31x51', '1', '0', '0'),
    ('304', '301502', 'CONTACтLESS CARD READERS', '012916', 'PROXIMITY READER MODULE', '1', '0', '0'),
    ('305', '301502', 'CONTACтLESS CARD READERS', '012928', 'CARD READER CRT-310-004 RS232', '1', '0', '0'),
    ('306', '301503', 'FINGERPRINT READERS', '008979', 'FINGERPRINT READER U.are.U 4500', '1', '0', '0'),
    ('307', '301503', 'FINGERPRINT READERS', '009172', 'CABLE, 400B, USB TO 5PIN F (178cm)', '1', '0', '0'),
    ('308', '301503', 'FINGERPRINT READERS', '010101', 'FINGERPRINT READER CBM E3', '1', '0', '0'),
    ('309', '301503', 'FINGERPRINT READERS', '010103', 'USB CABLE FOR FINGERPRINT READER CBM', '1', '0', '0'),
    ('310', '302001', 'DELIVERY CARD DISPENSERS', '010889', 'диахетгс йаятым CDE-1000', '1', '0', '0'),
    ('311', '302001', 'DELIVERY CARD DISPENSERS', '010890', 'диахетгс йаятым 910 COMFORT', '1', '0', '0'),
    ('312', '302001', 'DELIVERY CARD DISPENSERS', '011648', 'CARD DISPENSER MTK-F5-3400-01', '1', '0', '0'),
    ('313', '302002', 'PRINT&DELIVERY CARD DISPENSERS', '000340', 'диахетгс йаятым MCH-3000-D', '1', '0', '0'),
    ('314', '302002', 'PRINT&DELIVERY CARD DISPENSERS', '000366', '445mm CASSETTE FOR MCH-3000-D', '1', '0', '0'),
    ('315', '302002', 'PRINT&DELIVERY CARD DISPENSERS', '009037', 'CARD PRINTER / ENCODER FARGO HDP8500', '1', '0', '0'),
    ('316', '302002', 'PRINT&DELIVERY CARD DISPENSERS', '010891', '445mm CASSETTE FOR CDE-1000', '1', '0', '0'),
    ('317', '302501', 'CARD SCANNERS', '008871', 'CARD SCANNER A6 DOUBLE SIDED', '1', '0', '0'),
    ('318', '302501', 'CARD SCANNERS', '010049', 'CARD SCANNER A6 DOUBLE SIDED,w FEEDERS', '1', '0', '0'),
    ('319', '302501', 'CARD SCANNERS', '011244', 'CARD SCANNER WB-SS10, 300dpi', '1', '0', '0'),
    ('320', '302501', 'CARD SCANNERS', '011245', 'CARD SCANNER CRT-603-7005-SV1-S', '1', '0', '0'),
    ('321', '302501', 'CARD SCANNERS', '011246', 'CARD SCANNER IST211', '1', '0', '0'),
    ('322', '302501', 'CARD SCANNERS', '011247', 'CARD SCANNER DRIVER SCAN II', '1', '0', '0'),
    ('323', '302502', 'BARCODE SCANNERS', '006491', 'BARCODE SCANNER IS4125 USB', '1', '0', '0'),
    ('324', '302502', 'BARCODE SCANNERS', '008565', 'BARCODE SCANNER 2D D457', '1', '0', '0'),
    ('325', '302502', 'BARCODE SCANNERS', '011058', 'BARCODE SCANNER веияос DS2208', '1', '0', '0'),
    ('326', '302502', 'BARCODE SCANNERS', '013037', 'STATIONARY SCANNER', '1', '0', '0'),
    ('327', '302503', 'DOCUMENT SCANNERS', '000146', 'IMAGE SCANNER PAGESCAN III SIMPLEX', '1', '0', '0'),
    ('328', '302503', 'DOCUMENT SCANNERS', '010157', 'PAGESCAN V SCANNER DUPLEX,COLOR,400dpi', '1', '0', '0'),
    ('329', '302503', 'DOCUMENT SCANNERS', '010202', 'тяожодотийо циа PAGESCAN 5', '1', '0', '0'),
    ('330', '302503', 'DOCUMENT SCANNERS', '010477', 'PAGESCAN V SCANNER DOUPLEX COLOR 600dpi', '1', '0', '0'),
    ('331', '302503', 'DOCUMENT SCANNERS', '010478', 'USB CABLE FOR PAGESCAN V', '1', '0', '0'),
    ('332', '302503', 'DOCUMENT SCANNERS', '010915', 'DOCUMENT SCANNER A4 DS620', '1', '0', '0'),
    ('333', '302503', 'DOCUMENT SCANNERS', '010998', 'DOCUMENT SCANNER S 410', '1', '0', '0'),
    ('334', '302503', 'DOCUMENT SCANNERS', '011640', 'DOCUMENT SCANNER A6 CUSTOM', '1', '0', '0'),
    ('335', '302505', 'SIGNATURE PADS', '010127', 'SIGNATURE GEM T-L(BK)462, LCD 1X5', '1', '0', '0'),
    ('336', '302506', 'SCANNERS REPAIR MATERIALS', '012656', 'PHOTOCEL CARD. BSC - EMET INT', '1', '0', '0'),
    ('337', '302506', 'SCANNERS REPAIR MATERIALS', '012657', 'PHOTOCEL CARD. BSC - RIC INT x BACC', '1', '0', '0'),
    ('338', '302507', 'SCANNERS ACCESSORIES', '009138', 'LICENSE ID DOC S/W FOR BSC A6 SCANNER', '1', '0', '0'),
    ('339', '302507', 'SCANNERS ACCESSORIES', '010860', 'CARD SCANNER BSC A6 DOUBLE SIDED', '1', '0', '0'),
    ('340', '302507', 'SCANNERS ACCESSORIES', '010861', 'RIGID DOCUMENT OPTION', '1', '0', '0'),
    ('341', '302507', 'SCANNERS ACCESSORIES', '010862', 'INPUT STICKER FOR CARD SCANNER BSC A6', '1', '0', '0'),
    ('342', '302507', 'SCANNERS ACCESSORIES', '011080', 'BSC A6 BLUE INLET OPTION', '1', '0', '0'),
    ('343', '302507', 'SCANNERS ACCESSORIES', '013035', 'CARD SCANNER BSC A4 DOUBLE SIDED', '1', '0', '0'),
    ('344', '303001', 'RECEIPT PRINTERS', '006122', 'ейтупытгс аподеинеым TPTCM60II-UE', '1', '0', '0'),
    ('345', '303001', 'RECEIPT PRINTERS', '006133', 'ейтупытгс аподеинеым TG2480-H-UE', '1', '0', '0'),
    ('346', '303001', 'RECEIPT PRINTERS', '006211', 'ейтупытгс аподеинеым TL80', '1', '0', '0'),
    ('347', '303001', 'RECEIPT PRINTERS', '010271', 'ейтупытгс аподеинеым PLUS2', '1', '0', '0'),
    ('348', '303001', 'RECEIPT PRINTERS', '010806', 'ейтупытгс аподеинеым 80mm K80', '1', '0', '0'),
    ('349', '303001', 'RECEIPT PRINTERS', '010827', 'ейтупытгс аподеинеым VKP80III REAR CONN.', '1', '0', '0'),
    ('350', '303001', 'RECEIPT PRINTERS', '011237', 'ейтупытгс аподеинеым TG2460HIII, w CUTTE', '1', '0', '0'),
    ('351', '303002', 'TICKET PRINTERS', '000031', 'ейтупытгс еиситгяиым CLP 621', '1', '0', '0'),
    ('352', '303002', 'TICKET PRINTERS', '007918', 'ейтупытгс хеялийос KPM302E,RS232/USB/ETH', '1', '0', '0'),
    ('353', '303002', 'TICKET PRINTERS', '007967', 'ейтупытгс хеялийос KPM150HIII', '1', '0', '0'),
    ('354', '303002', 'TICKET PRINTERS', '009279', 'ейтупытгс хеялийос KPM302H,TRIPLE FEEDER', '1', '0', '0'),
    ('355', '303002', 'TICKET PRINTERS', '009280', 'ейтупытгс хеялийос KPM302H,WITH RFID', '1', '0', '0'),
    ('356', '303002', 'TICKET PRINTERS', '011689', 'TICKET PRINTER TK306', '1', '0', '0'),
    ('357', '303002', 'TICKET PRINTERS', '012912', 'TICKET PRINTER KPM 862', '1', '0', '0'),
    ('358', '303002', 'TICKET PRINTERS', '012913', 'TICKET PRINTER KPM 302', '1', '0', '0'),
    ('359', '303003', 'LOG PRINTERS', '000030', 'ейтупытгс глеяокоциоу TMU 220A-007', '1', '0', '0'),
    ('360', '303004', 'LASER PRINTERS', '006707', 'ейтупытгс LASER B431DN', '1', '0', '0'),
    ('361', '303004', 'LASER PRINTERS', '011224', 'KYOCERA ECOSYS LASER PRINTER P3155dn s/w', '1', '0', '0'),
    ('362', '303005', 'PASSBOOK PRINTERS', '005681', 'ейтупытгс/SCANNER емгл.бибк.PR2PLUS MICR', '1', '0', '0'),
    ('363', '303005', 'PASSBOOK PRINTERS', '010932', 'ейтупытгс емглеяысгс бибкиаяиым S4880', '1', '0', '0'),
    ('364', '303005', 'PASSBOOK PRINTERS', '011419', 'ейтупытгс/SCANNER емгл.бибк.PR2 MB2', '1', '0', '0'),
    ('365', '303095', 'PRINTERS ACCESSORIES', '005425', 'PRESENTER ROLLER TPTCM60', '1', '0', '0'),
    ('366', '303095', 'PRINTERS ACCESSORIES', '006228', 'NEAR END SENSOR KIT циа ейтупытг TL80', '1', '0', '0'),
    ('367', '303095', 'PRINTERS ACCESSORIES', '006311', 'PAPER TAKE UP SHAFT ASSY EPSON', '1', '0', '0'),
    ('368', '303095', 'PRINTERS ACCESSORIES', '006312', 'LEVER, PLATEN RELEASE EPSON', '1', '0', '0'),
    ('369', '303095', 'PRINTERS ACCESSORIES', '006687', 'суятAяи ейтупытг LASER B431D', '1', '0', '0'),
    ('370', '303095', 'PRINTERS ACCESSORIES', '009647', 'TRIPLE FEEDER PAPER INLET FOR KPM302', '1', '0', '0'),
    ('371', '303095', 'PRINTERS ACCESSORIES', '010246', 'PAPER TRAY 500 SHEET FOR KYOCERA PRINTER', '1', '0', '0'),
    ('372', '303095', 'PRINTERS ACCESSORIES', '010272', 'пкаисио стгяингс ейтупытг PLUS2', '1', '0', '0'),
    ('373', '303095', 'PRINTERS ACCESSORIES', '010423', 'бяав.стгя.яокоу апод.& NPE SENSOR TG2460', '1', '0', '0'),
    ('374', '303095', 'PRINTERS ACCESSORIES', '010857', 'пкастийг стгяинг ейтупытг TG2460', '1', '0', '0'),
    ('375', '303095', 'PRINTERS ACCESSORIES', '011451', 'пкастийо столио ейтупытг', '1', '0', '0'),
    ('376', '303095', 'PRINTERS ACCESSORIES', '011452', 'пказмос дисйос', '1', '0', '0'),
    ('377', '303095', 'PRINTERS ACCESSORIES', '011663', 'RELEASE LEVER - TPTCM60', '1', '0', '0'),
    ('378', '303095', 'PRINTERS ACCESSORIES', '011664', 'LEVER SPRING - TPTCM60', '1', '0', '0'),
    ('379', '303095', 'PRINTERS ACCESSORIES', '011668', 'YELLOW PAPER MOUNTH - TG2480', '1', '0', '0'),
    ('380', '303095', 'PRINTERS ACCESSORIES', '011672', 'AUTOCUTTER WITHOUT GUIDE - TG2460H', '1', '0', '0'),
    ('381', '303095', 'PRINTERS ACCESSORIES', '011673', 'YELLOW PLASTIC PAPER MOUNTH - TG2460H', '1', '0', '0'),
    ('382', '303095', 'PRINTERS ACCESSORIES', '011676', '24V R1 PAPER MOUNTH LED BOARD - TG2460H', '1', '0', '0'),
    ('383', '303095', 'PRINTERS ACCESSORIES', '011680', 'ANTIJAM COVER SPRING - TG2460', '1', '0', '0'),
    ('384', '303095', 'PRINTERS ACCESSORIES', '011691', 'PRESENTER FOR TK306', '1', '0', '0'),
    ('385', '303095', 'PRINTERS ACCESSORIES', '012650', 'VKP80III PAPER ROLL HOLDER + NPE KIT', '1', '0', '0'),
    ('386', '303095', 'PRINTERS ACCESSORIES', '012651', 'KIT SHUTTER VKP80III', '1', '0', '0'),
    ('387', '303095', 'PRINTERS ACCESSORIES', '012652', 'KIT CABLE NPE L230MM+BOARD NPE VKP80III', '1', '0', '0'),
    ('388', '303095', 'PRINTERS ACCESSORIES', '012914', 'TICKET PRINTER SEPERATOR + EJECTOR', '1', '0', '0'),
    ('389', '303095', 'PRINTERS ACCESSORIES', '012925', 'RFID KIT HF KPM30x', '1', '0', '0'),
    ('390', '303095', 'PRINTERS ACCESSORIES', '012926', 'TICKET PRINTER EJECTOR SELECTOR', '1', '0', '0'),
    ('391', '303096', 'PRINTERS REPAIR MATERIALS', '003807', 'CUTTER 63MM 24VDC  TPT60 CUSTOM', '1', '0', '0'),
    ('392', '303096', 'PRINTERS REPAIR MATERIALS', '009733', 'PLASTIC HOLDER FOR THERMAL PRINTING MECH', '1', '0', '0'),
    ('393', '303096', 'PRINTERS REPAIR MATERIALS', '009734', 'AUTOCUTTER WITH PAPER GUIDES FOR TL80', '1', '0', '0'),
    ('394', '303096', 'PRINTERS REPAIR MATERIALS', '009736', 'THERMAL PRINTING MECHANISM(METAL)', '1', '0', '0'),
    ('395', '303096', 'PRINTERS REPAIR MATERIALS', '009739', 'CPU BOARD FOR TL80 PRINTER', '1', '0', '0'),
    ('396', '303096', 'PRINTERS REPAIR MATERIALS', '010332', 'Power Supply board for PLUS2 printer', '1', '0', '0'),
    ('397', '303096', 'PRINTERS REPAIR MATERIALS', '011143', 'AUTOCUTTER FOR 80mm RECEIPT PRINTER', '1', '0', '0'),
    ('398', '303096', 'PRINTERS REPAIR MATERIALS', '011144', 'BOTTOM SLIDE CUTTER', '1', '0', '0'),
    ('399', '303096', 'PRINTERS REPAIR MATERIALS', '011145', 'UPPER SLIDE CUTTER FOR 80mm RECEIPT PRIN', '1', '0', '0'),
    ('400', '303096', 'PRINTERS REPAIR MATERIALS', '011146', 'UPPER SLIDE CUTTER FOR 80mm RECEIPT PRIN', '1', '0', '0'),
    ('401', '303096', 'PRINTERS REPAIR MATERIALS', '011147', 'AUTOCUTTER KIT FOR TL80 RECEIPT PRINTER', '1', '0', '0'),
    ('402', '303096', 'PRINTERS REPAIR MATERIALS', '011659', 'AUTOCUTTER TPTCM60', '1', '0', '0'),
    ('403', '303096', 'PRINTERS REPAIR MATERIALS', '011660', 'THERMAL HEAD ASSEMBLY - TPTCM60', '1', '0', '0'),
    ('404', '303096', 'PRINTERS REPAIR MATERIALS', '011662', 'USB 232 R3 CPU board FOR TPCMI', '1', '0', '0'),
    ('405', '303096', 'PRINTERS REPAIR MATERIALS', '011666', 'USB R6 CPU BOARD FOR TPTCM', '1', '0', '0'),
    ('406', '303096', 'PRINTERS REPAIR MATERIALS', '011667', 'THERMAL PRINTING MECHANISM - TG2480', '1', '0', '0'),
    ('407', '303096', 'PRINTERS REPAIR MATERIALS', '011669', 'EJECTOR ASSEMBLY - TG2480', '1', '0', '0'),
    ('408', '303096', 'PRINTERS REPAIR MATERIALS', '011670', 'PLASTIC HOLDER FOR THER. PRINTING MECH.', '1', '0', '0'),
    ('409', '303096', 'PRINTERS REPAIR MATERIALS', '011671', 'AUTOCUTTER WITH GUIDE - TG2480H', '1', '0', '0'),
    ('410', '303096', 'PRINTERS REPAIR MATERIALS', '011674', 'SENSOR BOARD - TG2460H', '1', '0', '0'),
    ('411', '303096', 'PRINTERS REPAIR MATERIALS', '011677', 'CPU BOARD', '1', '0', '0'),
    ('412', '303096', 'PRINTERS REPAIR MATERIALS', '011678', 'THERMAL PRINTING MECHANISM - TG2460', '1', '0', '0'),
    ('413', '303096', 'PRINTERS REPAIR MATERIALS', '011692', 'TL80iii USB/RS232 CPU Board Cutter', '1', '0', '0'),
    ('414', '303501', 'NON TOUCH MONITORS', '005273', 'MONITOR 22'' LCD WIDE', '1', '0', '0'),
    ('415', '303501', 'NON TOUCH MONITORS', '009166', '27'' SAMSUNG MONITOR LS27C65 UDS', '1', '0', '0'),
    ('416', '303501', 'NON TOUCH MONITORS', '009527', '27'' MONITOR диажглистийым пяобокым', '1', '0', '0'),
    ('417', '303501', 'NON TOUCH MONITORS', '009840', '9.7'' HDMI OPEN FRAME MONITOR', '1', '0', '0'),
    ('418', '303501', 'NON TOUCH MONITORS', '011208', '"NON TOUCH MONITOR 10.4'' OPEN FRAME, 4:3"', '1', '0', '0'),
    ('419', '303501', 'NON TOUCH MONITORS', '011465', 'TV MONITOR 32''', '1', '0', '0'),
    ('420', '303501', 'NON TOUCH MONITORS', '011552', 'MONITOR 24'' LCD WIDE', '1', '0', '0'),
    ('421', '303502', 'TOUCH MONITORS', '004292', 'TOUCHMONITOR 15'' TFT ELO', '1', '0', '0'),
    ('422', '303502', 'TOUCH MONITORS', '006723', 'MONITOR 17'' SECURE TOUCH ELO 1739L', '1', '0', '0'),
    ('423', '303502', 'TOUCH MONITORS', '008806', 'MONITOR 8'' WITH VGA, 4:3', '1', '0', '0'),
    ('424', '303502', 'TOUCH MONITORS', '009609', '10'' OPEN FRAME TOUCH MONITOR(SAW)', '1', '0', '0'),
    ('425', '303502', 'TOUCH MONITORS', '009631', 'охомг ажгс 19'' 1990L', '1', '0', '0'),
    ('426', '303502', 'TOUCH MONITORS', '009841', '9.7'' HDMI TOUCHSCREEN OPEN FRAME MONITOR', '1', '0', '0'),
    ('427', '303502', 'TOUCH MONITORS', '009928', 'TOUCHMONITOR 15'' SAW 1590L', '1', '0', '0'),
    ('428', '303502', 'TOUCH MONITORS', '010010', 'охомг ажгс 19'' SAW 1991L', '1', '0', '0'),
    ('429', '303502', 'TOUCH MONITORS', '010096', 'MONITOR 17'' SAW 1790L', '1', '0', '0'),
    ('430', '303502', 'TOUCH MONITORS', '010848', '"охомг ажгс 23.8'' PCAP 2494L"', '1', '0', '0'),
    ('431', '303502', 'TOUCH MONITORS', '010849', '"охомг ажгс 32'', PCAP, 3243L"', '1', '0', '0'),
    ('432', '303502', 'TOUCH MONITORS', '010916', '"охомг ажгс 19'' IPS 19MB15T-I"', '1', '0', '0'),
    ('433', '303502', 'TOUCH MONITORS', '011362', 'охомг ажгс 19'' SAW', '1', '0', '0'),
    ('434', '303502', 'TOUCH MONITORS', '013036', 'охомг ажгс 32'', PCAP,IK07, 3263L', '1', '0', '0'),
    ('435', '303503', 'TOUCH WIDE MONITORS', '009780', 'MONITOR 19.5'' ELO 2094L (WIDE)', '1', '0', '0'),
    ('436', '303503', 'TOUCH WIDE MONITORS', '009802', 'охомг ажгс 10.1'', WIDE, 1093L, PCAP', '1', '0', '0'),
    ('437', '303504', 'TOUCH ANTIVANDAL MONITORS', '006159', 'MONITOR 15'' SECURE TOUCH ELO 1537L', '1', '0', '0'),
    ('438', '303504', 'TOUCH ANTIVANDAL MONITORS', '008563', 'TOUCH MONITOR 15'' ANTIVANDAL IP65', '1', '0', '0'),
    ('439', '303504', 'TOUCH ANTIVANDAL MONITORS', '008922', '10.4'' OPEN FRAME TOUCH MONITOR(WT,1000)', '1', '0', '0'),
    ('440', '303504', 'TOUCH ANTIVANDAL MONITORS', '008924', '15'' OPEN FRAME TOUCH MONITO(WT,800)', '1', '0', '0'),
    ('441', '303504', 'TOUCH ANTIVANDAL MONITORS', '010095', 'MONITOR 17'' SECURE TOUCH 1790L SAW', '1', '0', '0'),
    ('442', '303504', 'TOUCH ANTIVANDAL MONITORS', '011393', 'MONITOR 15'' SECURE TOUCH ELO 1590L', '1', '0', '0'),
    ('443', '303504', 'TOUCH ANTIVANDAL MONITORS', '012655', '15'' PCAP TOUCH MONITOR', '1', '0', '0'),
    ('444', '303504', 'TOUCH ANTIVANDAL MONITORS', '012973', '17'' PCAP TOUCHMONITOR', '1', '0', '0'),
    ('445', '304001', 'DESKTOP PC', '006359', 'г/у циа вягсг се APS UNIXFOR', '1', '0', '0'),
    ('446', '304001', 'DESKTOP PC', '007213', 'WINDOWS 7 PROFESSIONAL 32 BIT', '1', '0', '0'),
    ('447', '304001', 'DESKTOP PC', '009722', 'WINDOWS 10 PRO 64 BIT ENG', '1', '0', '0'),
    ('448', '304001', 'DESKTOP PC', '009797', 'WIN 10 PRO 64 BIT ENG (REF)', '1', '0', '0'),
    ('449', '304001', 'DESKTOP PC', '009993', 'WINDOWS 10 IOT ENTRY VERSION', '1', '0', '0'),
    ('450', '304001', 'DESKTOP PC', '011119', 'г/у DELL OPTIPLEX 3070MFF,SSD,WIN10 PRO', '1', '0', '0'),
    ('451', '304001', 'DESKTOP PC', '011120', 'г/у LENOVO M73 TINY i3-4130T (REF)', '1', '0', '0'),
    ('452', '304001', 'DESKTOP PC', '011176', 'H/Y LENOVO M720Q TINY- I3 8100T', '1', '0', '0'),
    ('453', '304001', 'DESKTOP PC', '011187', 'г/у V530S SFF, WIN 10PRO', '1', '0', '0'),
    ('454', '304001', 'DESKTOP PC', '011188', 'H/Y HP8300 USDT, SSD 240GB, no O.S.(REF)', '1', '0', '0'),
    ('455', '304001', 'DESKTOP PC', '011464', 'г/у LENOVO V530s SFF', '1', '0', '0'),
    ('456', '304001', 'DESKTOP PC', '011487', 'г/у DELL 790USFF, i7-2600,250GB,4GB', '1', '0', '0'),
    ('457', '304001', 'DESKTOP PC', '011517', 'г/у DELL OPTIPLEX 3080SFF', '1', '0', '0'),
    ('458', '304001', 'DESKTOP PC', '011518', 'г/у DELL OPTIPLEX 3080MFF', '1', '0', '0'),
    ('459', '304001', 'DESKTOP PC', '011686', 'г/у DELL OPTIPLEX 3080MFF i5/8GB/256GB', '1', '0', '0'),
    ('460', '304001', 'DESKTOP PC', '012750', 'г/у DELL OPTIPLEX 3090MFF', '1', '0', '0'),
    ('461', '304001', 'DESKTOP PC', '013017', 'г/у HP8300 USDT (REF)', '1', '0', '0'),
    ('462', '304001', 'DESKTOP PC', '013044', 'г/у DELL OPTIPLEX 3050MFF (REF)', '1', '0', '0'),
    ('463', '304005', 'INDUSTRIAL PC', '000255', 'г/у биолгв.тупоу FEC BP-363 TYPE G', '1', '0', '0'),
    ('464', '304005', 'INDUSTRIAL PC', '000263', 'г/у биолгв.тупоу FEC BP-363 TYPE C', '1', '0', '0'),
    ('465', '304005', 'INDUSTRIAL PC', '006163', 'г/у FANLESS BOX+AMD CPU GX2-400', '1', '0', '0'),
    ('466', '304005', 'INDUSTRIAL PC', '006182', 'г/у EMBEDDED BOX ARK-3381', '1', '0', '0'),
    ('467', '304005', 'INDUSTRIAL PC', '007304', 'г/у биолгв. тупоу FEC BP-325A-D525', '1', '0', '0'),
    ('468', '304005', 'INDUSTRIAL PC', '009601', 'г/у биолгв. тупоу FEC BP-363', '1', '0', '0'),
    ('469', '304005', 'INDUSTRIAL PC', '012448', 'г/у биолгв. тупоу, FEC GDT9030', '1', '0', '0'),
    ('470', '304005', 'INDUSTRIAL PC', '012636', 'г/у биолгв. тупоу FEC BP-363 ле OS', '1', '0', '0'),
    ('471', '304005', 'INDUSTRIAL PC', '012971', 'г/у биол. тупоу FEC GDT-9600', '1', '0', '0'),
    ('472', '304010', 'MOTHERBOARDS', '004389', 'M/B ATX S775/I945P 4DDR2 PCX16X', '1', '0', '0'),
    ('473', '304010', 'MOTHERBOARDS', '005694', 'M/B M-ATX S775/IG31', '1', '0', '0'),
    ('474', '304015', 'сйкгяои дисйои', '000711', 'Ext.HDD SEAGATE EXPANSION PORTABLE 1TB', '1', '0', '0'),
    ('475', '304015', 'сйкгяои дисйои', '006195', 'COMPACT FLASH CARD 16GB', '1', '0', '0'),
    ('476', '304015', 'сйкгяои дисйои', '006395', 'COMPACT FLASH CARD 32GB', '1', '0', '0'),
    ('477', '304015', 'сйкгяои дисйои', '008613', 'HDD SATA III XXGB (PC 3.5 INCH)', '1', '0', '0'),
    ('478', '304015', 'сйкгяои дисйои', '008614', 'HDD SATA III XXGB (NOTEBOOK 2.5 INCH)', '1', '0', '0'),
    ('479', '304015', 'сйкгяои дисйои', '009334', 'SEAGATE SSHD 2.5'' SATA FOR NUC', '1', '0', '0'),
    ('480', '304015', 'сйкгяои дисйои', '009723', 'сйкгяос дисйос SSD 120GB (2.5'')', '1', '0', '0'),
    ('481', '304015', 'сйкгяои дисйои', '009899', 'сйкгяос дисйос SSD 240GB (2.5'')', '1', '0', '0'),
    ('482', '304015', 'сйкгяои дисйои', '011156', 'енытеяийос сйкгяос дисйос SSD 256GB', '1', '0', '0'),
    ('483', '304015', 'сйкгяои дисйои', '011489', 'сйкгяос дисйос SSD 256GB (2.5'')', '1', '0', '0'),
    ('484', '304015', 'сйкгяои дисйои', '011649', 'HARD DISC 250GB SSD M2', '1', '0', '0'),
    ('485', '304015', 'сйкгяои дисйои', '013018', 'сйкгяос дисйос SSD 500GB', '1', '0', '0'),
    ('486', '304020', 'лмглес', '004435', 'RAM DIMM 1024MB DDR2 667MHz PC5300', '1', '0', '0'),
    ('487', '304020', 'лмглес', '006194', 'RAM SODIMM DDR-5 512MB 200P 333', '1', '0', '0'),
    ('488', '304020', 'лмглес', '006326', 'RAM DDR SODIMM 1GB', '1', '0', '0'),
    ('489', '304020', 'лмглес', '006552', 'RAM KING.KVR667D2S5/1GB DDR2-667MHz', '1', '0', '0'),
    ('490', '304020', 'лмглес', '006562', 'RAM TRANCEND 1GB 667MHz DDR2', '1', '0', '0'),
    ('491', '304020', 'лмглес', '010906', 'RAM DDR3L, 4GB, 1600MHz', '1', '0', '0'),
    ('492', '304020', 'лмглес', '011696', 'лмглг RAM DDR3 4GB', '1', '0', '0'),
    ('493', '304025', 'епенеяцастес', '005141', 'CPU INTEL DUAL CORE 1.80GHz LGA775 800FS', '1', '0', '0'),
    ('494', '304025', 'епенеяцастес', '005695', 'CPU INTEL DUAL CORE 2.5GHZ LGA775 2MB', '1', '0', '0'),
    ('495', '304030', 'йаятес цяажийым', '005241', 'ADAPTER VGA TO USB DA-70830', '1', '0', '0'),
    ('496', '304030', 'йаятес цяажийым', '011342', 'ADAPTOR HDMI се DVI F/M', '1', '0', '0'),
    ('497', '304030', 'йаятес цяажийым', '012449', 'ADAPTER DISPLAYPORT TO HDMI', '1', '0', '0'),
    ('498', '304030', 'йаятес цяажийым', '012450', 'ADAPTER DISPLAYPORT TO VGA', '1', '0', '0'),
    ('499', '304030', 'йаятес цяажийым', '012464', 'ADAPTER DISPLAYPORT TO DVI', '1', '0', '0'),
    ('500', '304030', 'йаятес цяажийым', '012943', 'HDMI TO VGA ADAPTOR', '1', '0', '0'),
    ('501', '304035', 'йаятес дийтуоу', '000338', 'WLAN MODULE FOR FEC BP-363', '1', '0', '0'),
    ('502', '304035', 'йаятес дийтуоу', '008168', 'WLAN MODULE FOR FEC BP-325', '1', '0', '0'),
    ('503', '304035', 'йаятес дийтуоу', '011206', 'WLAN & BLUETOOTH MODULE FOR BP-363', '1', '0', '0'),
    ('504', '304040', 'йаятес гвоу', '006314', 'SOUND CONTROLLER 5.1 USB', '1', '0', '0'),
    ('505', '304040', 'йаятес гвоу', '009811', 'USB 2.0 TO AUDIO ADAPTOR', '1', '0', '0'),
    ('506', '304040', 'йаятес гвоу', '011198', 'йаята гвоу USB 2.0', '1', '0', '0'),
    ('507', '304040', 'йаятес гвоу', '012936', 'йаята гвоу USB 2.0 (5.1CH)', '1', '0', '0'),
    ('508', '304045', 'CDROM', '004998', 'DVD-ROM SATA 16X/48X', '1', '0', '0'),
    ('509', '304060', 'MODEM - ROUTER', '005678', 'USB HUB 2.0 4 PORT', '1', '0', '0'),
    ('510', '304060', 'MODEM - ROUTER', '006206', 'HUB/SWITCH EDIMAX 8P ES-3208P', '1', '0', '0'),
    ('511', '304060', 'MODEM - ROUTER', '006321', 'SWITCH 5 PORT', '1', '0', '0'),
    ('512', '304060', 'MODEM - ROUTER', '007336', 'USB HUB 7-PORT', '1', '0', '0'),
    ('513', '304060', 'MODEM - ROUTER', '007391', 'HUB/SWITCH 5 PORT (GIGA)', '1', '0', '0'),
    ('514', '304060', 'MODEM - ROUTER', '010821', 'INDUSTRIAL CELLULAR ROUTER RUT950', '1', '0', '0'),
    ('515', '304060', 'MODEM - ROUTER', '010823', 'WiFi MAGNETIC MOUNT ANTENNA 1.5m CABLE', '1', '0', '0'),
    ('516', '304060', 'MODEM - ROUTER', '010825', '4G MAGNETIC MOUNT ANTENNA WITH 3m CABLE', '1', '0', '0'),
    ('517', '304060', 'MODEM - ROUTER', '010826', 'DINRAIL MOUNTING KIT FOR RUT950 CEL.ROUT', '1', '0', '0'),
    ('518', '304060', 'MODEM - ROUTER', '012489', 'HUB 7 PORT USB 3.0', '1', '0', '0'),
    ('519', '304060', 'MODEM - ROUTER', '012666', 'ETHERNET SWITCH 5 PORT GIGABIT', '1', '0', '0'),
    ('520', '304060', 'MODEM - ROUTER', '012945', 'HUB 7 PORT USB 3.0 DIGITUS', '1', '0', '0'),
    ('521', '304060', 'MODEM - ROUTER', '013031', 'INDUSTRIAL ROUTER G230-NQ', '1', '0', '0'),
    ('522', '304065', 'MOUSE', '002490', 'MOUSE USB', '1', '0', '0'),
    ('523', '304065', 'MOUSE', '009860', 'MOUSE WIRED, оптийо 1200 DPI, BLACK', '1', '0', '0'),
    ('524', '304065', 'MOUSE', '010445', 'MOUSE XM110K, оптийо, USB,SCROLL', '1', '0', '0'),
    ('525', '304501', 'UPS', '007601', 'UPS 650VA NETYS PE SOCOMEC USB NPE-0650', '1', '0', '0'),
    ('526', '304501', 'UPS', '007602', 'UPS 850VA NETYS PE SOCOMEC USB NPE-0850', '1', '0', '0'),
    ('527', '304501', 'UPS', '007603', 'UPS 1000VA NETYS PE USB NPE-1000-LCD', '1', '0', '0'),
    ('528', '304501', 'UPS', '007604', 'UPS 1500VA NETYS PE USB NPE-1500-LCD', '1', '0', '0'),
    ('529', '304501', 'UPS', '009986', 'UPS 800VA LINE INTERACTIVE VALUE', '1', '0', '0'),
    ('530', '304501', 'UPS', '009990', 'UPS 1500VA LINE INTERACTIVE VALUE', '1', '0', '0'),
    ('531', '304501', 'UPS', '010590', 'UPS 2000VA NETYS PE SOCOMEC USB NPE-2000', '1', '0', '0'),
    ('532', '304501', 'UPS', '010987', 'UPS 2200 VA NETYS PR', '1', '0', '0'),
    ('533', '304501', 'UPS', '010988', 'UPS 3300VA NETYS PR', '1', '0', '0'),
    ('534', '304501', 'UPS', '010989', 'UPS 1700VA NETYS PR', '1', '0', '0'),
    ('535', '304501', 'UPS', '011474', 'UPS 1500VA ETHERNET CONNECTION', '1', '0', '0'),
    ('536', '304502', 'KEYBOARDS', '000112', 'пкгйтяокоцио KS1133', '1', '0', '0'),
    ('537', '304502', 'KEYBOARDS', '000274', 'пкгйтяокоцио ле аццкийо LAYOUT,TRACKBALL', '1', '0', '0'),
    ('538', '304502', 'KEYBOARDS', '000348', 'пкгйтяокоцио ле аццкийо LAYOUT,64K,REAR', '1', '0', '0'),
    ('539', '304502', 'KEYBOARDS', '002745', 'GCK-972-PS/2-STD', '1', '0', '0'),
    ('540', '304502', 'KEYBOARDS', '005129', 'йаята CK1136 --GEBE PIN PAD', '1', '0', '0'),
    ('541', '304502', 'KEYBOARDS', '005759', 'пкгйтяокоцио летак. 330X100 GR-ENG', '1', '0', '0'),
    ('542', '304502', 'KEYBOARDS', '005817', 'пкгйтяокоцио COMBO PS/2 йаи USB', '1', '0', '0'),
    ('543', '304502', 'KEYBOARDS', '006768', 'пкгйтяокоцио ле BRAILLE+покымефийа', '1', '0', '0'),
    ('544', '304502', 'KEYBOARDS', '008631', 'METAL KEYPAD', '1', '0', '0'),
    ('545', '304502', 'KEYBOARDS', '008950', 'пкгйтяокоцио ле аяабийо LAYOUT,TRACKBALL', '1', '0', '0'),
    ('546', '304502', 'KEYBOARDS', '009550', 'пкгйтяокоцио NOD BLACK USB-PS/2', '1', '0', '0'),
    ('547', '304502', 'KEYBOARDS', '009755', 'пкгйтяокоцио - MOUSE BITMORE KM201 USB', '1', '0', '0'),
    ('548', '304502', 'KEYBOARDS', '009783', 'METAL KEY PAD', '1', '0', '0'),
    ('549', '304502', 'KEYBOARDS', '009857', 'MINI пкгйтяокоцио PT-190 POWERTECH', '1', '0', '0'),
    ('550', '304502', 'KEYBOARDS', '010089', 'пкгйтяокоцио,103 KEYS,TRACKBALL,NUMPAD', '1', '0', '0'),
    ('551', '304502', 'KEYBOARDS', '010859', 'пкгйтяокоцио ле яоуламийо LAYOUT', '1', '0', '0'),
    ('552', '304502', 'KEYBOARDS', '011189', 'KEYBOARD & MOUSE USB BLACK', '1', '0', '0'),
    ('553', '304502', 'KEYBOARDS', '011337', 'пкгйтяокоцио аццкOеккгмийо LAYOUT, REAR', '1', '0', '0'),
    ('554', '304502', 'KEYBOARDS', '013020', 'KEYBOARD MINI USB', '1', '0', '0'),
    ('555', '304503', 'тяожодотийа', '000040', 'тяожодотийо PD-110A', '1', '0', '0'),
    ('556', '304503', 'тяожодотийа', '003037', 'тяожодотийо LPP-150-24', '1', '0', '0'),
    ('557', '304503', 'тяожодотийа', '003166', 'тяожодотийо 24V, 2.5A', '1', '0', '0'),
    ('558', '304503', 'тяожодотийа', '004507', 'тяожодотийо циа MINIMECH', '1', '0', '0'),
    ('559', '304503', 'тяожодотийа', '005722', 'тяожодотийо 550W циа ATX PFC', '1', '0', '0'),
    ('560', '304503', 'тяожодотийа', '006215', 'тяожодотийо MPS-200W 24V OUTPUT MED.TYPE', '1', '0', '0'),
    ('561', '304503', 'тяожодотийа', '006518', 'тяожодотийо RD-125-2412', '1', '0', '0'),
    ('562', '304503', 'тяожодотийа', '006589', 'тяожодотийо RS-75-24', '1', '0', '0'),
    ('563', '304503', 'тяожодотийа', '007030', 'тяожодосиа енытеяийг (SYST-IN-PROG)', '1', '0', '0'),
    ('564', '304503', 'тяожодотийа', '007141', 'тяожодотийо RS-15-5', '1', '0', '0'),
    ('565', '304503', 'тяожодотийа', '007191', 'тяожодотийо циа CC ONE', '1', '0', '0'),
    ('566', '304503', 'тяожодотийа', '007534', 'тяожодотийо RD-125A', '1', '0', '0'),
    ('567', '304503', 'тяожодотийа', '007952', 'тяожодотийо SP-200-24', '1', '0', '0'),
    ('568', '304503', 'тяожодотийа', '008572', 'тяожодотийо LS-150-24 ROHS', '1', '0', '0'),
    ('569', '304503', 'тяожодотийа', '008573', 'тяожодотийо LS-75-12', '1', '0', '0'),
    ('570', '304503', 'тяожодотийа', '008875', 'USB жоятистгс 12V/24V 2A', '1', '0', '0'),
    ('571', '304503', 'тяожодотийа', '009005', 'тяожодотийо циа FEC INDUSTRIAL PC', '1', '0', '0'),
    ('572', '304503', 'тяожодотийа', '009035', 'тяожодотийо LPP-150-12', '1', '0', '0'),
    ('573', '304503', 'тяожодотийа', '009112', 'тяожодотийо LPS-75-24', '1', '0', '0'),
    ('574', '304503', 'тяожодотийа', '011289', 'тяожодотийо RSP-320-24', '1', '0', '0'),
    ('575', '304503', 'тяожодотийа', '011290', 'тяожодотийо LRS-75-12', '1', '0', '0'),
    ('576', '304503', 'тяожодотийа', '011324', 'тяожодотийо EPS-15-5', '1', '0', '0'),
    ('577', '304503', 'тяожодотийа', '011408', 'тяожодотийо LRS-35-12', '1', '0', '0'),
    ('578', '304503', 'тяожодотийа', '011410', 'тяожодотийо LRS-150-24', '1', '0', '0'),
    ('579', '304503', 'тяожодотийа', '011411', 'тяожодотийо RSP-200-24', '1', '0', '0'),
    ('580', '304503', 'тяожодотийа', '011412', 'тяожодотийо LRS-100-12', '1', '0', '0'),
    ('581', '304503', 'тяожодотийа', '012466', 'тяожодотийо SPV-300-24', '1', '0', '0'),
    ('582', '304503', 'тяожодотийа', '012556', 'тяожодотийо LRS-50-3.3', '1', '0', '0'),
    ('583', '304504', 'лотея', '003133', 'MOTOR C-ELEVATOR', '1', '0', '0'),
    ('584', '304504', 'лотея', '005442', 'MOTOR REF 271753', '1', '0', '0'),
    ('585', '304504', 'лотея', '005697', 'MOTOR HOPPER 24VDC 23RPM (деицла)', '1', '0', '0'),
    ('586', '304504', 'лотея', '005716', 'MOTOR REDUCTOR AITANA REF.9189300', '1', '0', '0'),
    ('587', '304504', 'лотея', '006436', 'GEAR MOTOR 15mm-941D RAT62:1', '1', '0', '0'),
    ('588', '304504', 'лотея', '006586', 'GEAR FOR MOTOR', '1', '0', '0'),
    ('589', '304504', 'лотея', '006652', 'лотOR бглатийо 35BYG304 NEMA-14 BIPOLAR', '1', '0', '0'),
    ('590', '304504', 'лотея', '006653', 'лотOR STEP 57BYGH013-01 NEMA-23 BIPOL', '1', '0', '0'),
    ('591', '304504', 'лотея', '006655', 'лотOR бглатийо PM42L-048-17 UNIPOLAR', '1', '0', '0'),
    ('592', '304504', 'лотея', '006705', 'MOTOR INSTRUMENT 9RPV 12VDC', '1', '0', '0'),
    ('593', '304504', 'лотея', '006751', 'MOTOR 39SH34-0404A.000(P/N 00038)', '1', '0', '0'),
    ('594', '304504', 'лотея', '006891', 'GEARMOTOR ST37/11/200', '1', '0', '0'),
    ('595', '304504', 'лотея', '009596', 'GEAR MOTOR DC 12V 10rpm', '1', '0', '0'),
    ('596', '304504', 'лотея', '010150', 'GEARMOTOR ST37-DC32.29', '1', '0', '0'),
    ('597', '304504', 'лотея', '010529', 'DC GEAR MOTOR 25mm - 12V 100RPM', '1', '0', '0'),
    ('598', '304504', 'лотея', '010858', 'DC GEAR MOTOR 25mm - 12V 400RPM', '1', '0', '0'),
    ('599', '304504', 'лотея', '011121', 'MOTOR S30K 12V/14RPM', '1', '0', '0'),
    ('600', '304504', 'лотея', '011493', 'GEARMOTOR ST37-DC30.47', '1', '0', '0'),
    ('601', '304505', 'амелистгяес', '000098', 'амелистгяас 50в50в15лл 12V DC', '1', '0', '0'),
    ('602', '304505', 'амелистгяес', '000547', 'амелистгяас PAPST 3412NG 12VDC', '1', '0', '0'),
    ('603', '304505', 'амелистгяес', '001826', 'ситес амелистгяым 90в90лл летаккийес', '1', '0', '0'),
    ('604', '304505', 'амелистгяес', '002878', 'амелистгяас PAPST 512F 50X50X15лл 12VDC', '1', '0', '0'),
    ('605', '304505', 'амелистгяес', '006318', 'ситес амелистгяым 92X92лл', '1', '0', '0'),
    ('606', '304505', 'амелистгяес', '008535', 'амелистгяес PAPST 3314г', '1', '0', '0'),
    ('607', '304505', 'амелистгяес', '008744', 'амелистгяес аномийои 3414NGHH', '1', '0', '0'),
    ('608', '304505', 'амелистгяес', '009277', 'амелистгяас PAPST 3314NHH', '1', '0', '0'),
    ('609', '304505', 'амелистгяес', '011162', 'FRONT CPU FAN FOR HP 8300 USDT', '1', '0', '0'),
    ('610', '304506', 'алоятисея', '000076', 'алоятисея 82570 LIFT-O-MAT', '1', '0', '0'),
    ('611', '304506', 'алоятисея', '004578', 'алоятисея 82597 LIFT-O-MAT(200N)', '1', '0', '0'),
    ('612', '304506', 'алоятисея', '004580', 'алоятисея 082627 LIFT-O-MAT(300N)', '1', '0', '0'),
    ('613', '304506', 'алоятисея', '004582', 'алоятисея 094358 LIFT-O-MAT(400N)', '1', '0', '0'),
    ('614', '304506', 'алоятисея', '005700', 'алоятисея LIFT-O-MAT 031430', '1', '0', '0'),
    ('615', '304506', 'алоятисея', '009472', 'алоятисея 082600 LIFT-O-MAT(250N)', '1', '0', '0'),
    ('616', '304506', 'алоятисея', '010578', 'алоятисея 363-203/160/500м', '1', '0', '0'),
    ('617', '304506', 'алоятисея', '010579', 'алоятисея 363-203/160/600м', '1', '0', '0'),
    ('618', '304506', 'алоятисея', '010588', 'алоятисея 363-203/160/700м', '1', '0', '0'),
    ('619', '304507', 'лецажыма', '001536', 'лецажымо 2 1/2'' 8R уD66 6', '1', '0', '0'),
    ('620', '304507', 'лецажыма', '006363', 'лецажымо 8ыл F2250C AVE', '1', '0', '0'),
    ('621', '304507', 'лецажыма', '009557', 'лецажымо 1 1/2'' 8ы 0,2W', '1', '0', '0'),
    ('622', '304508', 'йкеидаяиес', '000086', 'йкеидаяиа 458500000-458503CH', '1', '0', '0'),
    ('623', '304508', 'йкеидаяиес', '000148', 'йкеидаяиа PRESIDENT A (71111/0544)', '1', '0', '0'),
    ('624', '304508', 'йкеидаяиес', '000149', 'йкеидаяиа (84041/0002)', '1', '0', '0'),
    ('625', '304508', 'йкеидаяиес', '000150', 'яодека йкеидаяиас (93000/0001)', '1', '0', '0'),
    ('626', '304508', 'йкеидаяиес', '000151', 'полоко йкеидаяиас (91065/0001)', '1', '0', '0'),
    ('627', '304508', 'йкеидаяиес', '000165', 'веяоуки лийяо циа йкеидаяиа 90005/0002', '1', '0', '0'),
    ('628', '304508', 'йкеидаяиес', '000251', 'йкеидаяиа VENIA V1078KD', '1', '0', '0'),
    ('629', '304508', 'йкеидаяиес', '000268', 'йкеидаяиа диайоптгс гкейт.лифас', '1', '0', '0'),
    ('630', '304508', 'йкеидаяиес', '000278', 'йкеидаяиа диайоптгс гкейтяомийг', '1', '0', '0'),
    ('631', '304508', 'йкеидаяиес', '000349', 'йкеидаяиа DESMO CASINO D1118KD', '1', '0', '0'),
    ('632', '304508', 'йкеидаяиес', '000640', 'цкысса CAM FOR GEM LOCKS (BENDED)', '1', '0', '0'),
    ('633', '304508', 'йкеидаяиес', '000930', 'йакулла йкеидаяиас ROUND ESCUTCHEON 50MM', '1', '0', '0'),
    ('634', '304508', 'йкеидаяиес', '001078', 'йкеидаяиа VENIA LOCK 28.6MM KEY DIFFEREN', '1', '0', '0'),
    ('635', '304508', 'йкеидаяиес', '001079', 'йкеидаяиа VENIA 15.9MM', '1', '0', '0'),
    ('636', '304508', 'йкеидаяиес', '001081', 'йкеидаяиа асжакеиас SERRURE', '1', '0', '0'),
    ('637', '304508', 'йкеидаяиес', '001084', 'йкеидаяиа патгтг асжакеиас S2200KD', '1', '0', '0'),
    ('638', '304508', 'йкеидаяиес', '001795', 'яодека йкеидаяиас BOLTWORK STANDARD', '1', '0', '0'),
    ('639', '304508', 'йкеидаяиес', '003131', 'йкеидаяиа SERATURA MOD.541.0 MOTTURA', '1', '0', '0'),
    ('640', '304508', 'йкеидаяиес', '003132', 'йкеидаяиа KEY KIT 1+2 MOD.5/6 + TIMB RIE', '1', '0', '0'),
    ('641', '304508', 'йкеидаяиес', '004938', 'йкеидаяиа патгтг 2610 KD(ABA)', '1', '0', '0'),
    ('642', '304508', 'йкеидаяиес', '005713', 'INPUT UNIT LG3710 (82861/0001)', '1', '0', '0'),
    ('643', '304508', 'йкеидаяиес', '005714', 'LOCK SWINGBOLT 39E KG4300 (82822/0002)', '1', '0', '0'),
    ('644', '304508', 'йкеидаяиес', '005800', 'йкеидаяиа PUSH BUTTON', '1', '0', '0'),
    ('645', '304508', 'йкеидаяиес', '005818', 'йкеиди пеяистяожгс', '1', '0', '0'),
    ('646', '304508', 'йкеидаяиес', '006016', 'гкейтяомийг йкеидаяиа вяомойахустеягсгс', '1', '0', '0'),
    ('647', '304508', 'йкеидаяиес', '006065', 'RESETBOX 6066 FOR 66E/39E,LG6066', '1', '0', '0'),
    ('648', '304508', 'йкеидаяиес', '007133', 'яодека йкеидаяиас KABA 93000/0014', '1', '0', '0'),
    ('649', '304508', 'йкеидаяиес', '007142', 'пеяистяежолемо веяоуки ле йкеидаяиа', '1', '0', '0'),
    ('650', '304508', 'йкеидаяиес', '007154', 'йкеиди пеяистяежолемоу веяоукиоу', '1', '0', '0'),
    ('651', '304508', 'йкеидаяиес', '007155', 'пяоейтасг цкыссас пеяистяеж. веяоукиоу', '1', '0', '0'),
    ('652', '304508', 'йкеидаяиес', '009234', 'цкысса пеяистя/моу йкеидиоу 1000-U544-23', '1', '0', '0'),
    ('653', '304508', 'йкеидаяиес', '009760', 'VARIATOR B - STANDARD WITHOUT KEYS', '1', '0', '0'),
    ('654', '304508', 'йкеидаяиес', '010009', 'полоко йкеидаяиас MODEL 91063', '1', '0', '0'),
    ('655', '304508', 'йкеидаяиес', '010450', 'INPUT UNIT LG5715', '1', '0', '0'),
    ('656', '304508', 'йкеидаяиес', '010980', 'BOLTWORK DEGENDER UNIVERS (84031)', '1', '0', '0'),
    ('657', '304508', 'йкеидаяиес', '010981', 'ELECTR.SAFE.LOCK CB-30', '1', '0', '0'),
    ('658', '304508', 'йкеидаяиес', '010986', 'BOLTWORK HANDLE 8mm', '1', '0', '0'),
    ('659', '304508', 'йкеидаяиес', '011001', 'PROGRAMMING S/W FOR ELECTRONIC LOCK', '1', '0', '0'),
    ('660', '304508', 'йкеидаяиес', '011325', 'LOCK SET (2 CAM LOCKS + 4 PUSH IN LOCKS', '1', '0', '0'),
    ('661', '304508', 'йкеидаяиес', '011326', 'пеяистяежолемо веяоуки выяис йкеидаяиа', '1', '0', '0'),
    ('662', '304508', 'йкеидаяиес', '011327', 'MASTER KEY FOR LOCK SET (011325)', '1', '0', '0'),
    ('663', '304508', 'йкеидаяиес', '011328', 'PROFILE HALF CYLINDER PA PUSH BUTTON', '1', '0', '0'),
    ('664', '304508', 'йкеидаяиес', '011488', 'GRAND MASTER KEY FOR LOCK SET (011325)', '1', '0', '0'),
    ('665', '304508', 'йкеидаяиес', '012975', 'йкеидаяиа PRESIDENT A (71111/0245)', '1', '0', '0'),
    ('666', '304508', 'йкеидаяиес', '013021', 'LA GARD 702D', '1', '0', '0'),
    ('667', '304508', 'йкеидаяиес', '013022', 'LOCK 70 x SWING BOLT', '1', '0', '0'),
    ('668', '304508', 'йкеидаяиес', '013023', 'LA GARD 702', '1', '0', '0'),
    ('669', '304509', 'сусйеуес еидийым пяодиацяажым', '005646', 'AIR CONDITION KG-4482', '1', '0', '0'),
    ('670', '304509', 'сусйеуес еидийым пяодиацяажым', '006906', 'сумацеялос йяадаслиайос ле тгкевеияисло', '1', '0', '0'),
    ('671', '304509', 'сусйеуес еидийым пяодиацяажым', '009978', 'ENCLOSURE HEATER 400W/230Vac', '1', '0', '0'),
    ('672', '304509', 'сусйеуес еидийым пяодиацяажым', '010585', 'суяяаптийг ломада (STAPLER)', '1', '0', '0'),
    ('673', '304509', 'сусйеуес еидийым пяодиацяажым', '012641', 'MICROPHONE', '1', '0', '0'),
    ('674', '304509', 'сусйеуес еидийым пяодиацяажым', '012917', 'PLASTIC BOX ле MULTI-SOCKET IP MODULE', '1', '0', '0'),
    ('675', '304509', 'сусйеуес еидийым пяодиацяажым', '012918', 'LCD KEYPAD WITH PROX', '1', '0', '0'),
    ('676', '304509', 'сусйеуес еидийым пяодиацяажым', '012919', 'TAG 13.56MHZ', '1', '0', '0'),
    ('677', '304509', 'сусйеуес еидийым пяодиацяажым', '012920', 'есытеяийг сеиягма SP-110', '1', '0', '0'),
    ('678', '304509', 'сусйеуес еидийым пяодиацяажым', '012921', 'PL LED INDICATOR йоййимо & пяасимо', '1', '0', '0'),
    ('679', '304509', 'сусйеуес еидийым пяодиацяажым', '012922', 'амивмеутгс йяадаслым G3', '1', '0', '0'),
    ('680', '304509', 'сусйеуес еидийым пяодиацяажым', '012923', 'ADAPTOR FROM PANEL TO PC RS-232', '1', '0', '0'),
    ('681', '304510', 'аисхгтгяес', '013032', 'аисхгтгяас упеягвым адиабяовос', '1', '0', '0'),
    ('682', '304511', 'амтеммес', '008201', 'йеяаиа стецамг WiFi', '1', '0', '0'),
    ('683', '304511', 'амтеммес', '008574', 'SMA ADAPTOR йеяаиас', '1', '0', '0'),
    ('684', '304511', 'амтеммес', '009430', 'йеяаиа стецамг WiFi', '1', '0', '0'),
    ('685', '304511', 'амтеммес', '010230', 'WIFI USB ADAPTER AC600 ANTENNA', '1', '0', '0'),
    ('686', '304513', 'йалеяес', '000365', 'WEB CAMERA LOGITECH C920', '1', '0', '0'),
    ('687', '304513', 'йалеяес', '008292', 'CCD PINHOLE CAMERA 1.3 INCH', '1', '0', '0'),
    ('688', '304513', 'йалеяес', '008365', 'CCTV COLOR CAMERA', '1', '0', '0'),
    ('689', '304513', 'йалеяес', '009634', 'WEB CAMERA & MICROPHONE MICROSOFT HD3000', '1', '0', '0'),
    ('690', '304513', 'йалеяес', '011512', 'WEB CAMERA LOGITECH BRIO 4K', '1', '0', '0');
   

		SET IDENTITY_INSERT dbo.[tblCommonPeripherals] ON; 
		
		set @id =1
		select @count=count(*) from @tableCommonPeripherals
		while @id<=@count
		begin
		    select @code=PeripheralTypeCode from @tableCommonPeripherals where id=@id
			--print @code
		    select @extid=id from @tableCommonPeripheralsTypes where  code=@code
			if @extid is not null  insert into [tblCommonPeripherals] ([Id],[Name],[Code],[PeripheralTypeId],[IsActive],[CreatedAt],[UpdatedAt])select id, Name,Code,@extid,isactive,CreatedAt,UpdatedAt from @tableCommonPeripherals where id=@id
			set @id=@id+1
		end

		select @maxid=max(Id)+1 from @tableCommonPeripherals
        DBCC CHECKIDENT ([tblCommonPeripherals], RESEED, @maxid)

		SET IDENTITY_INSERT dbo.[tblCommonPeripherals] off; 

-- select * from [tblCommonPeripherals]



/**************************************************************
				 MachineFamilies
**************************************************************/

use [CommonFoundation]
DECLARE @tableCommonMachineFamilies TABLE (
    [Id] [int] ,
	[Code] [int] NOT NULL,
	[Name] [nvarchar](50) NULL,
	[IsActive] [bit] NULL,
	[CreatedAt] [bigint] NOT NULL,
	[UpdatedAt] [bigint] NOT NULL)

INSERT INTO @tableCommonMachineFamilies (Id,Code,Name,IsActive,CreatedAt,UpdatedAt)
VALUES
    ('1', '509002', 'APS CASHLESS ADV KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('2', '509003', 'APS CASHLESS TTW KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('3', '509004', 'APS CASHLESS WM KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('4', '509005', 'APS-CASHLESS KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('5', '509006', 'APS-CASHLESS PLUS KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('6', '509007', 'APS-COMPACT KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('7', '509008', 'APS COMPACT NL KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('8', '509009', 'APS COMPACT PLUS KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('9', '509016', 'OPT-STD KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('10', '509017', 'OPT-DS KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('11', '509018', 'OPT-ONE KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('12', '509030', 'ADSS-PAS KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('13', '509031', 'ADSS SL KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('14', '509032', 'ADSS PL KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('15', '509033', 'ADSS-SAD KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('16', '509046', 'CASH SMART PLUS KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('17', '509047', 'CASH SMART DESK KIOSK FAMILY', '1', '1657698550', '1657698550'),
    ('18', '509055', 'PASSBOOK KIOSK FAMILY', '1', '1657698550', '1657698550');


SET IDENTITY_INSERT dbo.[tblCommonMachineFamilies] ON; 

insert into [tblCommonMachineFamilies](Id,Code,Name,IsActive,CreatedAt,UpdatedAt) select * from @tableCommonMachineFamilies

select @maxid=max(Id)+1 from @tableCommonMachineFamilies
DBCC CHECKIDENT ([tblCommonMachineFamilies], RESEED, @maxid)

SET IDENTITY_INSERT dbo.[tblCommonMachineFamilies] OFF; 



/**************************************************************
				 MachineModels - MachineModelPeripherals
**************************************************************/
use [CommonFoundation]
DECLARE @tableCommonMachineModels TABLE (
    [Id] [int] ,
	[FamilyCode] [nvarchar](150) NOT NULL,
	[Code] [nvarchar](150) NOT NULL,
	[Name] [nvarchar](150) NOT NULL,
	[PeripheralCode] [nvarchar](150) NOT NULL,
	MachineFamilyId int,
	PeripheralId int,
	[IsActive] [bit] NULL,
	[CreatedAt] [bigint] NOT NULL,
	[UpdatedAt] [bigint] NOT NULL)

	INSERT INTO @tableCommonMachineModels (Id,FamilyCode,Code,Name,PeripheralCode,MachineFamilyId,PeripheralId,IsActive,CreatedAt,UpdatedAt)
VALUES
    ('1', '509017', '008553', 'OPT DS-M (FULL)', '008371', '0', '0', '1', '1657698550', '1657698550'),
    ('2', '509017', '008553', 'OPT DS-M (FULL)', '012500', '0', '0', '1', '1657698550', '1657698550'),
    ('3', '509017', '008553', 'OPT DS-M (FULL)', '011413', '0', '0', '1', '1657698550', '1657698550'),
    ('4', '509017', '008553', 'OPT DS-M (FULL)', '011414', '0', '0', '1', '1657698550', '1657698550'),
    ('5', '509017', '008553', 'OPT DS-M (FULL)', '011415', '0', '0', '1', '1657698550', '1657698550'),
    ('6', '509017', '008553', 'OPT DS-M (FULL)', '009141', '0', '0', '1', '1657698550', '1657698550'),
    ('7', '509017', '008553', 'OPT DS-M (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('8', '509017', '008553', 'OPT DS-M (FULL)', '006211', '0', '0', '1', '1657698550', '1657698550'),
    ('9', '509017', '008553', 'OPT DS-M (FULL)', '006228', '0', '0', '1', '1657698550', '1657698550'),
    ('10', '509017', '008553', 'OPT DS-M (FULL)', '008924', '0', '0', '1', '1657698550', '1657698550'),
    ('11', '509017', '008553', 'OPT DS-M (FULL)', '009601', '0', '0', '1', '1657698550', '1657698550'),
    ('12', '509017', '008553', 'OPT DS-M (FULL)', '012636', '0', '0', '1', '1657698550', '1657698550'),
    ('13', '509017', '008553', 'OPT DS-M (FULL)', '009899', '0', '0', '1', '1657698550', '1657698550'),
    ('14', '509017', '008553', 'OPT DS-M (FULL)', '012936', '0', '0', '1', '1657698550', '1657698550'),
    ('15', '509017', '008553', 'OPT DS-M (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('16', '509017', '008553', 'OPT DS-M (FULL)', '003037', '0', '0', '1', '1657698550', '1657698550'),
    ('17', '509017', '008553', 'OPT DS-M (FULL)', '009005', '0', '0', '1', '1657698550', '1657698550'),
    ('18', '509017', '008553', 'OPT DS-M (FULL)', '011290', '0', '0', '1', '1657698550', '1657698550'),
    ('19', '509017', '008553', 'OPT DS-M (FULL)', '006318', '0', '0', '1', '1657698550', '1657698550'),
    ('20', '509017', '008553', 'OPT DS-M (FULL)', '008744', '0', '0', '1', '1657698550', '1657698550'),
    ('21', '509017', '008553', 'OPT DS-M (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('22', '509017', '008553', 'OPT DS-M (FULL)', '005714', '0', '0', '1', '1657698550', '1657698550'),
    ('23', '509017', '008553', 'OPT DS-M (FULL)', '010450', '0', '0', '1', '1657698550', '1657698550'),
    ('24', '509017', '008553', 'OPT DS-M (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('25', '509016', '008640', 'OPT STD-M (FULL)', '008371', '0', '0', '1', '1657698550', '1657698550'),
    ('26', '509016', '008640', 'OPT STD-M (FULL)', '012500', '0', '0', '1', '1657698550', '1657698550'),
    ('27', '509016', '008640', 'OPT STD-M (FULL)', '011413', '0', '0', '1', '1657698550', '1657698550'),
    ('28', '509016', '008640', 'OPT STD-M (FULL)', '011414', '0', '0', '1', '1657698550', '1657698550'),
    ('29', '509016', '008640', 'OPT STD-M (FULL)', '011415', '0', '0', '1', '1657698550', '1657698550'),
    ('30', '509016', '008640', 'OPT STD-M (FULL)', '009721', '0', '0', '1', '1657698550', '1657698550'),
    ('31', '509016', '008640', 'OPT STD-M (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('32', '509016', '008640', 'OPT STD-M (FULL)', '006211', '0', '0', '1', '1657698550', '1657698550'),
    ('33', '509016', '008640', 'OPT STD-M (FULL)', '006228', '0', '0', '1', '1657698550', '1657698550'),
    ('34', '509016', '008640', 'OPT STD-M (FULL)', '008922', '0', '0', '1', '1657698550', '1657698550'),
    ('35', '509016', '008640', 'OPT STD-M (FULL)', '009601', '0', '0', '1', '1657698550', '1657698550'),
    ('36', '509016', '008640', 'OPT STD-M (FULL)', '012636', '0', '0', '1', '1657698550', '1657698550'),
    ('37', '509016', '008640', 'OPT STD-M (FULL)', '009899', '0', '0', '1', '1657698550', '1657698550'),
    ('38', '509016', '008640', 'OPT STD-M (FULL)', '012936', '0', '0', '1', '1657698550', '1657698550'),
    ('39', '509016', '008640', 'OPT STD-M (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('40', '509016', '008640', 'OPT STD-M (FULL)', '007601', '0', '0', '1', '1657698550', '1657698550'),
    ('41', '509016', '008640', 'OPT STD-M (FULL)', '003037', '0', '0', '1', '1657698550', '1657698550'),
    ('42', '509016', '008640', 'OPT STD-M (FULL)', '009005', '0', '0', '1', '1657698550', '1657698550'),
    ('43', '509016', '008640', 'OPT STD-M (FULL)', '009035', '0', '0', '1', '1657698550', '1657698550'),
    ('44', '509016', '008640', 'OPT STD-M (FULL)', '006318', '0', '0', '1', '1657698550', '1657698550'),
    ('45', '509016', '008640', 'OPT STD-M (FULL)', '008744', '0', '0', '1', '1657698550', '1657698550'),
    ('46', '509016', '008640', 'OPT STD-M (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('47', '509016', '008640', 'OPT STD-M (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('48', '509017', '008825', 'OPT DS-C (FULL)', '000013', '0', '0', '1', '1657698550', '1657698550'),
    ('49', '509017', '008825', 'OPT DS-C (FULL)', '000291', '0', '0', '1', '1657698550', '1657698550'),
    ('50', '509017', '008825', 'OPT DS-C (FULL)', '006148', '0', '0', '1', '1657698550', '1657698550'),
    ('51', '509017', '008825', 'OPT DS-C (FULL)', '010675', '0', '0', '1', '1657698550', '1657698550'),
    ('52', '509017', '008825', 'OPT DS-C (FULL)', '010676', '0', '0', '1', '1657698550', '1657698550'),
    ('53', '509017', '008825', 'OPT DS-C (FULL)', '010678', '0', '0', '1', '1657698550', '1657698550'),
    ('54', '509017', '008825', 'OPT DS-C (FULL)', '012901', '0', '0', '1', '1657698550', '1657698550'),
    ('55', '509017', '008825', 'OPT DS-C (FULL)', '012902', '0', '0', '1', '1657698550', '1657698550'),
    ('56', '509017', '008825', 'OPT DS-C (FULL)', '011413', '0', '0', '1', '1657698550', '1657698550'),
    ('57', '509017', '008825', 'OPT DS-C (FULL)', '011414', '0', '0', '1', '1657698550', '1657698550'),
    ('58', '509017', '008825', 'OPT DS-C (FULL)', '011415', '0', '0', '1', '1657698550', '1657698550'),
    ('59', '509017', '008825', 'OPT DS-C (FULL)', '009141', '0', '0', '1', '1657698550', '1657698550'),
    ('60', '509017', '008825', 'OPT DS-C (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('61', '509017', '008825', 'OPT DS-C (FULL)', '006211', '0', '0', '1', '1657698550', '1657698550'),
    ('62', '509017', '008825', 'OPT DS-C (FULL)', '006228', '0', '0', '1', '1657698550', '1657698550'),
    ('63', '509017', '008825', 'OPT DS-C (FULL)', '008924', '0', '0', '1', '1657698550', '1657698550'),
    ('64', '509017', '008825', 'OPT DS-C (FULL)', '009601', '0', '0', '1', '1657698550', '1657698550'),
    ('65', '509017', '008825', 'OPT DS-C (FULL)', '012636', '0', '0', '1', '1657698550', '1657698550'),
    ('66', '509017', '008825', 'OPT DS-C (FULL)', '009899', '0', '0', '1', '1657698550', '1657698550'),
    ('67', '509017', '008825', 'OPT DS-C (FULL)', '012936', '0', '0', '1', '1657698550', '1657698550'),
    ('68', '509017', '008825', 'OPT DS-C (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('69', '509017', '008825', 'OPT DS-C (FULL)', '003037', '0', '0', '1', '1657698550', '1657698550'),
    ('70', '509017', '008825', 'OPT DS-C (FULL)', '009005', '0', '0', '1', '1657698550', '1657698550'),
    ('71', '509017', '008825', 'OPT DS-C (FULL)', '011290', '0', '0', '1', '1657698550', '1657698550'),
    ('72', '509017', '008825', 'OPT DS-C (FULL)', '006318', '0', '0', '1', '1657698550', '1657698550'),
    ('73', '509017', '008825', 'OPT DS-C (FULL)', '008744', '0', '0', '1', '1657698550', '1657698550'),
    ('74', '509017', '008825', 'OPT DS-C (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('75', '509017', '008825', 'OPT DS-C (FULL)', '005714', '0', '0', '1', '1657698550', '1657698550'),
    ('76', '509017', '008825', 'OPT DS-C (FULL)', '010450', '0', '0', '1', '1657698550', '1657698550'),
    ('77', '509017', '008825', 'OPT DS-C (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('78', '509031', '010065', 'ADSS-PAS SL (FULL)', '000350', '0', '0', '1', '1657698550', '1657698550'),
    ('79', '509031', '010065', 'ADSS-PAS SL (FULL)', '009721', '0', '0', '1', '1657698550', '1657698550'),
    ('80', '509031', '010065', 'ADSS-PAS SL (FULL)', '008979', '0', '0', '1', '1657698550', '1657698550'),
    ('81', '509031', '010065', 'ADSS-PAS SL (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('82', '509031', '010065', 'ADSS-PAS SL (FULL)', '010127', '0', '0', '1', '1657698550', '1657698550'),
    ('83', '509031', '010065', 'ADSS-PAS SL (FULL)', '006707', '0', '0', '1', '1657698550', '1657698550'),
    ('84', '509031', '010065', 'ADSS-PAS SL (FULL)', '011419', '0', '0', '1', '1657698550', '1657698550'),
    ('85', '509031', '010065', 'ADSS-PAS SL (FULL)', '006687', '0', '0', '1', '1657698550', '1657698550'),
    ('86', '509031', '010065', 'ADSS-PAS SL (FULL)', '010010', '0', '0', '1', '1657698550', '1657698550'),
    ('87', '509031', '010065', 'ADSS-PAS SL (FULL)', '012750', '0', '0', '1', '1657698550', '1657698550'),
    ('88', '509031', '010065', 'ADSS-PAS SL (FULL)', '011649', '0', '0', '1', '1657698550', '1657698550'),
    ('89', '509031', '010065', 'ADSS-PAS SL (FULL)', '005678', '0', '0', '1', '1657698550', '1657698550'),
    ('90', '509031', '010065', 'ADSS-PAS SL (FULL)', '007336', '0', '0', '1', '1657698550', '1657698550'),
    ('91', '509031', '010065', 'ADSS-PAS SL (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('92', '509031', '010065', 'ADSS-PAS SL (FULL)', '007603', '0', '0', '1', '1657698550', '1657698550'),
    ('93', '509031', '010065', 'ADSS-PAS SL (FULL)', '011337', '0', '0', '1', '1657698550', '1657698550'),
    ('94', '509031', '010065', 'ADSS-PAS SL (FULL)', '009035', '0', '0', '1', '1657698550', '1657698550'),
    ('95', '509031', '010065', 'ADSS-PAS SL (FULL)', '011324', '0', '0', '1', '1657698550', '1657698550'),
    ('96', '509031', '010065', 'ADSS-PAS SL (FULL)', '011411', '0', '0', '1', '1657698550', '1657698550'),
    ('97', '509031', '010065', 'ADSS-PAS SL (FULL)', '006751', '0', '0', '1', '1657698550', '1657698550'),
    ('98', '509031', '010065', 'ADSS-PAS SL (FULL)', '006891', '0', '0', '1', '1657698550', '1657698550'),
    ('99', '509031', '010065', 'ADSS-PAS SL (FULL)', '010858', '0', '0', '1', '1657698550', '1657698550'),
    ('100', '509031', '010065', 'ADSS-PAS SL (FULL)', '011121', '0', '0', '1', '1657698550', '1657698550'),
    ('101', '509031', '010065', 'ADSS-PAS SL (FULL)', '000547', '0', '0', '1', '1657698550', '1657698550'),
    ('102', '509031', '010065', 'ADSS-PAS SL (FULL)', '006318', '0', '0', '1', '1657698550', '1657698550'),
    ('103', '509031', '010065', 'ADSS-PAS SL (FULL)', '004582', '0', '0', '1', '1657698550', '1657698550'),
    ('104', '509031', '010065', 'ADSS-PAS SL (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('105', '509031', '010065', 'ADSS-PAS SL (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('106', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '011413', '0', '0', '1', '1657698550', '1657698550'),
    ('107', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '011414', '0', '0', '1', '1657698550', '1657698550'),
    ('108', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '011415', '0', '0', '1', '1657698550', '1657698550'),
    ('109', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '009721', '0', '0', '1', '1657698550', '1657698550'),
    ('110', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('111', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '006133', '0', '0', '1', '1657698550', '1657698550'),
    ('112', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '011668', '0', '0', '1', '1657698550', '1657698550'),
    ('113', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '011552', '0', '0', '1', '1657698550', '1657698550'),
    ('114', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '010010', '0', '0', '1', '1657698550', '1657698550'),
    ('115', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '011188', '0', '0', '1', '1657698550', '1657698550'),
    ('116', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '009899', '0', '0', '1', '1657698550', '1657698550'),
    ('117', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('118', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '007601', '0', '0', '1', '1657698550', '1657698550'),
    ('119', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '006518', '0', '0', '1', '1657698550', '1657698550'),
    ('120', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '000547', '0', '0', '1', '1657698550', '1657698550'),
    ('121', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '009557', '0', '0', '1', '1657698550', '1657698550'),
    ('122', '509005', '010075', 'APS CASHLESS ENTRY (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('123', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '011413', '0', '0', '1', '1657698550', '1657698550'),
    ('124', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '011414', '0', '0', '1', '1657698550', '1657698550'),
    ('125', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '011415', '0', '0', '1', '1657698550', '1657698550'),
    ('126', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '009141', '0', '0', '1', '1657698550', '1657698550'),
    ('127', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('128', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '006211', '0', '0', '1', '1657698550', '1657698550'),
    ('129', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '006228', '0', '0', '1', '1657698550', '1657698550'),
    ('130', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '008924', '0', '0', '1', '1657698550', '1657698550'),
    ('131', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '009601', '0', '0', '1', '1657698550', '1657698550'),
    ('132', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '012636', '0', '0', '1', '1657698550', '1657698550'),
    ('133', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '009899', '0', '0', '1', '1657698550', '1657698550'),
    ('134', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '012936', '0', '0', '1', '1657698550', '1657698550'),
    ('135', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('136', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '003037', '0', '0', '1', '1657698550', '1657698550'),
    ('137', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '009005', '0', '0', '1', '1657698550', '1657698550'),
    ('138', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '011290', '0', '0', '1', '1657698550', '1657698550'),
    ('139', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '006318', '0', '0', '1', '1657698550', '1657698550'),
    ('140', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '008744', '0', '0', '1', '1657698550', '1657698550'),
    ('141', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('142', '509017', '010210', 'OPT DS-CASHLESS (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('143', '509032', '011462', 'ADSS SAD PL (FULL)', '008371', '0', '0', '1', '1657698550', '1657698550'),
    ('144', '509032', '011462', 'ADSS SAD PL (FULL)', '012500', '0', '0', '1', '1657698550', '1657698550'),
    ('145', '509032', '011462', 'ADSS SAD PL (FULL)', '008758', '0', '0', '1', '1657698550', '1657698550'),
    ('146', '509032', '011462', 'ADSS SAD PL (FULL)', '006647', '0', '0', '1', '1657698550', '1657698550'),
    ('147', '509032', '011462', 'ADSS SAD PL (FULL)', '009523', '0', '0', '1', '1657698550', '1657698550'),
    ('148', '509032', '011462', 'ADSS SAD PL (FULL)', '009615', '0', '0', '1', '1657698550', '1657698550'),
    ('149', '509032', '011462', 'ADSS SAD PL (FULL)', '000350', '0', '0', '1', '1657698550', '1657698550'),
    ('150', '509032', '011462', 'ADSS SAD PL (FULL)', '009721', '0', '0', '1', '1657698550', '1657698550'),
    ('151', '509032', '011462', 'ADSS SAD PL (FULL)', '008979', '0', '0', '1', '1657698550', '1657698550'),
    ('152', '509032', '011462', 'ADSS SAD PL (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('153', '509032', '011462', 'ADSS SAD PL (FULL)', '010127', '0', '0', '1', '1657698550', '1657698550'),
    ('154', '509032', '011462', 'ADSS SAD PL (FULL)', '006133', '0', '0', '1', '1657698550', '1657698550'),
    ('155', '509032', '011462', 'ADSS SAD PL (FULL)', '006707', '0', '0', '1', '1657698550', '1657698550'),
    ('156', '509032', '011462', 'ADSS SAD PL (FULL)', '011419', '0', '0', '1', '1657698550', '1657698550'),
    ('157', '509032', '011462', 'ADSS SAD PL (FULL)', '006687', '0', '0', '1', '1657698550', '1657698550'),
    ('158', '509032', '011462', 'ADSS SAD PL (FULL)', '011668', '0', '0', '1', '1657698550', '1657698550'),
    ('159', '509032', '011462', 'ADSS SAD PL (FULL)', '010010', '0', '0', '1', '1657698550', '1657698550'),
    ('160', '509032', '011462', 'ADSS SAD PL (FULL)', '012750', '0', '0', '1', '1657698550', '1657698550'),
    ('161', '509032', '011462', 'ADSS SAD PL (FULL)', '011649', '0', '0', '1', '1657698550', '1657698550'),
    ('162', '509032', '011462', 'ADSS SAD PL (FULL)', '005678', '0', '0', '1', '1657698550', '1657698550'),
    ('163', '509032', '011462', 'ADSS SAD PL (FULL)', '007336', '0', '0', '1', '1657698550', '1657698550'),
    ('164', '509032', '011462', 'ADSS SAD PL (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('165', '509032', '011462', 'ADSS SAD PL (FULL)', '007604', '0', '0', '1', '1657698550', '1657698550'),
    ('166', '509032', '011462', 'ADSS SAD PL (FULL)', '011337', '0', '0', '1', '1657698550', '1657698550'),
    ('167', '509032', '011462', 'ADSS SAD PL (FULL)', '009035', '0', '0', '1', '1657698550', '1657698550'),
    ('168', '509032', '011462', 'ADSS SAD PL (FULL)', '011289', '0', '0', '1', '1657698550', '1657698550'),
    ('169', '509032', '011462', 'ADSS SAD PL (FULL)', '011324', '0', '0', '1', '1657698550', '1657698550'),
    ('170', '509032', '011462', 'ADSS SAD PL (FULL)', '006751', '0', '0', '1', '1657698550', '1657698550'),
    ('171', '509032', '011462', 'ADSS SAD PL (FULL)', '006891', '0', '0', '1', '1657698550', '1657698550'),
    ('172', '509032', '011462', 'ADSS SAD PL (FULL)', '011493', '0', '0', '1', '1657698550', '1657698550'),
    ('173', '509032', '011462', 'ADSS SAD PL (FULL)', '000547', '0', '0', '1', '1657698550', '1657698550'),
    ('174', '509032', '011462', 'ADSS SAD PL (FULL)', '006318', '0', '0', '1', '1657698550', '1657698550'),
    ('175', '509032', '011462', 'ADSS SAD PL (FULL)', '004582', '0', '0', '1', '1657698550', '1657698550'),
    ('176', '509032', '011462', 'ADSS SAD PL (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('177', '509032', '011462', 'ADSS SAD PL (FULL)', '006906', '0', '0', '1', '1657698550', '1657698550'),
    ('178', '509032', '011462', 'ADSS SAD PL (FULL)', '010585', '0', '0', '1', '1657698550', '1657698550'),
    ('179', '509032', '011462', 'ADSS SAD PL (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('180', '509032', '011475', 'ADSS PAS PL (FULL)', '008371', '0', '0', '1', '1657698550', '1657698550'),
    ('181', '509032', '011475', 'ADSS PAS PL (FULL)', '012500', '0', '0', '1', '1657698550', '1657698550'),
    ('182', '509032', '011475', 'ADSS PAS PL (FULL)', '008758', '0', '0', '1', '1657698550', '1657698550'),
    ('183', '509032', '011475', 'ADSS PAS PL (FULL)', '006647', '0', '0', '1', '1657698550', '1657698550'),
    ('184', '509032', '011475', 'ADSS PAS PL (FULL)', '009523', '0', '0', '1', '1657698550', '1657698550'),
    ('185', '509032', '011475', 'ADSS PAS PL (FULL)', '009615', '0', '0', '1', '1657698550', '1657698550'),
    ('186', '509032', '011475', 'ADSS PAS PL (FULL)', '000350', '0', '0', '1', '1657698550', '1657698550'),
    ('187', '509032', '011475', 'ADSS PAS PL (FULL)', '009721', '0', '0', '1', '1657698550', '1657698550'),
    ('188', '509032', '011475', 'ADSS PAS PL (FULL)', '008979', '0', '0', '1', '1657698550', '1657698550'),
    ('189', '509032', '011475', 'ADSS PAS PL (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('190', '509032', '011475', 'ADSS PAS PL (FULL)', '010127', '0', '0', '1', '1657698550', '1657698550'),
    ('191', '509032', '011475', 'ADSS PAS PL (FULL)', '006133', '0', '0', '1', '1657698550', '1657698550'),
    ('192', '509032', '011475', 'ADSS PAS PL (FULL)', '006707', '0', '0', '1', '1657698550', '1657698550'),
    ('193', '509032', '011475', 'ADSS PAS PL (FULL)', '011419', '0', '0', '1', '1657698550', '1657698550'),
    ('194', '509032', '011475', 'ADSS PAS PL (FULL)', '006687', '0', '0', '1', '1657698550', '1657698550'),
    ('195', '509032', '011475', 'ADSS PAS PL (FULL)', '011668', '0', '0', '1', '1657698550', '1657698550'),
    ('196', '509032', '011475', 'ADSS PAS PL (FULL)', '010010', '0', '0', '1', '1657698550', '1657698550'),
    ('197', '509032', '011475', 'ADSS PAS PL (FULL)', '012750', '0', '0', '1', '1657698550', '1657698550'),
    ('198', '509032', '011475', 'ADSS PAS PL (FULL)', '011649', '0', '0', '1', '1657698550', '1657698550'),
    ('199', '509032', '011475', 'ADSS PAS PL (FULL)', '005678', '0', '0', '1', '1657698550', '1657698550'),
    ('200', '509032', '011475', 'ADSS PAS PL (FULL)', '007336', '0', '0', '1', '1657698550', '1657698550'),
    ('201', '509032', '011475', 'ADSS PAS PL (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('202', '509032', '011475', 'ADSS PAS PL (FULL)', '007604', '0', '0', '1', '1657698550', '1657698550'),
    ('203', '509032', '011475', 'ADSS PAS PL (FULL)', '011337', '0', '0', '1', '1657698550', '1657698550'),
    ('204', '509032', '011475', 'ADSS PAS PL (FULL)', '009035', '0', '0', '1', '1657698550', '1657698550'),
    ('205', '509032', '011475', 'ADSS PAS PL (FULL)', '011324', '0', '0', '1', '1657698550', '1657698550'),
    ('206', '509032', '011475', 'ADSS PAS PL (FULL)', '011411', '0', '0', '1', '1657698550', '1657698550'),
    ('207', '509032', '011475', 'ADSS PAS PL (FULL)', '006751', '0', '0', '1', '1657698550', '1657698550'),
    ('208', '509032', '011475', 'ADSS PAS PL (FULL)', '006891', '0', '0', '1', '1657698550', '1657698550'),
    ('209', '509032', '011475', 'ADSS PAS PL (FULL)', '010858', '0', '0', '1', '1657698550', '1657698550'),
    ('210', '509032', '011475', 'ADSS PAS PL (FULL)', '011121', '0', '0', '1', '1657698550', '1657698550'),
    ('211', '509032', '011475', 'ADSS PAS PL (FULL)', '000547', '0', '0', '1', '1657698550', '1657698550'),
    ('212', '509032', '011475', 'ADSS PAS PL (FULL)', '006318', '0', '0', '1', '1657698550', '1657698550'),
    ('213', '509032', '011475', 'ADSS PAS PL (FULL)', '004582', '0', '0', '1', '1657698550', '1657698550'),
    ('214', '509032', '011475', 'ADSS PAS PL (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('215', '509032', '011475', 'ADSS PAS PL (FULL)', '006906', '0', '0', '1', '1657698550', '1657698550'),
    ('216', '509032', '011475', 'ADSS PAS PL (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('217', '509031', '011504', 'ADSS-SAD SL (FULL)', '000350', '0', '0', '1', '1657698550', '1657698550'),
    ('218', '509031', '011504', 'ADSS-SAD SL (FULL)', '009721', '0', '0', '1', '1657698550', '1657698550'),
    ('219', '509031', '011504', 'ADSS-SAD SL (FULL)', '008979', '0', '0', '1', '1657698550', '1657698550'),
    ('220', '509031', '011504', 'ADSS-SAD SL (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('221', '509031', '011504', 'ADSS-SAD SL (FULL)', '010127', '0', '0', '1', '1657698550', '1657698550'),
    ('222', '509031', '011504', 'ADSS-SAD SL (FULL)', '006707', '0', '0', '1', '1657698550', '1657698550'),
    ('223', '509031', '011504', 'ADSS-SAD SL (FULL)', '011419', '0', '0', '1', '1657698550', '1657698550'),
    ('224', '509031', '011504', 'ADSS-SAD SL (FULL)', '006687', '0', '0', '1', '1657698550', '1657698550'),
    ('225', '509031', '011504', 'ADSS-SAD SL (FULL)', '010010', '0', '0', '1', '1657698550', '1657698550'),
    ('226', '509031', '011504', 'ADSS-SAD SL (FULL)', '012750', '0', '0', '1', '1657698550', '1657698550'),
    ('227', '509031', '011504', 'ADSS-SAD SL (FULL)', '011649', '0', '0', '1', '1657698550', '1657698550'),
    ('228', '509031', '011504', 'ADSS-SAD SL (FULL)', '005678', '0', '0', '1', '1657698550', '1657698550'),
    ('229', '509031', '011504', 'ADSS-SAD SL (FULL)', '007336', '0', '0', '1', '1657698550', '1657698550'),
    ('230', '509031', '011504', 'ADSS-SAD SL (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('231', '509031', '011504', 'ADSS-SAD SL (FULL)', '007603', '0', '0', '1', '1657698550', '1657698550'),
    ('232', '509031', '011504', 'ADSS-SAD SL (FULL)', '011337', '0', '0', '1', '1657698550', '1657698550'),
    ('233', '509031', '011504', 'ADSS-SAD SL (FULL)', '009035', '0', '0', '1', '1657698550', '1657698550'),
    ('234', '509031', '011504', 'ADSS-SAD SL (FULL)', '011289', '0', '0', '1', '1657698550', '1657698550'),
    ('235', '509031', '011504', 'ADSS-SAD SL (FULL)', '011324', '0', '0', '1', '1657698550', '1657698550'),
    ('236', '509031', '011504', 'ADSS-SAD SL (FULL)', '006751', '0', '0', '1', '1657698550', '1657698550'),
    ('237', '509031', '011504', 'ADSS-SAD SL (FULL)', '006891', '0', '0', '1', '1657698550', '1657698550'),
    ('238', '509031', '011504', 'ADSS-SAD SL (FULL)', '011493', '0', '0', '1', '1657698550', '1657698550'),
    ('239', '509031', '011504', 'ADSS-SAD SL (FULL)', '000547', '0', '0', '1', '1657698550', '1657698550'),
    ('240', '509031', '011504', 'ADSS-SAD SL (FULL)', '006318', '0', '0', '1', '1657698550', '1657698550'),
    ('241', '509031', '011504', 'ADSS-SAD SL (FULL)', '004582', '0', '0', '1', '1657698550', '1657698550'),
    ('242', '509031', '011504', 'ADSS-SAD SL (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('243', '509031', '011504', 'ADSS-SAD SL (FULL)', '010585', '0', '0', '1', '1657698550', '1657698550'),
    ('244', '509031', '011504', 'ADSS-SAD SL (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('245', '509002', '011555', 'APS CASHLESS ADV (FULL)', '011413', '0', '0', '1', '1657698550', '1657698550'),
    ('246', '509002', '011555', 'APS CASHLESS ADV (FULL)', '011414', '0', '0', '1', '1657698550', '1657698550'),
    ('247', '509002', '011555', 'APS CASHLESS ADV (FULL)', '011415', '0', '0', '1', '1657698550', '1657698550'),
    ('248', '509002', '011555', 'APS CASHLESS ADV (FULL)', '009141', '0', '0', '1', '1657698550', '1657698550'),
    ('249', '509002', '011555', 'APS CASHLESS ADV (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('250', '509002', '011555', 'APS CASHLESS ADV (FULL)', '006133', '0', '0', '1', '1657698550', '1657698550'),
    ('251', '509002', '011555', 'APS CASHLESS ADV (FULL)', '006707', '0', '0', '1', '1657698550', '1657698550'),
    ('252', '509002', '011555', 'APS CASHLESS ADV (FULL)', '006687', '0', '0', '1', '1657698550', '1657698550'),
    ('253', '509002', '011555', 'APS CASHLESS ADV (FULL)', '011668', '0', '0', '1', '1657698550', '1657698550'),
    ('254', '509002', '011555', 'APS CASHLESS ADV (FULL)', '011552', '0', '0', '1', '1657698550', '1657698550'),
    ('255', '509002', '011555', 'APS CASHLESS ADV (FULL)', '010010', '0', '0', '1', '1657698550', '1657698550'),
    ('256', '509002', '011555', 'APS CASHLESS ADV (FULL)', '012750', '0', '0', '1', '1657698550', '1657698550'),
    ('257', '509002', '011555', 'APS CASHLESS ADV (FULL)', '011649', '0', '0', '1', '1657698550', '1657698550'),
    ('258', '509002', '011555', 'APS CASHLESS ADV (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('259', '509002', '011555', 'APS CASHLESS ADV (FULL)', '006518', '0', '0', '1', '1657698550', '1657698550'),
    ('260', '509002', '011555', 'APS CASHLESS ADV (FULL)', '000547', '0', '0', '1', '1657698550', '1657698550'),
    ('261', '509002', '011555', 'APS CASHLESS ADV (FULL)', '009557', '0', '0', '1', '1657698550', '1657698550'),
    ('262', '509002', '011555', 'APS CASHLESS ADV (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('263', '509008', '011590', 'APS COMPACT NL (FULL)', '010431', '0', '0', '1', '1657698550', '1657698550'),
    ('264', '509008', '011590', 'APS COMPACT NL (FULL)', '010684', '0', '0', '1', '1657698550', '1657698550'),
    ('265', '509008', '011590', 'APS COMPACT NL (FULL)', '011540', '0', '0', '1', '1657698550', '1657698550'),
    ('266', '509008', '011590', 'APS COMPACT NL (FULL)', '011541', '0', '0', '1', '1657698550', '1657698550'),
    ('267', '509008', '011590', 'APS COMPACT NL (FULL)', '011544', '0', '0', '1', '1657698550', '1657698550'),
    ('268', '509008', '011590', 'APS COMPACT NL (FULL)', '011547', '0', '0', '1', '1657698550', '1657698550'),
    ('269', '509008', '011590', 'APS COMPACT NL (FULL)', '011553', '0', '0', '1', '1657698550', '1657698550'),
    ('270', '509008', '011590', 'APS COMPACT NL (FULL)', '011568', '0', '0', '1', '1657698550', '1657698550'),
    ('271', '509008', '011590', 'APS COMPACT NL (FULL)', '012458', '0', '0', '1', '1657698550', '1657698550'),
    ('272', '509008', '011590', 'APS COMPACT NL (FULL)', '013016', '0', '0', '1', '1657698550', '1657698550'),
    ('273', '509008', '011590', 'APS COMPACT NL (FULL)', '008758', '0', '0', '1', '1657698550', '1657698550'),
    ('274', '509008', '011590', 'APS COMPACT NL (FULL)', '012893', '0', '0', '1', '1657698550', '1657698550'),
    ('275', '509008', '011590', 'APS COMPACT NL (FULL)', '009523', '0', '0', '1', '1657698550', '1657698550'),
    ('276', '509008', '011590', 'APS COMPACT NL (FULL)', '009615', '0', '0', '1', '1657698550', '1657698550'),
    ('277', '509008', '011590', 'APS COMPACT NL (FULL)', '011413', '0', '0', '1', '1657698550', '1657698550'),
    ('278', '509008', '011590', 'APS COMPACT NL (FULL)', '011414', '0', '0', '1', '1657698550', '1657698550'),
    ('279', '509008', '011590', 'APS COMPACT NL (FULL)', '011415', '0', '0', '1', '1657698550', '1657698550'),
    ('280', '509008', '011590', 'APS COMPACT NL (FULL)', '009721', '0', '0', '1', '1657698550', '1657698550'),
    ('281', '509008', '011590', 'APS COMPACT NL (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('282', '509008', '011590', 'APS COMPACT NL (FULL)', '006133', '0', '0', '1', '1657698550', '1657698550'),
    ('283', '509008', '011590', 'APS COMPACT NL (FULL)', '011668', '0', '0', '1', '1657698550', '1657698550'),
    ('284', '509008', '011590', 'APS COMPACT NL (FULL)', '011552', '0', '0', '1', '1657698550', '1657698550'),
    ('285', '509008', '011590', 'APS COMPACT NL (FULL)', '010010', '0', '0', '1', '1657698550', '1657698550'),
    ('286', '509008', '011590', 'APS COMPACT NL (FULL)', '011188', '0', '0', '1', '1657698550', '1657698550'),
    ('287', '509008', '011590', 'APS COMPACT NL (FULL)', '009899', '0', '0', '1', '1657698550', '1657698550'),
    ('288', '509008', '011590', 'APS COMPACT NL (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('289', '509008', '011590', 'APS COMPACT NL (FULL)', '007602', '0', '0', '1', '1657698550', '1657698550'),
    ('290', '509008', '011590', 'APS COMPACT NL (FULL)', '005817', '0', '0', '1', '1657698550', '1657698550'),
    ('291', '509008', '011590', 'APS COMPACT NL (FULL)', '000040', '0', '0', '1', '1657698550', '1657698550'),
    ('292', '509008', '011590', 'APS COMPACT NL (FULL)', '011289', '0', '0', '1', '1657698550', '1657698550'),
    ('293', '509008', '011590', 'APS COMPACT NL (FULL)', '011411', '0', '0', '1', '1657698550', '1657698550'),
    ('294', '509008', '011590', 'APS COMPACT NL (FULL)', '000547', '0', '0', '1', '1657698550', '1657698550'),
    ('295', '509008', '011590', 'APS COMPACT NL (FULL)', '004582', '0', '0', '1', '1657698550', '1657698550'),
    ('296', '509008', '011590', 'APS COMPACT NL (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('297', '509008', '011590', 'APS COMPACT NL (FULL)', '005714', '0', '0', '1', '1657698550', '1657698550'),
    ('298', '509008', '011590', 'APS COMPACT NL (FULL)', '010450', '0', '0', '1', '1657698550', '1657698550'),
    ('299', '509008', '011590', 'APS COMPACT NL (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('300', '509016', '011690', 'OPT STD-C (FULL)', '000013', '0', '0', '1', '1657698550', '1657698550'),
    ('301', '509016', '011690', 'OPT STD-C (FULL)', '000291', '0', '0', '1', '1657698550', '1657698550'),
    ('302', '509016', '011690', 'OPT STD-C (FULL)', '006148', '0', '0', '1', '1657698550', '1657698550'),
    ('303', '509016', '011690', 'OPT STD-C (FULL)', '010675', '0', '0', '1', '1657698550', '1657698550'),
    ('304', '509016', '011690', 'OPT STD-C (FULL)', '010676', '0', '0', '1', '1657698550', '1657698550'),
    ('305', '509016', '011690', 'OPT STD-C (FULL)', '010678', '0', '0', '1', '1657698550', '1657698550'),
    ('306', '509016', '011690', 'OPT STD-C (FULL)', '012901', '0', '0', '1', '1657698550', '1657698550'),
    ('307', '509016', '011690', 'OPT STD-C (FULL)', '012902', '0', '0', '1', '1657698550', '1657698550'),
    ('308', '509016', '011690', 'OPT STD-C (FULL)', '011413', '0', '0', '1', '1657698550', '1657698550'),
    ('309', '509016', '011690', 'OPT STD-C (FULL)', '011414', '0', '0', '1', '1657698550', '1657698550'),
    ('310', '509016', '011690', 'OPT STD-C (FULL)', '011415', '0', '0', '1', '1657698550', '1657698550'),
    ('311', '509016', '011690', 'OPT STD-C (FULL)', '009721', '0', '0', '1', '1657698550', '1657698550'),
    ('312', '509016', '011690', 'OPT STD-C (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('313', '509016', '011690', 'OPT STD-C (FULL)', '006211', '0', '0', '1', '1657698550', '1657698550'),
    ('314', '509016', '011690', 'OPT STD-C (FULL)', '006228', '0', '0', '1', '1657698550', '1657698550'),
    ('315', '509016', '011690', 'OPT STD-C (FULL)', '008922', '0', '0', '1', '1657698550', '1657698550'),
    ('316', '509016', '011690', 'OPT STD-C (FULL)', '009601', '0', '0', '1', '1657698550', '1657698550'),
    ('317', '509016', '011690', 'OPT STD-C (FULL)', '012636', '0', '0', '1', '1657698550', '1657698550'),
    ('318', '509016', '011690', 'OPT STD-C (FULL)', '009899', '0', '0', '1', '1657698550', '1657698550'),
    ('319', '509016', '011690', 'OPT STD-C (FULL)', '012936', '0', '0', '1', '1657698550', '1657698550'),
    ('320', '509016', '011690', 'OPT STD-C (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('321', '509016', '011690', 'OPT STD-C (FULL)', '007601', '0', '0', '1', '1657698550', '1657698550'),
    ('322', '509016', '011690', 'OPT STD-C (FULL)', '003037', '0', '0', '1', '1657698550', '1657698550'),
    ('323', '509016', '011690', 'OPT STD-C (FULL)', '009005', '0', '0', '1', '1657698550', '1657698550'),
    ('324', '509016', '011690', 'OPT STD-C (FULL)', '009035', '0', '0', '1', '1657698550', '1657698550'),
    ('325', '509016', '011690', 'OPT STD-C (FULL)', '006318', '0', '0', '1', '1657698550', '1657698550'),
    ('326', '509016', '011690', 'OPT STD-C (FULL)', '008744', '0', '0', '1', '1657698550', '1657698550'),
    ('327', '509016', '011690', 'OPT STD-C (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('328', '509016', '011690', 'OPT STD-C (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('329', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '011413', '0', '0', '1', '1657698550', '1657698550'),
    ('330', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '011414', '0', '0', '1', '1657698550', '1657698550'),
    ('331', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '011415', '0', '0', '1', '1657698550', '1657698550'),
    ('332', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '009721', '0', '0', '1', '1657698550', '1657698550'),
    ('333', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('334', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '006211', '0', '0', '1', '1657698550', '1657698550'),
    ('335', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '006228', '0', '0', '1', '1657698550', '1657698550'),
    ('336', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '008922', '0', '0', '1', '1657698550', '1657698550'),
    ('337', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '009601', '0', '0', '1', '1657698550', '1657698550'),
    ('338', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '012636', '0', '0', '1', '1657698550', '1657698550'),
    ('339', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '009899', '0', '0', '1', '1657698550', '1657698550'),
    ('340', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '012936', '0', '0', '1', '1657698550', '1657698550'),
    ('341', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('342', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '007601', '0', '0', '1', '1657698550', '1657698550'),
    ('343', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '009005', '0', '0', '1', '1657698550', '1657698550'),
    ('344', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '009035', '0', '0', '1', '1657698550', '1657698550'),
    ('345', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '009112', '0', '0', '1', '1657698550', '1657698550'),
    ('346', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '006318', '0', '0', '1', '1657698550', '1657698550'),
    ('347', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '008744', '0', '0', '1', '1657698550', '1657698550'),
    ('348', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('349', '509016', '011697', 'OPT STD-CASHLESS (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('350', '509018', '012468', 'OPT ONE (FULL)', '011413', '0', '0', '1', '1657698550', '1657698550'),
    ('351', '509018', '012468', 'OPT ONE (FULL)', '011414', '0', '0', '1', '1657698550', '1657698550'),
    ('352', '509018', '012468', 'OPT ONE (FULL)', '011415', '0', '0', '1', '1657698550', '1657698550'),
    ('353', '509018', '012468', 'OPT ONE (FULL)', '009141', '0', '0', '1', '1657698550', '1657698550'),
    ('354', '509018', '012468', 'OPT ONE (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('355', '509018', '012468', 'OPT ONE (FULL)', '006211', '0', '0', '1', '1657698550', '1657698550'),
    ('356', '509018', '012468', 'OPT ONE (FULL)', '006228', '0', '0', '1', '1657698550', '1657698550'),
    ('357', '509018', '012468', 'OPT ONE (FULL)', '008922', '0', '0', '1', '1657698550', '1657698550'),
    ('358', '509018', '012468', 'OPT ONE (FULL)', '009601', '0', '0', '1', '1657698550', '1657698550'),
    ('359', '509018', '012468', 'OPT ONE (FULL)', '012636', '0', '0', '1', '1657698550', '1657698550'),
    ('360', '509018', '012468', 'OPT ONE (FULL)', '009899', '0', '0', '1', '1657698550', '1657698550'),
    ('361', '509018', '012468', 'OPT ONE (FULL)', '012936', '0', '0', '1', '1657698550', '1657698550'),
    ('362', '509018', '012468', 'OPT ONE (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('363', '509018', '012468', 'OPT ONE (FULL)', '006518', '0', '0', '1', '1657698550', '1657698550'),
    ('364', '509018', '012468', 'OPT ONE (FULL)', '009005', '0', '0', '1', '1657698550', '1657698550'),
    ('365', '509018', '012468', 'OPT ONE (FULL)', '008744', '0', '0', '1', '1657698550', '1657698550'),
    ('366', '509018', '012468', 'OPT ONE (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('367', '509003', '012473', 'APS CASHLESS TTW (FULL)', '011413', '0', '0', '1', '1657698550', '1657698550'),
    ('368', '509003', '012473', 'APS CASHLESS TTW (FULL)', '011414', '0', '0', '1', '1657698550', '1657698550'),
    ('369', '509003', '012473', 'APS CASHLESS TTW (FULL)', '011415', '0', '0', '1', '1657698550', '1657698550'),
    ('370', '509003', '012473', 'APS CASHLESS TTW (FULL)', '009721', '0', '0', '1', '1657698550', '1657698550'),
    ('371', '509003', '012473', 'APS CASHLESS TTW (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('372', '509003', '012473', 'APS CASHLESS TTW (FULL)', '006133', '0', '0', '1', '1657698550', '1657698550'),
    ('373', '509003', '012473', 'APS CASHLESS TTW (FULL)', '011668', '0', '0', '1', '1657698550', '1657698550'),
    ('374', '509003', '012473', 'APS CASHLESS TTW (FULL)', '008806', '0', '0', '1', '1657698550', '1657698550'),
    ('375', '509003', '012473', 'APS CASHLESS TTW (FULL)', '008924', '0', '0', '1', '1657698550', '1657698550'),
    ('376', '509003', '012473', 'APS CASHLESS TTW (FULL)', '012750', '0', '0', '1', '1657698550', '1657698550'),
    ('377', '509003', '012473', 'APS CASHLESS TTW (FULL)', '011649', '0', '0', '1', '1657698550', '1657698550'),
    ('378', '509003', '012473', 'APS CASHLESS TTW (FULL)', '012450', '0', '0', '1', '1657698550', '1657698550'),
    ('379', '509003', '012473', 'APS CASHLESS TTW (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('380', '509003', '012473', 'APS CASHLESS TTW (FULL)', '007601', '0', '0', '1', '1657698550', '1657698550'),
    ('381', '509003', '012473', 'APS CASHLESS TTW (FULL)', '005817', '0', '0', '1', '1657698550', '1657698550'),
    ('382', '509003', '012473', 'APS CASHLESS TTW (FULL)', '007141', '0', '0', '1', '1657698550', '1657698550'),
    ('383', '509003', '012473', 'APS CASHLESS TTW (FULL)', '009112', '0', '0', '1', '1657698550', '1657698550'),
    ('384', '509003', '012473', 'APS CASHLESS TTW (FULL)', '011290', '0', '0', '1', '1657698550', '1657698550'),
    ('385', '509003', '012473', 'APS CASHLESS TTW (FULL)', '000547', '0', '0', '1', '1657698550', '1657698550'),
    ('386', '509003', '012473', 'APS CASHLESS TTW (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('387', '509003', '012473', 'APS CASHLESS TTW (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('388', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '011413', '0', '0', '1', '1657698550', '1657698550'),
    ('389', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '011414', '0', '0', '1', '1657698550', '1657698550'),
    ('390', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '011415', '0', '0', '1', '1657698550', '1657698550'),
    ('391', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '009141', '0', '0', '1', '1657698550', '1657698550'),
    ('392', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('393', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '006133', '0', '0', '1', '1657698550', '1657698550'),
    ('394', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '006707', '0', '0', '1', '1657698550', '1657698550'),
    ('395', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '006687', '0', '0', '1', '1657698550', '1657698550'),
    ('396', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '011668', '0', '0', '1', '1657698550', '1657698550'),
    ('397', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '011552', '0', '0', '1', '1657698550', '1657698550'),
    ('398', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '010010', '0', '0', '1', '1657698550', '1657698550'),
    ('399', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '012750', '0', '0', '1', '1657698550', '1657698550'),
    ('400', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '011649', '0', '0', '1', '1657698550', '1657698550'),
    ('401', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '007391', '0', '0', '1', '1657698550', '1657698550'),
    ('402', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '006518', '0', '0', '1', '1657698550', '1657698550'),
    ('403', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '010529', '0', '0', '1', '1657698550', '1657698550'),
    ('404', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '000547', '0', '0', '1', '1657698550', '1657698550'),
    ('405', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '009557', '0', '0', '1', '1657698550', '1657698550'),
    ('406', '509006', '012481', 'APS CASHLESS PLUS (FULL)', '009634', '0', '0', '1', '1657698550', '1657698550'),
    ('407', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '010243', '0', '0', '1', '1657698550', '1657698550'),
    ('408', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '010286', '0', '0', '1', '1657698550', '1657698550'),
    ('409', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '011445', '0', '0', '1', '1657698550', '1657698550'),
    ('410', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '011634', '0', '0', '1', '1657698550', '1657698550'),
    ('411', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '011641', '0', '0', '1', '1657698550', '1657698550'),
    ('412', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '011642', '0', '0', '1', '1657698550', '1657698550'),
    ('413', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '011644', '0', '0', '1', '1657698550', '1657698550'),
    ('414', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '009614', '0', '0', '1', '1657698550', '1657698550'),
    ('415', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '009523', '0', '0', '1', '1657698550', '1657698550'),
    ('416', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '009615', '0', '0', '1', '1657698550', '1657698550'),
    ('417', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('418', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '006133', '0', '0', '1', '1657698550', '1657698550'),
    ('419', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '011668', '0', '0', '1', '1657698550', '1657698550'),
    ('420', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '009802', '0', '0', '1', '1657698550', '1657698550'),
    ('421', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '012750', '0', '0', '1', '1657698550', '1657698550'),
    ('422', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '011649', '0', '0', '1', '1657698550', '1657698550'),
    ('423', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '012489', '0', '0', '1', '1657698550', '1657698550'),
    ('424', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '011289', '0', '0', '1', '1657698550', '1657698550'),
    ('425', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '011290', '0', '0', '1', '1657698550', '1657698550'),
    ('426', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '000547', '0', '0', '1', '1657698550', '1657698550'),
    ('427', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '005700', '0', '0', '1', '1657698550', '1657698550'),
    ('428', '509046', '012668', 'CASH SMART PLUS-S (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550'),
    ('429', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '011473', '0', '0', '1', '1657698550', '1657698550'),
    ('430', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '010115', '0', '0', '1', '1657698550', '1657698550'),
    ('431', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '009614', '0', '0', '1', '1657698550', '1657698550'),
    ('432', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '009523', '0', '0', '1', '1657698550', '1657698550'),
    ('433', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '009615', '0', '0', '1', '1657698550', '1657698550'),
    ('434', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '008565', '0', '0', '1', '1657698550', '1657698550'),
    ('435', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '006133', '0', '0', '1', '1657698550', '1657698550'),
    ('436', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '011668', '0', '0', '1', '1657698550', '1657698550'),
    ('437', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '009802', '0', '0', '1', '1657698550', '1657698550'),
    ('438', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '012750', '0', '0', '1', '1657698550', '1657698550'),
    ('439', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '011649', '0', '0', '1', '1657698550', '1657698550'),
    ('440', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '012489', '0', '0', '1', '1657698550', '1657698550'),
    ('441', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '011289', '0', '0', '1', '1657698550', '1657698550'),
    ('442', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '011290', '0', '0', '1', '1657698550', '1657698550'),
    ('443', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '000547', '0', '0', '1', '1657698550', '1657698550'),
    ('444', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '005700', '0', '0', '1', '1657698550', '1657698550'),
    ('445', '509046', '012886', 'CASH SMART PLUS-JU (FULL)', '001536', '0', '0', '1', '1657698550', '1657698550');

	 DBCC CHECKIDENT ([tblCommonMachineModelPeripherals], RESEED, 0)
	SET IDENTITY_INSERT dbo.tblCommonMachineModels ON; 
	--SET IDENTITY_INSERT dbo.[tblCommonMachineModelPeripherals] ON;
	
	set @id =1
	select @count=count(*) from @tableCommonMachineModels
	while @id<=@count
	begin
		select @code=Code,@FamilyCode=FamilyCode, @PeripheralCode=PeripheralCode, @MachineFamilyId=MachineFamilyId,@PeripheralId=PeripheralId, @Description=name  from @tableCommonMachineModels where id=@id
		
		select @MachineFamilyId=[Id] from @tableCommonMachineFamilies where code=@FamilyCode
		select @PeripheralId=[Id] from @tableCommonPeripherals where code=@PeripheralCode
		update @tableCommonMachineModels set [MachineFamilyId]=@MachineFamilyId, PeripheralId=@PeripheralId
		
		select @c=count(*) from tblCommonMachineModels where code=@code
		if(@c=0)
		begin
			insert into tblCommonMachineModels ([Id],[Name],[Code],[MachineFamilyId],[IsActive],[CreatedAt],[UpdatedAt]) select [Id],[Name],[Code],[MachineFamilyId],[IsActive],[CreatedAt],[UpdatedAt] from @tableCommonMachineModels where id=@id
			set @id2=@id
			--insert into [CommonFoundation].[dbo].[tblCommonLocalizations] ([English],[Greek],[Spanish],[IsActive],[CreatedAt],[UpdatedAt],[IsConfigurationalData],[Key],[ScreenId]) values(@Description,@Description,@Description,1,'1657710979','1657710979',1,convert(nvarchar(20), @id)+'_26',26)
		   -- update tblCommonMachineModels set Name=convert(nvarchar(20), @id)+'_26' where id=@id
		end
		
		insert into [tblCommonMachineModelPeripherals]([MachineModelId],[PeripheralId],[IsActive],[CreatedAt],[UpdatedAt]) values (@id2,@PeripheralId,1,'1657698550','1657698550') 
		set @id=@id+1
	end

	select @maxid=max(Id)+1 from @tableCommonMachineModels
    DBCC CHECKIDENT (tblCommonMachineModels, RESEED, @maxid)

	SET IDENTITY_INSERT dbo.tblCommonMachineModels OFF; 

	
/**************************************************************
				 GlobalCategories
**************************************************************/


use [TotalCare]
DECLARE @tableTCGlobalCategories TABLE (
    [Id] [int] ,
	[Description] [nvarchar](150) NULL,
	[ParentId] [int] NULL,
	[IsActive] [bit] NULL,
	[CreatedAt] [bigint] NOT NULL,
	[UpdatedAt] [bigint] NOT NULL,
	[SequenceId] [int] NULL)

INSERT INTO @tableTCGlobalCategories (Id,Description,ParentId,IsActive,CreatedAt,UpdatedAt,SequenceId)
VALUES
    ('1', 'Hardware', NULL, '1', '1649949289', '1649949289', '1'),
    ('2', 'Ticket Printer', '1', '1', '1649949289', '1649949289', '2'),
    ('3', 'Banknote Acceptor', '1', '1', '1649949289', '1649949289', '3'),
    ('4', 'Banknote Dispenser', '1', '1', '1649949289', '1649949289', '4'),
    ('5', 'Sensor', '1', '1', '1649949289', '1649949289', '5'),
    ('6', 'Coin Dispenser', '1', '1', '1649949289', '1649949289', '6'),
    ('7', 'Log Printer', '1', '1', '1649949289', '1649949289', '7'),
    ('8', 'Receipt Printer', '1', '1', '1649949289', '1649949289', '8'),
    ('9', 'UPS', '1', '1', '1649949289', '1649949289', '9'),
    ('10', 'EMV Payment Terminal', '1', '1', '1649949289', '1649949289', '10'),
    ('11', 'Passbook Printer', '1', '1', '1649949289', '1649949289', '11'),
    ('12', 'Card Reader', '1', '1', '1649949289', '1649949289', '12'),
    ('13', 'OCR Reader', '1', '1', '1649949289', '1649949289', '13'),
    ('14', 'Coin Acceptor', '1', '1', '1649949289', '1649949289', '14'),
    ('15', 'Document Scanner', '1', '1', '1649949289', '1649949289', '15'),
    ('16', 'Document Escrow', '1', '1', '1649949289', '1649949289', '16'),
    ('17', 'Document Printer', '1', '1', '1649949289', '1649949289', '17'),
    ('18', 'Document Tray', '1', '1', '1649949289', '1649949289', '18'),
    ('19', 'Barcode', '1', '1', '1649949289', '1649949289', '19'),
    ('20', 'Camera', '1', '1', '1649949289', '1649949289', '20'),
    ('21', 'RFID', '1', '1', '1649949289', '1649949289', '21'),
    ('22', 'Signature Pad', '1', '1', '1649949289', '1649949289', '22'),
    ('23', 'Software',NULL , '1', '1649949289', '1649949289', '23'),
    ('24', 'Application', '23', '1', '1649949289', '1649949289', '24'),
    ('25', 'ECB6', '23', '1', '1649949289', '1649949289', '25'),
    ('26', 'Credit Cards', '23', '1', '1649949289', '1649949289', '26'),
    ('27', 'Transactions', '23', '1', '1649949289', '1649949289', '27'),
    ('28', 'Unixfor Manager', '23', '1', '1649949289', '1649949289', '28'),
    ('29', 'Infrastructure', '23', '1', '1649949289', '1649949289', '29'),
    ('30', 'Network',NULL , '1', '1649949289', '1649949289', '30'),
    ('31', 'External Systems', '30', '1', '1649949289', '1649949289', '31'),
    ('32', 'Petrol Management System', '30', '1', '1649949289', '1649949289', '32'),
    ('33', 'Forcourt Controller', '30', '1', '1649949289', '1649949289', '33');

SET IDENTITY_INSERT dbo.[tblTCGlobalCategories] ON; 

insert into [tblTCGlobalCategories](Id,[Description],[ParentId],IsActive,CreatedAt,UpdatedAt,[SequenceId]) select * from @tableTCGlobalCategories
set @id =1
select @count=count(*) from tblTCGlobalCategories
while @id<=@count
begin
		select @Description=Description from tblTCGlobalCategories where id=@id
		insert into [CommonFoundation].[dbo].[tblCommonLocalizations] ([English],[Greek],[Spanish],[IsActive],[CreatedAt],[UpdatedAt],[IsConfigurationalData],[Key],[ScreenId]) values(@Description,@Description,@Description,1,'1657710979','1657710979',1,convert(nvarchar(20), @id)+'_26',26)
		--update tblTCGlobalCategories set Description=convert(nvarchar(20), @id)+'_26' where id=@id
		set @id=@id+1
end

select @maxid=max(Id)+1 from @tableTCGlobalCategories
DBCC CHECKIDENT ([tblTCGlobalCategories], RESEED, @maxid)

SET IDENTITY_INSERT dbo.[tblTCGlobalCategories] OFF; 


/************************************************************** VERSION 2 *********************************************************************/

/**************************************************************
				 Message Catalogues
**************************************************************/
use [TotalCare]
SET IDENTITY_INSERT dbo.[tblTCMessageCatalogues] ON; 

INSERT INTO [tblTCMessageCatalogues] ([Id],[Name],[Description],[IsActive],[CreatedAt],[UpdatedAt]) values (1,'Unixfor v.2 ','Unixfor Catalogue v.2',1,0,0);

select @maxid=max(Id)+1 from [tblTCMessageCatalogues]
DBCC CHECKIDENT ([tblTCMessageCatalogues], RESEED, @maxid)
SET IDENTITY_INSERT dbo.[tblTCMessageCatalogues] OFF; 

/**************************************************************
				 Global Messages
**************************************************************/


use [TotalCare]
DECLARE @tableTCGlobalMessages TABLE (
    [Id] [int] ,
	 GlobalCode [nvarchar](150) NOT NULL,
	[Description] [nvarchar](150) NULL,
	GlobalCategoryId int null,
	GlobalCategory [nvarchar](150) NULL,
	Severity [nvarchar](150) NULL,
	SeverityId int null,
	ColourId int null,
	[Source] [nvarchar](150) NULL,
	SourceId int null,
	DowntimeCategoryGlobalMessagesEntityId int null,
	DowntimeCategorySetupId int null,
	[IsActive] [bit] NULL,
	[CreatedAt] [bigint]  NULL,
	[UpdatedAt] [bigint]  NULL)


INSERT INTO @tableTCGlobalMessages (Id,GlobalCategory,GlobalCode,Description,Severity,Source)
VALUES
    ('1', 'Application', '001', 'System OK', 'INFO', 'Application'),
    ('2', 'Application', '30', 'Operator Balanced the Account', 'INFO', 'Application'),
    ('3', 'Application', '33', 'Application shutdown due to power failure', 'ERROR', 'Application'),
    ('4', 'Application', '34', 'Out of Order by the User', 'ERROR', 'Application'),
    ('5', 'Application', '35', 'Out Of Service OFFLINE', 'ERROR', 'Application'),
    ('6', 'Application', '36', 'In Service ONLINE', 'INFO', 'Application'),
    ('7', 'Application', '37', 'Host Down', 'ERROR', 'Application'),
    ('8', 'Application', 'AP0000OK', 'Application OK', 'INFO', 'Application'),
    ('9', 'Application', 'AP000100', 'Application has started', 'INFO', 'Application'),
    ('10', 'Application', 'AP000101', 'Application was shutdown', 'ERROR', 'Application'),
    ('11', 'Application', 'AP000102', 'Operator has logged in', 'INFO', 'Application'),
    ('12', 'Application', 'AP000103', 'Session Marked as Suspect', 'INFO', 'Application'),
    ('13', 'Application', 'AP000104', 'Login Failed', 'ERROR', 'Application'),
    ('14', 'Application', 'AP000105', 'General Info message', 'INFO', 'Application'),
    ('15', 'Application', 'AP000106', 'Amount Due', 'INFO', 'Application'),
    ('16', 'Application', 'AP000107', 'Failure to process transaction', 'INFO', 'Application'),
    ('17', 'Application', 'AP000178', 'Application has not been started', 'ERROR', 'Application'),
    ('18', 'Application', 'AP000199', 'General application error', 'ERROR', 'Application'),
    ('19', 'Application', 'AP000200', 'General application message', 'INFO', 'Application'),
    ('20', 'Application', 'AP000201', 'General application s/w error', 'ERROR', 'Application'),
    ('21', 'Application', 'AP000202', 'Failed to credit player account', 'ERROR', 'Application'),
    ('22', 'Application', 'AP000203', 'Failed to print issued moneysafe voucher', 'ERROR', 'Application'),
    ('23', 'Application', 'AP000204', 'MoneySafe voucher request failed', 'ERROR', 'Application'),
    ('24', 'Application', 'AP000205', 'Failed to transfer amount to player', 'ERROR', 'Application'),
    ('25', 'Application', 'AP000206', 'Player balance is zero', 'ERROR', 'Application'),
    ('26', 'Application', 'AP000207', 'Player balance is below the minimum cashout amount', 'ERROR', 'Application'),
    ('27', 'Application', 'AP000208', 'Player balance info', 'INFO', 'Application'),
    ('28', 'Application', 'AP000209', 'Failed to get player balance from provider', 'ERROR', 'Application'),
    ('29', 'Application', 'AP000210', 'The specific notes are more than the configured count', 'ERROR', 'Application'),
    ('30', 'Application', 'AP000211', 'The total amount in the machine is more than the configured upper limit', 'ERROR', 'Application'),
    ('31', 'Application', 'AP000212', 'Not enough change to cashout', 'INFO', 'Application'),
    ('32', 'Application', 'AP000213', 'Device failure message', 'ERROR', 'Application'),
    ('33', 'Application', 'AP000214', 'Transaction Server Communication Error', 'INFO', 'Application'),
    ('34', 'Application', 'AP000215', 'Failed to print customer receipt', 'INFO', 'Application'),
    ('35', 'Application', 'AP000216', 'Robbery in progress', 'INFO', 'Application'),
    ('36', 'Application', 'AP000217', 'Kiosk Out Of Order', 'ERROR', 'Application'),
    ('37', 'Application', 'AP000218', 'Kiosk In Order', 'INFO', 'Application'),
    ('38', 'Application', 'AP000219', 'Remote Out Of Order', 'ERROR', 'Application'),
    ('39', 'Application', 'AP000220', 'POS Init transaction failed', 'INFO', 'Application'),
    ('40', 'Application', 'AP000221', 'Card transaction preautorization success', 'INFO', 'Application'),
    ('41', 'Application', 'AP000222', 'Card transaction preautorization failed', 'INFO', 'Application'),
    ('42', 'Application', 'AP000223', 'Document Retracted', 'INFO', 'Application'),
    ('43', 'Application', 'AP000224', 'Operator Balanced the Account', 'INFO', 'Application'),
    ('44', 'Application', 'AP000225', 'Application shutdown due to power failure', 'ERROR', 'Application'),
    ('45', 'Application', 'AP000226', 'Online', 'INFO', 'Application'),
    ('46', 'Application', 'AP000227', 'Kiosk out of order by the user ', 'ERROR', 'Application'),
    ('47', 'Application', 'AP000228', 'Transaction Host Communication Error ', 'ERROR', 'Application'),
    ('48', 'Application', 'AP000229', 'Transaction Host Communication Re-Established ', 'INFO', 'Application'),
    ('49', 'Application', 'AP000230', 'Card Transaction Info', 'INFO', 'Application'),
    ('50', 'Application', 'AP0ALLOK', 'AP0ALLOK', 'INFO', 'Application'),
    ('51', 'Application', 'APP1000', 'User Process Cancelled', 'INFO', 'Application'),
    ('52', 'Application', 'APP1001', 'Transaction was Canceled With Error', 'INFO', 'Application'),
    ('53', 'Application', 'APP1002', 'User Opens Administrator Screen', 'ERROR', 'Application'),
    ('54', 'Application', 'APP1003', 'User Closes Administrator Screen', 'INFO', 'Application'),
    ('55', 'Application', 'APP1004', 'Failed to Send Mail', 'INFO', 'Application'),
    ('56', 'Application', 'APP1005', 'Document Limit Reached', 'INFO', 'Application'),
    ('57', 'ECB6', '27', 'Transaction information for Supspect or Counterfeit banknote', 'INFO', 'Application'),
    ('58', 'ECB6', 'ECB6CNT', 'ECB6 Counterfeit Banknote', 'ERROR', 'Application'),
    ('59', 'ECB6', 'ECB6SUSPACC', 'ECB6 Suspect banknote Accounted', 'INFO', 'Application'),
    ('60', 'ECB6', 'ECB6SUSPNA', 'ECB6 Suspect banknote NOT accounted', 'INFO', 'Application'),
    ('61', 'Forecourt controller', 'SM0000', 'Connection with FCC Console has been established', 'INFO', 'Application'),
    ('62', 'Forecourt controller', 'SM0001', 'Connection with FCC Console has failed', 'ERROR', 'Application'),
    ('63', 'Forecourt controller', 'SM0128', 'Pump is busy', 'INFO', 'Application'),
    ('64', 'Forecourt controller', 'SM0129', 'Cancelation timeout', 'INFO', 'Application'),
    ('65', 'Forecourt controller', 'SM0130', 'Termination timeout', 'INFO', 'Application'),
    ('66', 'Forecourt controller', 'SM0131', 'Volume overflow', 'INFO', 'Application'),
    ('67', 'Forecourt controller', 'SM0528', 'Pump is occupied', 'INFO', 'Application'),
    ('68', 'Forecourt controller', 'SM0529', 'The fuelling cancellation period has expired', 'INFO', 'Application'),
    ('69', 'Forecourt controller', 'SM0530', 'Fuelling completed', 'INFO', 'Application'),
    ('70', 'Forecourt controller', 'SM0531', 'FCC supplies more than requested', 'INFO', 'Application'),
    ('71', 'Forecourt controller', 'SM0532', 'PMS is not responding', 'ERROR', 'Application'),
    ('72', 'Petrol Management', 'PM0000', 'Connection with PMS has been established', 'INFO', 'Application'),
    ('73', 'Petrol Management', 'PM0001', 'Connection with PMS has failed', 'ERROR', 'Application'),
    ('74', 'Petrol Management', 'PM0132', 'PMS busy', 'INFO', 'Application'),
    ('75', 'Transactions', 'TR0000', 'Petrol Transaction Information', 'INFO', 'Application'),
    ('76', 'Transactions', 'TR0100', 'Document Submitted', 'INFO', 'Application'),
    ('77', 'Transactions', 'TR0101', 'User Cancels Document Deposit', 'INFO', 'Application'),
    ('78', 'Transactions', 'TR0102', 'Receipt Not Issued', 'INFO', 'Application'),
    ('79', 'Transactions', 'TR0200', 'Cachier is Closed', 'INFO', 'Application'),
    ('80', 'Unixfor Manager', '300', 'Windows Shell Enabled.', 'INFO', 'Application'),
    ('81', 'Application', 'APTC0000', 'Remote Command', 'INFO', 'Application'),
    ('82', 'Credit Cards', 'CRDPENDING', 'Credit Card Payment Pending', 'INFO', 'Application'),
    ('83', 'Banknote Acceptor', '20', 'Count Money and Decide', 'ERROR', 'System'),
    ('84', 'Banknote Acceptor', 'BA000000', 'Banknote Acceptor 1 Hardware OK', 'INFO', 'System'),
    ('85', 'Banknote Acceptor', 'BA000001', 'Banknote Acceptor 1 Hardware Error', 'ERROR', 'System'),
    ('86', 'Banknote Acceptor', 'BA000002', 'Banknote Acceptor 1 Jam to Customer', 'ERROR', 'System'),
    ('87', 'Banknote Acceptor', 'BA000003', 'Banknote Acceptor 1 Jam to Cashbox', 'ERROR', 'System'),
    ('88', 'Banknote Acceptor', 'BA000004', 'Banknote Acceptor 1 Note rejected', 'INFO', 'System'),
    ('89', 'Banknote Acceptor', 'BA000005', 'Banknote Acceptor 1 Amount Accepted', 'INFO', 'System'),
    ('90', 'Banknote Acceptor', 'BA000006', 'Device offline', 'ERROR', 'System'),
    ('91', 'Banknote Acceptor', 'BA000007', 'Item at input after power up', 'ERROR', 'System'),
    ('92', 'Banknote Acceptor', 'BA000008', 'Stacker jam', 'ERROR', 'System'),
    ('93', 'Banknote Acceptor', 'BA000009', 'Cash unit OK', 'INFO', 'System'),
    ('94', 'Banknote Acceptor', 'BA000010', 'General BNA info message', 'INFO', 'System'),
    ('95', 'Banknote Acceptor', 'BA000011', 'Put the device out of order', 'ERROR', 'System'),
    ('96', 'Banknote Acceptor', 'BA000012', 'Shutter is jammed', 'ERROR', 'System'),
    ('97', 'Banknote Acceptor', 'BA000013', 'Insertion Jam', 'ERROR', 'System'),
    ('98', 'Banknote Acceptor', 'BA000014', 'Device busy', 'ERROR', 'System'),
    ('99', 'Banknote Acceptor', 'BA000015', 'Error in the cash unit', 'ERROR', 'System'),
    ('100', 'Banknote Acceptor', 'BA000016', 'Transport Jam', 'ERROR', 'System'),
    ('101', 'Banknote Acceptor', 'BA000017', 'Item at input slot', 'ERROR', 'System'),
    ('102', 'Banknote Acceptor', 'BA000018', 'Item at output slot', 'ERROR', 'System'),
    ('103', 'Banknote Acceptor', 'BA000020', 'Communication error', 'ERROR', 'System'),
    ('104', 'Banknote Acceptor', 'BA000021', 'Banknote Acceptor Auto Retracted', 'INFO', 'System'),
    ('105', 'Banknote Acceptor', 'BA0000OK', 'Banknote Acceptor 1 All OK', 'INFO', 'System'),
    ('106', 'Banknote Acceptor', 'BA000100', 'Banknote Acceptor 1 Cashbox OK', 'INFO', 'System'),
    ('107', 'Banknote Acceptor', 'BA000101', 'Banknote Acceptor 1 Cashbox Full', 'ERROR', 'System'),
    ('108', 'Banknote Acceptor', 'BA000102', 'Banknote Acceptor 1 Cashbox Near Full', 'WARN', 'System'),
    ('109', 'Banknote Acceptor', 'BA000103', 'Banknote Acceptor 1 Cashbox Near Max Amount', 'WARN', 'System'),
    ('110', 'Banknote Acceptor', 'BA000104', 'Banknote Acceptor 1 Cashbox Max Amount Reached', 'ERROR', 'System'),
    ('111', 'Banknote Acceptor', 'BA000200', 'Banknote Acceptor 1 Cashbox In Position', 'INFO', 'System'),
    ('112', 'Banknote Acceptor', 'BA000201', 'Banknote Acceptor 1 Cashbox Off Position', 'ERROR', 'System'),
    ('113', 'Banknote Acceptor', 'BA010000', 'Banknote Acceptor 2 Hardware OK', 'INFO', 'System'),
    ('114', 'Banknote Acceptor', 'BA010001', 'Banknote Acceptor 2 Hardware Error', 'ERROR', 'System'),
    ('115', 'Banknote Acceptor', 'BA010002', 'Banknote Acceptor 2 Jam to Customer', 'ERROR', 'System'),
    ('116', 'Banknote Acceptor', 'BA010003', 'Banknote Acceptor 2 Jam to Cashbox', 'ERROR', 'System'),
    ('117', 'Banknote Acceptor', 'BA010004', 'Banknote Acceptor 2 Note rejected', 'INFO', 'System'),
    ('118', 'Banknote Acceptor', 'BA010005', 'Banknote Acceptor 2 Amount Accepted', 'INFO', 'System'),
    ('119', 'Banknote Acceptor', 'BA0100OK', 'Banknote Acceptor 2 All OK', 'INFO', 'System'),
    ('120', 'Banknote Acceptor', 'BA010100', 'Banknote Acceptor 2 Cashbox OK', 'INFO', 'System'),
    ('121', 'Banknote Acceptor', 'BA010101', 'Banknote Acceptor 2 Cashbox Full', 'ERROR', 'System'),
    ('122', 'Banknote Acceptor', 'BA010102', 'Banknote Acceptor 2 Cashbox Near Full', 'WARN', 'System'),
    ('123', 'Banknote Acceptor', 'BA010103', 'Banknote Acceptor 2 Cashbox Near Max Amount', 'WARN', 'System'),
    ('124', 'Banknote Acceptor', 'BA010104', 'Banknote Acceptor 2 Cashbox Max Amount Reached', 'ERROR', 'System'),
    ('125', 'Banknote Acceptor', 'BA010200', 'Banknote Acceptor 2 Cashbox In Position', 'INFO', 'System'),
    ('126', 'Banknote Acceptor', 'BA010201', 'Banknote Acceptor 2 Cashbox Off Position', 'ERROR', 'System'),
    ('127', 'Banknote Dispenser', 'BD000000', 'Banknote Dispenser Hardware OK', 'INFO', 'System'),
    ('128', 'Banknote Dispenser', 'BD000001', 'Banknote Dispenser Hardware Error', 'ERROR', 'System'),
    ('129', 'Banknote Dispenser', 'BD000002', 'Banknote Dispenser Dispense failed', 'ERROR', 'System'),
    ('130', 'Banknote Dispenser', 'BD000003', 'Banknote Dispenser Auto-Retracted', 'INFO', 'System'),
    ('131', 'Banknote Dispenser', 'BD000004', 'Banknote Dispenser Amount Dispensed', 'INFO', 'System'),
    ('132', 'Banknote Dispenser', 'BD000005', 'Banknote Dispenser Retract Cassette is Full', 'ERROR', 'System'),
    ('133', 'Banknote Dispenser', 'BD000006', 'Banknote Dispenser Dispense Inability', 'ERROR', 'System'),
    ('134', 'Banknote Dispenser', 'BD000007', 'Banknote Dispenser Cassettes Unlocked', 'ERROR', 'System'),
    ('135', 'Banknote Dispenser', 'BD000008', 'Cash unit contents are low.', 'WARN', 'System'),
    ('136', 'Banknote Dispenser', 'BD000009', 'Cash unit is empty', 'ERROR', 'System'),
    ('137', 'Banknote Dispenser', 'BD000010', 'The requested denomination is not supported by the hopper contents', 'ERROR', 'System'),
    ('138', 'Banknote Dispenser', 'BD000011', 'Device must be put out of order, after manufacturer instructions.', 'ERROR', 'System'),
    ('139', 'Banknote Dispenser', 'BD000012', 'Failed to deliver items, after successful dispense operation ', 'ERROR', 'System'),
    ('140', 'Banknote Dispenser', 'BD000013', 'Device shutter is jammed.', 'ERROR', 'System'),
    ('141', 'Banknote Dispenser', 'BD000014', 'Reserved for future use', 'ERROR', 'System'),
    ('142', 'Banknote Dispenser', 'BD000015', 'There is an error with a cash unit', 'ERROR', 'System'),
    ('143', 'Banknote Dispenser', 'BD000016', 'Reject cassette almost full', 'WARN', 'System'),
    ('144', 'Banknote Dispenser', 'BD000017', 'Notes in bundle output unit', 'ERROR', 'System'),
    ('145', 'Banknote Dispenser', 'BD000018', 'Cassette out of position', 'WARN', 'System'),
    ('146', 'Banknote Dispenser', 'BD000019', 'Banknote Dispenser No Communication', 'ERROR', 'System'),
    ('147', 'Banknote Dispenser', 'BD0000OK', 'Banknote Dispenser All OK', 'INFO', 'System'),
    ('148', 'Banknote Dispenser', 'BD000100', 'Banknote Dispenser Cassette 1 OK', 'INFO', 'System'),
    ('149', 'Banknote Dispenser', 'BD000101', 'Banknote Dispenser Cassette 1 Hardware Error', 'ERROR', 'System'),
    ('150', 'Banknote Dispenser', 'BD000102', 'Banknote Dispenser Cassette 1 Near Empty', 'WARN', 'System'),
    ('151', 'Banknote Dispenser', 'BD000103', 'Banknote Dispenser Cassette 1 Empty', 'ERROR', 'System'),
    ('152', 'Banknote Dispenser', 'BD000104', 'Banknote Dispenser Cassette 1 Jam', 'ERROR', 'System'),
    ('153', 'Banknote Dispenser', 'BD000200', 'Banknote Dispenser Cassette 2 OK', 'INFO', 'System'),
    ('154', 'Banknote Dispenser', 'BD000201', 'Banknote Dispenser Cassette 2 Hardware Error', 'ERROR', 'System'),
    ('155', 'Banknote Dispenser', 'BD000202', 'Banknote Dispenser Cassette 2 Near Empty', 'WARN', 'System'),
    ('156', 'Banknote Dispenser', 'BD000203', 'Banknote Dispenser Cassette 2 Empty', 'ERROR', 'System'),
    ('157', 'Banknote Dispenser', 'BD000204', 'Banknote Dispenser Cassette 2 Jam', 'ERROR', 'System'),
    ('158', 'Banknote Dispenser', 'BD000300', 'Banknote Dispenser Cassette 3 OK', 'INFO', 'System'),
    ('159', 'Banknote Dispenser', 'BD000301', 'Banknote Dispenser Cassette 3 Hardware Error', 'ERROR', 'System'),
    ('160', 'Banknote Dispenser', 'BD000302', 'Banknote Dispenser Cassette 3 Near Empty', 'WARN', 'System'),
    ('161', 'Banknote Dispenser', 'BD000303', 'Banknote Dispenser Cassette 3 Empty', 'ERROR', 'System'),
    ('162', 'Banknote Dispenser', 'BD000304', 'Banknote Dispenser Cassette 3 Jam', 'ERROR', 'System'),
    ('163', 'Banknote Dispenser', 'BD000400', 'Banknote Dispenser Cassette 4 OK', 'INFO', 'System'),
    ('164', 'Banknote Dispenser', 'BD000401', 'Banknote Dispenser Cassette 4 Hardware Error', 'ERROR', 'System'),
    ('165', 'Banknote Dispenser', 'BD000402', 'Banknote Dispenser Cassette 4 Near Empty', 'WARN', 'System'),
    ('166', 'Banknote Dispenser', 'BD000403', 'Banknote Dispenser Cassette 4 Empty', 'ERROR', 'System'),
    ('167', 'Banknote Dispenser', 'BD000404', 'Banknote Dispenser Cassette 4 Jam', 'ERROR', 'System'),
    ('168', 'Banknote Dispenser', 'BD000900', 'Banknote Dispenser Software OK', 'INFO', 'System'),
    ('169', 'Banknote Dispenser', 'BD000901', 'Banknote Dispenser Software Error', 'ERROR', 'System'),
    ('170', 'Banknote Dispenser', 'BD000902', 'Banknote Dispenser Hardware Warning', 'WARN', 'System'),
    ('171', 'Banknote Dispenser', 'BD001000', 'General dispenser info message', 'INFO', 'System'),
    ('172', 'Banknote Dispenser', 'BD001001', 'Dispensed banknotes moved to cashbox', 'INFO', 'System'),
    ('173', 'Barcode', 'BR0000OK', 'Barcode Device OK', 'INFO', 'System'),
    ('174', 'Barcode', 'BR002100', 'Barcode Hardware OK', 'INFO', 'System'),
    ('175', 'Barcode', 'BR002101', 'Barcode Hardware Error', 'ERROR', 'System'),
    ('176', 'Barcode', 'BR002200', 'Barcode Peripheral is Online', 'INFO', 'System'),
    ('177', 'Barcode', 'BR002201', 'Barcode Peripheral is offline', 'ERROR', 'System'),
    ('178', 'Barcode', 'BR002300', 'Barcode Software OK', 'INFO', 'System'),
    ('179', 'Barcode', 'BR002301', 'Barcode Software Error', 'ERROR', 'System'),
    ('180', 'Barcode', 'BR002400', 'Barcode Communication OK', 'INFO', 'System'),
    ('181', 'Barcode', 'BR002401', 'Barcode Communication Error', 'ERROR', 'System'),
    ('182', 'Barcode', 'BR002500', 'Barcode Device Ready', 'INFO', 'System'),
    ('183', 'Barcode', 'BR002501', 'Barcode Device Busy', 'WARN', 'System'),
    ('184', 'Camera', 'CM007000', 'Camera Device OK', 'INFO', 'System'),
    ('185', 'Camera', 'CM007001', 'Camera Hardware Error', 'ERROR', 'System'),
    ('186', 'Camera', 'CM007002', 'Camera Software Error', 'ERROR', 'System'),
    ('187', 'Card Reader', '12', 'Card Reader Error', 'ERROR', 'System'),
    ('188', 'Card Reader', '3', 'Card Capture', 'WARN', 'System'),
    ('189', 'Card Reader', 'CR0000OK', 'Card Reader Device OK', 'INFO', 'System'),
    ('190', 'Card Reader', 'CR005001', 'Card Reader Hardware OK', 'INFO', 'System'),
    ('191', 'Card Reader', 'CR005003', 'Card Reader Card Jammed', 'ERROR', 'System'),
    ('192', 'Card Reader', 'CR005004', 'Card Reader Shutter Error', 'ERROR', 'System'),
    ('193', 'Card Reader', 'CR005005', 'Card Reader Sensor Error', 'ERROR', 'System'),
    ('194', 'Card Reader', 'CR005006', 'Card Reader Media Removed Error', 'ERROR', 'System'),
    ('195', 'Card Reader', 'CR005007', 'Card Reader Chip Power Not Supply', 'ERROR', 'System'),
    ('196', 'Card Reader', 'CR005008', 'Card Reader Security Reading Failed', 'ERROR', 'System'),
    ('197', 'Card Reader', 'CR005009', 'Card Reader Hardware Error', 'ERROR', 'System'),
    ('198', 'Card Reader', 'CR005010', 'Card Reader Communication Error', 'ERROR', 'System'),
    ('199', 'Card Reader', 'CR005011', 'Card Reader Unknown Error', 'ERROR', 'System'),
    ('200', 'Card Reader', 'CR005102', 'Card Reader Card Error', 'ERROR', 'System'),
    ('201', 'Card Reader', 'CR005103', 'Card Reader Card too long', 'ERROR', 'System'),
    ('202', 'Card Reader', 'CR005104', 'Card Reader Card too Short', 'ERROR', 'System'),
    ('203', 'Card Reader', 'CR005105', 'Card Reader Read Error', 'ERROR', 'System'),
    ('204', 'Card Reader', 'CR005106', 'Card Reader Invalid Media', 'ERROR', 'System'),
    ('205', 'Card Reader', 'CR005107', 'Card Reader Wrong data syntax', 'ERROR', 'System'),
    ('206', 'Card Reader', 'CR005108', 'Card Reader Invalid Key', 'ERROR', 'System'),
    ('207', 'Card Reader', 'CR005109', 'Card Reader Inconsistent Value Write Error', 'ERROR', 'System'),
    ('208', 'Card Reader', 'CR005202', 'Card Reader Error Unknown Command', 'ERROR', 'System'),
    ('209', 'Card Reader', 'CR005203', 'Card Reader Software Error', 'ERROR', 'System'),
    ('210', 'Card Reader', 'CR005204', 'Card Reader EEPROM Error', 'ERROR', 'System'),
    ('211', 'Coin Acceptor', '72', 'Hopper Error overflow', 'ERROR', 'System'),
    ('212', 'Coin Acceptor', '96', 'Coin cash box is full', 'ERROR', 'System'),
    ('213', 'Coin Acceptor', 'CA000000', 'Hardware OK', 'INFO', 'System'),
    ('214', 'Coin Acceptor', 'CA000001', 'Coin Acceptor 1 Hardware Error', 'ERROR', 'System'),
    ('215', 'Coin Acceptor', 'CA000006', 'Coin Acceptor Offline', 'ERROR', 'System'),
    ('216', 'Coin Acceptor', 'CA000009', 'Cash Unit OK', 'INFO', 'System'),
    ('217', 'Coin Acceptor', 'CA0000OK', 'Coin Acceptor 1 All OK', 'INFO', 'System'),
    ('218', 'Coin Acceptor', 'CA000101', 'Storage Full', 'ERROR', 'System'),
    ('219', 'Coin Acceptor', 'CA000102', 'Storage Almost full', 'WARN', 'System'),
    ('220', 'Coin Acceptor', 'CA000103', 'Coin cash box is full', 'WARN', 'System'),
    ('221', 'Coin Dispenser', 'CD000000', 'Coin Dispenser H/W OK', 'INFO', 'System'),
    ('222', 'Coin Dispenser', 'CD000001', 'Coin Dispenser H/W Not OK', 'ERROR', 'System'),
    ('223', 'Coin Dispenser', 'CD000002', 'Coin Dispenser H/W JAM', 'ERROR', 'System'),
    ('224', 'Coin Dispenser', 'CD000003', 'Coin Dispenser Retract', 'INFO', 'System'),
    ('225', 'Coin Dispenser', 'CD000004', 'Coin Dispenser Amount Dispensed', 'INFO', 'System'),
    ('226', 'Coin Dispenser', 'CD000005', 'Coin Dispenser Retract Hopper Full', 'ERROR', 'System'),
    ('227', 'Coin Dispenser', 'CD000006', 'General Warning Message', 'INFO', 'System'),
    ('228', 'Coin Dispenser', 'CD000007', 'Coin Dispenser Communication Error', 'ERROR', 'System'),
    ('229', 'Coin Dispenser', 'CD000008', 'Device is offline', 'ERROR', 'System'),
    ('230', 'Coin Dispenser', 'CD0000OK', 'Coin Dispenser OK', 'INFO', 'System'),
    ('231', 'Coin Dispenser', 'CD000100', 'Coin Dispenser OK hopper 1', 'INFO', 'System'),
    ('232', 'Coin Dispenser', 'CD000101', 'Coin Dispenser H/W error hopper 1', 'ERROR', 'System'),
    ('233', 'Coin Dispenser', 'CD000102', 'Coin Dispenser Near Empty hopper 1', 'WARN', 'System'),
    ('234', 'Coin Dispenser', 'CD000103', 'Coin Dispenser Empty hopper 1', 'ERROR', 'System'),
    ('235', 'Coin Dispenser', 'CD000104', 'Coin Dispenser Jam hopper 1', 'ERROR', 'System'),
    ('236', 'Coin Dispenser', 'CD000200', 'Coin Dispenser OK hopper 2', 'INFO', 'System'),
    ('237', 'Coin Dispenser', 'CD000201', 'Coin Dispenser H/W error hopper 2', 'ERROR', 'System'),
    ('238', 'Coin Dispenser', 'CD000202', 'Coin Dispenser Near Empty hopper 2', 'WARN', 'System'),
    ('239', 'Coin Dispenser', 'CD000203', 'Coin Dispenser Empty hopper 2', 'ERROR', 'System'),
    ('240', 'Coin Dispenser', 'CD000204', 'Coin Dispenser Jam hopper 2', 'ERROR', 'System'),
    ('241', 'Coin Dispenser', 'CD000300', 'Coin Dispenser OK hopper 3', 'INFO', 'System'),
    ('242', 'Coin Dispenser', 'CD000301', 'Coin Dispenser H/W error hopper 3', 'ERROR', 'System'),
    ('243', 'Coin Dispenser', 'CD000302', 'Coin Dispenser Near Empty hopper 3', 'WARN', 'System'),
    ('244', 'Coin Dispenser', 'CD000303', 'Coin Dispenser Empty hopper 3', 'ERROR', 'System'),
    ('245', 'Coin Dispenser', 'CD000304', 'Coin Dispenser Jam hopper 3', 'ERROR', 'System'),
    ('246', 'Coin Dispenser', 'CD000400', 'Coin Dispenser OK hopper 4', 'INFO', 'System'),
    ('247', 'Coin Dispenser', 'CD000401', 'Coin Dispenser H/W error hopper 4', 'ERROR', 'System'),
    ('248', 'Coin Dispenser', 'CD000402', 'Coin Dispenser Near Empty hopper 4', 'WARN', 'System'),
    ('249', 'Coin Dispenser', 'CD000403', 'Coin Dispenser Empty hopper 4', 'ERROR', 'System'),
    ('250', 'Coin Dispenser', 'CD000404', 'Coin Dispenser Jam hopper 4', 'ERROR', 'System'),
    ('251', 'Coin Dispenser', 'CD000500', 'Coin Dispenser OK hopper 5', 'INFO', 'System'),
    ('252', 'Coin Dispenser', 'CD000501', 'Coin Dispenser H/W error hopper 5', 'ERROR', 'System'),
    ('253', 'Coin Dispenser', 'CD000502', 'Coin Dispenser Near Empty hopper 5', 'WARN', 'System'),
    ('254', 'Coin Dispenser', 'CD000503', 'Coin Dispenser Empty hopper 5', 'ERROR', 'System'),
    ('255', 'Coin Dispenser', 'CD000504', 'Coin Dispenser Jam hopper 5', 'ERROR', 'System'),
    ('256', 'Document Escrow', 'DE0000', 'Document Escrow OK', 'INFO', 'System'),
    ('257', 'Document Escrow', 'DE0001', 'Document Escrow Hardware Error', 'ERROR', 'System'),
    ('258', 'Document Escrow', 'DE0002', 'Document Escrow Paper JAM', 'ERROR', 'System'),
    ('259', 'Document Escrow', 'DE0003', 'Document Escrow Not In Position', 'ERROR', 'System'),
    ('260', 'Document Escrow', 'DE0100', 'Document Escrow Stapler OK', 'INFO', 'System'),
    ('261', 'Document Escrow', 'DE0101', 'Document Escrow Stapler Error', 'ERROR', 'System'),
    ('262', 'Document Escrow', 'DE0102', 'Document Escrow Stapler JAM', 'ERROR', 'System'),
    ('263', 'Document Escrow', 'DE0103', 'Document Escrow Stapler Low', 'WARN', 'System'),
    ('264', 'Document Escrow', 'DE0104', 'Document Escrow Out of Stapler', 'ERROR', 'System'),
    ('265', 'Document Escrow', 'DE0105', 'Document Escrow Flaps Ok', 'INFO', 'System'),
    ('266', 'Document Escrow', 'DE0106', 'Document Escrow Flaps Error', 'ERROR', 'System'),
    ('267', 'Document Escrow', 'DE0107', 'Document Escrow Stopper Ok', 'INFO', 'System'),
    ('268', 'Document Escrow', 'DE0108', 'Document Escrow Stopper Error', 'ERROR', 'System'),
    ('269', 'Document Escrow', 'DE0109', 'Document Escrow Mover Ok', 'INFO', 'System'),
    ('270', 'Document Escrow', 'DE0110', 'Document Escrow Mover Error', 'ERROR', 'System'),
    ('271', 'Document Escrow', 'DE0111', 'Document Escrow Diverter Ok', 'INFO', 'System'),
    ('272', 'Document Escrow', 'DE0112', 'Document Escrow Diverter Error', 'ERROR', 'System'),
    ('273', 'Document Printer', 'DP0003', 'Document Printer Not In Position', 'ERROR', 'System'),
    ('274', 'Document Printer', 'DP003500', 'Document Printer Hardware OK', 'INFO', 'System'),
    ('275', 'Document Printer', 'DP003501', 'Document Printer Hardware Error', 'ERROR', 'System'),
    ('276', 'Document Printer', 'DP003502', 'Document Printer Communication Error', 'ERROR', 'System'),
    ('277', 'Document Printer', 'DP003505', 'Document Printer Upper Cover OK', 'INFO', 'System'),
    ('278', 'Document Printer', 'DP003506', 'Document Printer Upper Cover Error', 'ERROR', 'System'),
    ('279', 'Document Printer', 'DP003507', 'Document Printer Rear Cover OK', 'INFO', 'System'),
    ('280', 'Document Printer', 'DP003508', 'Document Printer Rear Cover Error', 'ERROR', 'System'),
    ('281', 'Document Printer', 'DP003509', 'Document Printer Paper Mismatch Error', 'ERROR', 'System'),
    ('282', 'Document Printer', 'DP003510', 'Document Printer Left Cover Error', 'ERROR', 'System'),
    ('283', 'Document Printer', 'DP003511', 'Document Printer Software Error', 'ERROR', 'System'),
    ('284', 'Document Printer', 'DP003600', 'Document Printer Paper OK', 'INFO', 'System'),
    ('285', 'Document Printer', 'DP003601', 'Document Printer Out of Paper', 'ERROR', 'System'),
    ('286', 'Document Printer', 'DP003602', 'Document Printer Paper Low', 'WARN', 'System'),
    ('287', 'Document Printer', 'DP003603', 'Document Printer Paper JAM', 'ERROR', 'System'),
    ('288', 'Document Printer', 'DP003700', 'Document Printer Tray1 Paper OK', 'INFO', 'System'),
    ('289', 'Document Printer', 'DP003701', 'Document Printer Tray1 Near End of paper', 'WARN', 'System'),
    ('290', 'Document Printer', 'DP003702', 'Document Printer Tray1 End of paper', 'ERROR', 'System'),
    ('291', 'Document Printer', 'DP003703', 'Document Printer Tray2 Paper OK', 'INFO', 'System'),
    ('292', 'Document Printer', 'DP003704', 'Document Printer Tray2 Near End of paper', 'WARN', 'System'),
    ('293', 'Document Printer', 'DP003705', 'Document Printer Tray2 End of paper', 'ERROR', 'System'),
    ('294', 'Document Printer', 'DP003706', 'Document Printer Tray3 Paper OK', 'INFO', 'System'),
    ('295', 'Document Printer', 'DP003707', 'Document Printer Tray3 Near End of paper', 'WARN', 'System'),
    ('296', 'Document Printer', 'DP003708', 'Document Printer Tray3 End of paper', 'ERROR', 'System'),
    ('297', 'Document Printer', 'DP003709', 'Document Printer Tray4 Paper OK', 'INFO', 'System'),
    ('298', 'Document Printer', 'DP003710', 'Document Printer Tray4 Near End of paper', 'WARN', 'System'),
    ('299', 'Document Printer', 'DP003711', 'Document Printer Tray4 End of paper', 'ERROR', 'System'),
    ('300', 'Document Printer', 'DP003712', 'Document Printer Tray5 Paper OK', 'INFO', 'System'),
    ('301', 'Document Printer', 'DP003713', 'Document Printer Tray5 Near End of paper', 'WARN', 'System'),
    ('302', 'Document Printer', 'DP003714', 'Document Printer Tray5 End of paper', 'ERROR', 'System'),
    ('303', 'Document Printer', 'DP003715', 'Document Printer Multi Purpose Tray Paper OK', 'INFO', 'System'),
    ('304', 'Document Printer', 'DP003716', 'Document Printer Multi Purpose Tray Near End of paper', 'WARN', 'System'),
    ('305', 'Document Printer', 'DP003717', 'Document Printer Multi Purpose Tray End of paper', 'ERROR', 'System'),
    ('306', 'Document Printer', 'DP003800', 'Document Printer Toner OK', 'INFO', 'System'),
    ('307', 'Document Printer', 'DP003801', 'Document Printer Out of Toner', 'ERROR', 'System'),
    ('308', 'Document Printer', 'DP003802', 'Document Printer Toner Low', 'WARN', 'System'),
    ('309', 'Document Printer', 'DP003900', 'Document Printer Software OK', 'INFO', 'System'),
    ('310', 'Document Printer', 'DP003902', 'Device is busy', 'WARN', 'System'),
    ('311', 'Document Printer', 'DP003950', 'Document Printer OK', 'INFO', 'System'),
    ('312', 'Document Printer', 'DP0103', 'Document Printer First Printer Tray Paper Out', 'WARN', 'System'),
    ('313', 'Document Printer', 'DP0200', 'Document Printer Ribbon OK', 'INFO', 'System'),
    ('314', 'Document Printer', 'DP0201', 'Document Printer Ribbon Low', 'WARN', 'System'),
    ('315', 'Document Printer', 'DP0202', 'Document Printer Out of Ribbon', 'ERROR', 'System'),
    ('316', 'Document Scanner', 'DS0000', 'Document Scanner OK', 'INFO', 'System'),
    ('317', 'Document Scanner', 'DS0001', 'Document Scanner Hardware Error', 'ERROR', 'System'),
    ('318', 'Document Scanner', 'DS0002', 'Document Scanner Paper JAM', 'ERROR', 'System'),
    ('319', 'Document Scanner', 'DS0003', 'Document Scanner Not In Position', 'ERROR', 'System'),
    ('320', 'Document Scanner', 'DS0100', 'Document Scanner Ribbon OK', 'INFO', 'System'),
    ('321', 'Document Scanner', 'DS0101', 'Document Scanner Ribbon Low', 'WARN', 'System'),
    ('322', 'Document Scanner', 'DS0102', 'Document Scanner Out of Ribbon', 'ERROR', 'System'),
    ('323', 'Document Scanner', 'DS0103', 'Document Not A4', 'INFO', 'System'),
    ('324', 'Document Scanner', 'IS0000OK', 'Item Scanner OK', 'INFO', 'System'),
    ('325', 'Document Scanner', 'IS007000', 'Item Scanner Invalid Media Dimensions', 'ERROR', 'System'),
    ('326', 'Document Scanner', 'IS007001', 'Item Scanner Item Jam', 'ERROR', 'System'),
    ('327', 'Document Scanner', 'IS007002', 'Item Scanner Hardware Error', 'ERROR', 'System'),
    ('328', 'Document Scanner', 'IS007003', 'Item Scanner Communication Error', 'ERROR', 'System'),
    ('329', 'Document Scanner', 'IS007004', 'Item Scanner Hardware OK', 'INFO', 'System'),
    ('330', 'Document Scanner', 'IS007050', 'Item Scanner Software OK', 'INFO', 'System'),
    ('331', 'Document Scanner', 'IS007051', 'Item Scanner Software Error', 'ERROR', 'System'),
    ('332', 'Document Scanner', 'IS007055', 'Item Scanner There is an item in the device', 'WARN', 'System'),
    ('333', 'Document Scanner', 'IS007056', 'The device requires calibration', 'WARN', 'System'),
    ('334', 'Document Scanner', 'IS007057', 'The device requires cleaning', 'WARN', 'System'),
    ('335', 'Document Tray', 'DT0000', 'Document Tray OK', 'INFO', 'System'),
    ('336', 'Document Tray', 'DT0001', 'Document Tray Near Full', 'WARN', 'System'),
    ('337', 'Document Tray', 'DT0002', 'Document Tray Full', 'ERROR', 'System'),
    ('338', 'Document Tray', 'DT0003', 'Document Tray Not In Posistion', 'ERROR', 'System'),
    ('339', 'EMV', 'EMV00000010', 'Forgotten Card', 'WARN', 'System'),
    ('340', 'EMV', 'EMV00000011', 'Forgotten Card removed', 'INFO', 'System'),
    ('341', 'EMV', 'EMV00000012', 'POS Batch closed successfully', 'INFO', 'System'),
    ('342', 'EMV', 'EMV00000013', 'POS Close Batch Error', 'ERROR', 'System'),
    ('343', 'EMV', 'EMV0012000', 'POS device OK', 'INFO', 'System'),
    ('344', 'EMV', 'EMV0012001', 'No communication', 'ERROR', 'System'),
    ('345', 'EMV', 'EMV0233', 'Echo failed', 'ERROR', 'System'),
    ('346', 'EMV', 'EMV0234', 'Echo succeeded', 'INFO', 'System'),
    ('347', 'EMV', 'EMV0235', 'Forgotten card', 'WARN', 'System'),
    ('348', 'EMV', 'EMV0236', 'Card removed', 'INFO', 'System'),
    ('349', 'EMV', 'EMV0237', 'Forgotten authorized card', 'ERROR', 'System'),
    ('350', 'EMV', 'EMV0238', 'Card removed', 'INFO', 'System'),
    ('351', 'EMV', 'EMV0239', 'Device Error', 'ERROR', 'System'),
    ('352', 'EMV', 'EMV0240', 'Device OK', 'INFO', 'System'),
    ('353', 'EMV', 'EMV0241', 'Transaction rejected', 'INFO', 'System'),
    ('354', 'EMV', 'EMV0242', 'Transaction canceled', 'INFO', 'System'),
    ('355', 'EMV', 'EMV0243', 'Transaction timeout', 'INFO', 'System'),
    ('356', 'EMV', 'EMV0244', 'Wrong loyalty card inserted', 'INFO', 'System'),
    ('357', 'EMV', 'EMV0245', 'Loyalty transaction timeout', 'INFO', 'System'),
    ('358', 'EMV', 'EMV0246', 'Cashier closed', 'INFO', 'System'),
    ('359', 'EMV', 'EMV0247', 'Pending Adjustment', 'INFO', 'System'),
    ('360', 'EMV', 'EMV0548', 'Expired transaction', 'INFO', 'System'),
    ('361', 'EMV', 'EMV0549', 'Canceled transaction', 'INFO', 'System'),
    ('362', 'Log Printer', '11', 'Log Printer Init Error', 'ERROR', 'System'),
    ('363', 'Log Printer', 'LP004001', 'Log Printer Hardware Error', 'ERROR', 'System'),
    ('364', 'Log Printer', 'LP004002', 'Log Printer No communication', 'ERROR', 'System'),
    ('365', 'Log Printer', 'LP004003', 'Log Printer HeadUp Error', 'ERROR', 'System'),
    ('366', 'Log Printer', 'LP004004', 'Log Printer Shutter Fail', 'ERROR', 'System'),
    ('367', 'Log Printer', 'LP004005', 'Log Printer Cover Opened', 'ERROR', 'System'),
    ('368', 'Log Printer', 'LP004006', 'Log Printer Spooling', 'ERROR', 'System'),
    ('369', 'Log Printer', 'LP004007', 'Log Printer Force pickup after cut', 'ERROR', 'System'),
    ('370', 'Log Printer', 'LP004008', 'Log Printer Peripheral not in position', 'ERROR', 'System'),
    ('371', 'Log Printer', 'LP004009', 'Log Printer Head Temperature Error', 'ERROR', 'System'),
    ('372', 'Log Printer', 'LP0040OK', 'Log Printer Device OK', 'INFO', 'System'),
    ('373', 'Log Printer', 'LP004100', 'Log Printer Paper OK', 'INFO', 'System'),
    ('374', 'Log Printer', 'LP004101', 'Log Printer End of paper', 'ERROR', 'System'),
    ('375', 'Log Printer', 'LP004102', 'Log Printer Near End of paper', 'WARN', 'System'),
    ('376', 'Log Printer', 'LP004103', 'Log Printer Paper Jam Error', 'ERROR', 'System'),
    ('377', 'Log Printer', 'LP004104', 'Log Printer Paper In output', 'ERROR', 'System'),
    ('378', 'Log Printer', 'LP004105', 'Log Printer Notch found', 'ERROR', 'System'),
    ('379', 'Log Printer', 'LP004200', 'Log Printer Ink OK', 'INFO', 'System'),
    ('380', 'Log Printer', 'LP004201', 'Log Printer End of Ink', 'ERROR', 'System'),
    ('381', 'Log Printer', 'LP004202', 'Log Printer Near end of Ink', 'WARN', 'System'),
    ('382', 'Log Printer', 'LP004300', 'Log Printer Toner OK', 'INFO', 'System'),
    ('383', 'Log Printer', 'LP004301', 'Log Printer End of Toner', 'ERROR', 'System'),
    ('384', 'Log Printer', 'LP004302', 'Log Printer Near end of Toner', 'WARN', 'System'),
    ('385', 'Log Printer', 'LP004400', 'Log Printer Software OK', 'INFO', 'System'),
    ('386', 'Log Printer', 'LP004401', 'Log Printer Device Powered Off', 'WARN', 'System'),
    ('387', 'Log Printer', 'LP004402', 'Log Printer Device Busy', 'WARN', 'System'),
    ('388', 'Log Printer', 'LP004403', 'Log Printer Waiting until Warm UP', 'WARN', 'System'),
    ('389', 'Log Printer', 'LP004404', 'Log Printer Cutter Error', 'ERROR', 'System'),
    ('390', 'Log Printer', 'LP004405', 'Log Printer No template found', 'ERROR', 'System'),
    ('391', 'Log Printer', 'LP004406', 'Log Printer No field name found', 'ERROR', 'System'),
    ('392', 'Log Printer', 'LP004407', 'Log Printer Invalid Memory Image', 'ERROR', 'System'),
    ('393', 'Log Printer', 'LP004408', 'Log Printer Image Not Found', 'ERROR', 'System'),
    ('394', 'Log Printer', 'LP004409', 'Log Printer Unsupported Character Set', 'WARN', 'System'),
    ('395', 'Log Printer', 'LP004410', 'Log Printer Unknown Command', 'WARN', 'System'),
    ('396', 'Log Printer', 'LP004411', 'Log Printer Software Error', 'ERROR', 'System'),
    ('397', 'Log Printer', 'LP004900', 'Log Printer Hardware OK', 'INFO', 'System'),
    ('398', 'Network', 'NW000000', 'Network communication has been established', 'INFO', 'System'),
    ('399', 'Network', 'NW000001', 'Cannot communicate with terminal', 'ERROR', 'System'),
    ('400', 'OCR Reader', '60', 'OCR Reader Error', 'ERROR', 'System'),
    ('401', 'Passbook Printer', '61', 'Passbook Printer Magnetic Stripe Error', 'INFO', 'System'),
    ('402', 'Passbook Printer', '62', 'Passbook Printer Hardware Error', 'ERROR', 'System'),
    ('403', 'Passbook Printer', '63', 'Passbook Printer Host Error', 'ERROR', 'System'),
    ('404', 'Passbook Printer', '64', 'Passbook Paper Jam Error', 'ERROR', 'System'),
    ('405', 'Passbook Printer', '65', 'Passbook Barcode Read Error', 'INFO', 'System'),
    ('406', 'Passbook Printer', '66', 'Passbook Retract', 'INFO', 'System'),
    ('407', 'Passbook Printer', '67', 'Passbook Poll', 'INFO', 'System'),
    ('408', 'Passbook Printer', '68', 'Passbook Empty Space is not where expected by the гost', 'INFO', 'System'),
    ('409', 'Receipt Printer', '10', 'Receipt Printer Init Error', 'ERROR', 'System'),
    ('410', 'Receipt Printer', 'RP001000', 'Receipt Printer Hardware OK', 'INFO', 'System'),
    ('411', 'Receipt Printer', 'RP001001', 'Receipt Printer End Of Paper', 'ERROR', 'System'),
    ('412', 'Receipt Printer', 'RP001002', 'Receipt Printer No communication', 'ERROR', 'System'),
    ('413', 'Receipt Printer', 'RP001003', 'Receipt Printer HeadUp Error', 'ERROR', 'System'),
    ('414', 'Receipt Printer', 'RP001005', 'Receipt Printer Cover Opened', 'ERROR', 'System'),
    ('415', 'Receipt Printer', 'RP001006', 'Receipt Printer Spooling Error', 'ERROR', 'System'),
    ('416', 'Receipt Printer', 'RP001007', 'Receipt Printer Force pickup after cut', 'WARN', 'System'),
    ('417', 'Receipt Printer', 'RP001009', 'Receipt Printer Head Temperature Error', 'ERROR', 'System'),
    ('418', 'Receipt Printer', 'RP0010OK', 'Receipt Printer Ok', 'INFO', 'System'),
    ('419', 'Receipt Printer', 'RP001100', 'Receipt Printer Paper OK', 'INFO', 'System'),
    ('420', 'Receipt Printer', 'RP001101', 'Receipt Printer Hardware Error', 'ERROR', 'System'),
    ('421', 'Receipt Printer', 'RP001102', 'Receipt Printer Near End Of Paper', 'WARN', 'System'),
    ('422', 'Receipt Printer', 'RP001103', 'Receipt Printer Paper Jam Error', 'ERROR', 'System'),
    ('423', 'Receipt Printer', 'RP001104', 'Receipt Printer Paper In output', 'ERROR', 'System'),
    ('424', 'Receipt Printer', 'RP001105', 'Receipt Printer Notch found', 'ERROR', 'System'),
    ('425', 'Receipt Printer', 'RP001400', 'Receipt Printer Software OK', 'INFO', 'System'),
    ('426', 'Receipt Printer', 'RP001402', 'Receipt Printer Device Busy', 'WARN', 'System'),
    ('427', 'Receipt Printer', 'RP001404', 'Receipt Printer Cutter Error', 'ERROR', 'System'),
    ('428', 'Receipt Printer', 'RP001407', 'Receipt Printer Invalid Memory Image', 'ERROR', 'System'),
    ('429', 'Receipt Printer', 'RP001410', 'Receipt Printer Unknown Command', 'ERROR', 'System'),
    ('430', 'Receipt Printer', 'RP001411', 'Device is offline', 'ERROR', 'System'),
    ('431', 'Receipt Printer', 'RP001420', 'Receipt Printer Software Error', 'ERROR', 'System'),
    ('432', 'RFID', 'RF002701', 'RfId Hardware OK', 'INFO', 'System'),
    ('433', 'RFID', 'RF002702', 'RfId Software OK', 'INFO', 'System'),
    ('434', 'RFID', 'RF002703', 'RfId Unknown error', 'ERROR', 'System'),
    ('435', 'RFID', 'RF002704', 'RfId Software error', 'ERROR', 'System'),
    ('436', 'RFID', 'RF002705', 'RfId Communication Error', 'ERROR', 'System'),
    ('437', 'RFID', 'RF002706', 'RfId Hardware error', 'ERROR', 'System'),
    ('438', 'RFID', 'RF002707', 'RfId Write protected tag memory', 'ERROR', 'System'),
    ('439', 'RFID', 'RF002708', 'RfId Device Busy', 'WARN', 'System'),
    ('440', 'RFID', 'RF002709', 'RfId Errors in reading or writing card', 'WARN', 'System'),
    ('441', 'RFID', 'RF0027OK', 'RfId Device ой', 'INFO', 'System'),
    ('442', 'Sensor', '70', 'Multi и/о Error', 'ERROR', 'System'),
    ('443', 'Sensor', 'SE000002', 'Sensors Door 1 Openned', 'WARN', 'System'),
    ('444', 'Sensor', 'SE000003', 'Sensors Door 1 Closed', 'INFO', 'System'),
    ('445', 'Sensor', 'SE000004', 'Sensors Door 2 Openned', 'WARN', 'System'),
    ('446', 'Sensor', 'SE000005', 'Sensors Door 2 Closed', 'INFO', 'System'),
    ('447', 'Sensor', 'SE000006', 'Sensors Door 3 Openned', 'WARN', 'System'),
    ('448', 'Sensor', 'SE000007', 'Sensors Door 3 Closed', 'INFO', 'System'),
    ('449', 'Sensor', 'SE000008', 'Sensors Presence On', 'INFO', 'System'),
    ('450', 'Sensor', 'SE000009', 'Sensors Presence Off', 'INFO', 'System'),
    ('451', 'Sensor', 'SE000011', 'Coin Cashbox In', 'WARN', 'System'),
    ('452', 'Sensor', 'SE000012', 'Coin Cashbox Out', 'ERROR', 'System'),
    ('453', 'Sensor', 'SE000015', 'Coin Subsystem Position In', 'WARN', 'System'),
    ('454', 'Sensor', 'SE000016', 'Coin Subsystem Position Out', 'WARN', 'System'),
    ('455', 'Sensor', 'SE000017', 'Banknote Acceptor Cashbox RFID', 'INFO', 'System'),
    ('456', 'Sensor', 'SE000018', 'Coin Cash Box RFID', 'INFO', 'System'),
    ('457', 'Sensor', 'SE000019', 'Air Condition On', 'WARN', 'System'),
    ('458', 'Sensor', 'SE000020', 'Air Condition Off', 'WARN', 'System'),
    ('459', 'Sensor', 'SE000021', 'Day', 'INFO', 'System'),
    ('460', 'Sensor', 'SE000022', 'Night', 'INFO', 'System'),
    ('461', 'Sensor', 'SE000023', 'Temperature Low On', 'WARN', 'System'),
    ('462', 'Sensor', 'SE000024', 'Temperature Low off', 'WARN', 'System'),
    ('463', 'Sensor', 'SE000025', 'Temperature Up On', 'WARN', 'System'),
    ('464', 'Sensor', 'SE000026', 'Temperature Up Off', 'WARN', 'System'),
    ('465', 'Sensor', 'SE000027', 'Banknote Acceptor Cash Box in', 'WARN', 'System'),
    ('466', 'Sensor', 'SE000028', 'Banknote Acceptor Cash Box Out', 'WARN', 'System'),
    ('467', 'Sensor', 'SE000029', 'Punic Button on', 'WARN', 'System'),
    ('468', 'Sensor', 'SE000030', 'Punic Button off', 'WARN', 'System'),
    ('469', 'Sensor', 'SE000031', 'Banknotes Dispenser Cash Box In', 'WARN', 'System'),
    ('470', 'Sensor', 'SE000032', 'Banknote Dispenser Cash Box Out', 'WARN', 'System'),
    ('471', 'Sensor', 'SE000033', 'Banknote Acceptor cash Box Out', 'WARN', 'System'),
    ('472', 'Sensor', 'SE000034', 'Banknote Acceptor Cash Box In', 'WARN', 'System'),
    ('473', 'Sensor', 'SE005501', 'Sensors Hardware OK', 'INFO', 'System'),
    ('474', 'Sensor', 'SE005502', 'Sensors Hardware Error', 'ERROR', 'System'),
    ('475', 'Sensor', 'SE005503', 'Sensors No communication', 'ERROR', 'System'),
    ('476', 'Sensor', 'SE005516', 'Sensors Door 1 Status Unknown', 'ERROR', 'System'),
    ('477', 'Sensor', 'SE005517', 'Sensors Door 2 Status Unknown', 'ERROR', 'System'),
    ('478', 'Sensor', 'SE005518', 'Sensors Door 3 Status Unknown', 'ERROR', 'System'),
    ('479', 'Sensor', 'SE005519', 'Sensors Door 4 Status Unknown', 'ERROR', 'System'),
    ('480', 'Sensor', 'SE005520', 'Sensors Door 5 Status Unknown', 'ERROR', 'System'),
    ('481', 'Sensor', 'SE005522', 'Sensors Door 4 Opened', 'WARN', 'System'),
    ('482', 'Sensor', 'SE005523', 'Sensors Door 4 Closed', 'INFO', 'System'),
    ('483', 'Sensor', 'SE005524', 'Sensors Door 5 Opened', 'WARN', 'System'),
    ('484', 'Sensor', 'SE005525', 'Sensors Door 5 Closed', 'INFO', 'System'),
    ('485', 'Sensor', 'SE005528', 'Coin Cashbox Status Unknown', 'ERROR', 'System'),
    ('486', 'Sensor', 'SE005550', 'Sensors Jam Condition within the processing module', 'ERROR', 'System'),
    ('487', 'Sensor', 'SE005551', 'Sensors Hardware Warning', 'WARN', 'System'),
    ('488', 'Sensor', 'SE005552', 'Sensors Software Error', 'ERROR', 'System'),
    ('489', 'Sensor', 'SE005553', 'Sensors Device is busy', 'WARN', 'System'),
    ('490', 'Sensor', 'SE005554', 'Sensors Software OK', 'INFO', 'System'),
    ('491', 'Sensor', 'SE005555', 'Document Box (retract) near full', 'WARN', 'System'),
    ('492', 'Sensor', 'SE005556', 'Document box (retract) full', 'ERROR', 'System'),
    ('493', 'Sensor', 'SE005557', 'Document box (retract) OK', 'INFO', 'System'),
    ('494', 'Sensor', 'SE0055OK', 'Sensors All OK', 'INFO', 'System'),
    ('495', 'Signature Pad', 'SP000001', 'No communication with the device', 'ERROR', 'System'),
    ('496', 'Signature Pad', 'SP000002', 'Software Error', 'ERROR', 'System'),
    ('497', 'Signature Pad', 'SP0000OK', 'Signature Pad is OK', 'INFO', 'System'),
    ('498', 'Ticket Printer', '81', 'Ticket printer near end of ribbon', 'WARN', 'System'),
    ('499', 'Ticket Printer', '82', 'Ticket printer near end of paper and ribbon', 'WARN', 'System'),
    ('500', 'Ticket Printer', '84', 'Ticket printer end of ribbon', 'ERROR', 'System'),
    ('501', 'Ticket Printer', '85', 'Ticket printer end of paper and ribbon', 'ERROR', 'System'),
    ('502', 'Ticket Printer', 'TP0000OK', 'Ticket Printer all OK', 'INFO', 'System'),
    ('503', 'Ticket Printer', 'TP000220', 'New Ticket Issued', 'INFO', 'System'),
    ('504', 'Ticket Printer', 'TP001500', 'Ticket Printer Hardware OK', 'INFO', 'System'),
    ('505', 'Ticket Printer', 'TP001501', 'Ticket Printer Hardware Error', 'ERROR', 'System'),
    ('506', 'Ticket Printer', 'TP001600', 'Ticket Printer Paper OK', 'INFO', 'System'),
    ('507', 'Ticket Printer', 'TP001601', 'Ticket Printer End of Paper', 'ERROR', 'System'),
    ('508', 'Ticket Printer', 'TP001602', 'Ticket Printer Paper Near End', 'WARN', 'System'),
    ('509', 'Ticket Printer', 'TP001603', 'Ticket Printer Paper Jam', 'ERROR', 'System'),
    ('510', 'UPS', '14', 'Event Power Failure', 'ERROR', 'System'),
    ('511', 'UPS', 'UPS003000', 'UPS Power is On', 'INFO', 'System'),
    ('512', 'UPS', 'UPS003001', 'UPS Power is Off', 'ERROR', 'System'),
    ('513', 'UPS', 'UPS003002', 'UPS Software OK', 'INFO', 'System'),
    ('514', 'UPS', 'UPS003003', 'UPS Software Error', 'ERROR', 'System'),
    ('515', 'UPS', 'UPS003004', 'UPS Battery OK', 'INFO', 'System'),
    ('516', 'UPS', 'UPS0030OK', 'UPS Device OK', 'INFO', 'System'),
    ('517', 'UPS', 'UPS003100', 'UPS Hardware OK', 'INFO', 'System'),
    ('518', 'UPS', 'UPS003101', 'UPS Hardware Error', 'ERROR', 'System'),
    ('519', 'UPS', 'UPS003102', 'UPS Communication Error', 'ERROR', 'System'),
    ('520', 'UPS', 'UPS003103', 'UPS Status not defined', 'ERROR', 'System'),
    ('521', 'UPS', 'UPS003104', 'UPS Battery Low', 'WARN', 'System'),
    ('522', 'UPS', 'UPS003105', 'UPS Stand by mode', 'ERROR', 'System');

	SET IDENTITY_INSERT dbo.[tblTCGlobalMessages] ON; 

	set @id =1
   select @count=count(*) from @tableTCGlobalMessages
while @id<=@count
begin
		select @GlobalCategory=GlobalCategory,@Severity =Severity,@Source=Source  from @tableTCGlobalMessages where id=@id

		if @Severity='WARN' 
		begin
		   set @Severity='Warning'
		   set @ColourId=9
		end
		if @Severity='ERROR' 
		begin
		   set @Severity='Error'
		   set @ColourId=3
		end
		if @Severity='INFO'
		begin
		   set @Severity='Info'
		    set @ColourId=5
		end
		select @SourceId=Id from tblTcmessageSource where [name] like '%'+@Source+'%'
		select @SeverityId=Id from tblTcmessageSeverity where [name] like '%'+@Severity+'%'
		select @GlobalCategoryId=Id from @tableTCGlobalCategories where [Description] =@GlobalCategory
		SELECT @GlobalCategoryId=GlobalCategories.Id
			FROM [TotalCare].[dbo].[tblTCGlobalCategories] as GlobalCategories
			inner join CommonFoundation.dbo.[tblCommonLocalizations] as Localizations on GlobalCategories.[Description]=Localizations.[Key] where English=@GlobalCategory
		
		update @tableTCGlobalMessages set SeverityId=@SeverityId, SourceId =@SourceId ,ColourId =@ColourId , GlobalCategoryId=@GlobalCategoryId,IsActive=1, CreatedAt='0',UpdatedAt='0' where id=@id
		
		set @id=@id+1
end
 -- select * from @tableTCGlobalMessages
insert into [tblTCGlobalMessages] ([GlobalCode],[Description],[ColourId],[SeverityId],[SourceId],[GlobalCategoryId],[Id],[CreatedAt],[IsActive],[UpdatedAt]) select [GlobalCode],[Description],[ColourId],[SeverityId],[SourceId],[GlobalCategoryId],[Id],[CreatedAt],[IsActive],[UpdatedAt] from @tableTCGlobalMessages

select @maxid=max(Id)+1 from [tblTCGlobalMessages]
DBCC CHECKIDENT ([tblTCGlobalMessages], RESEED, @maxid)

SET IDENTITY_INSERT dbo.[tblTCGlobalMessages] OFF; 



/**************************************************************
		   Source Messages  (tblTCMessageCatalogueMapping)
**************************************************************/
use [TotalCare]
DECLARE @tableTCMessageCatalogueMapping TABLE ( 
    [Id] [bigint]  NOT NULL,
	[OriginalCode] [nvarchar](100) NOT NULL,
	[Description] [nvarchar](1000) NULL,
	[MessageCatalogueId] [bigint] NOT NULL,
	[GlobalMessageId] [bigint] NOT NULL,
	[GlobalCode] [nvarchar](100) NOT NULL,
	[AllowDuplicateMsg] [tinyint] NOT NULL,
	[IsActive] [bit] NULL,
	[CreatedAt] [bigint] NOT NULL,
	[UpdatedAt] [bigint] NOT NULL)


INSERT INTO @tableTCMessageCatalogueMapping (Id,OriginalCode,Description,GlobalCode,MessageCatalogueId,GlobalMessageId,AllowDuplicateMsg,IsActive,CreatedAt,UpdatedAt)
VALUES
    ('1', '300', 'Unixfor Manager Shell Warning', '300', '1', '1', '1', '1', '0', '0'),
    ('2', '78', 'Application has not been started', 'AP000178', '1', '1', '1', '1', '0', '0'),
    ('3', 'AP0000OK', 'Application OK', 'AP0000OK', '1', '1', '1', '1', '0', '0'),
    ('4', 'AP000100', 'Application has started', 'AP000100', '1', '1', '1', '1', '0', '0'),
    ('5', 'AP000101', 'Application was shutdown', 'AP000101', '1', '1', '1', '1', '0', '0'),
    ('6', 'AP000102', 'Operator has logged in', 'AP000102', '1', '1', '1', '1', '0', '0'),
    ('7', 'AP000103', 'Session Marked as Suspect', 'AP000103', '1', '1', '1', '1', '0', '0'),
    ('8', 'AP000104', 'Login Failed', 'AP000104', '1', '1', '1', '1', '0', '0'),
    ('9', 'AP000105', 'General Info message', 'AP000105', '1', '1', '1', '1', '0', '0'),
    ('10', 'AP000106', 'Amount Due', 'AP000106', '1', '1', '1', '1', '0', '0'),
    ('11', 'AP000107', 'Failure to process transaction. The transaction is marked as suspect, has to be handled manually. No more processing occurs', 'AP000107', '1', '1', '1', '1', '0', '0'),
    ('12', 'AP000178', 'Application has not been started', 'AP000178', '1', '1', '1', '1', '0', '0'),
    ('13', 'AP000199', 'General application error', 'AP000199', '1', '1', '1', '1', '0', '0'),
    ('14', 'AP000200', 'General application message', 'AP000200', '1', '1', '1', '1', '0', '0'),
    ('15', 'AP000201', 'General application s/w error', 'AP000201', '1', '1', '1', '1', '0', '0'),
    ('16', 'AP000202', 'Failed to credit player account', 'AP000202', '1', '1', '1', '1', '0', '0'),
    ('17', 'AP000203', 'Failed to print issued moneysafe voucher', 'AP000203', '1', '1', '1', '1', '0', '0'),
    ('18', 'AP000204', 'MoneySafe voucher request failed', 'AP000204', '1', '1', '1', '1', '0', '0'),
    ('19', 'AP000205', 'Failed to transfer amount to player', 'AP000205', '1', '1', '1', '1', '0', '0'),
    ('20', 'AP000206', 'Player balance is zero', 'AP000206', '1', '1', '1', '1', '0', '0'),
    ('21', 'AP000207', 'Player balance is below the minimum cashout amount', 'AP000207', '1', '1', '1', '1', '0', '0'),
    ('22', 'AP000208', 'Player balance info', 'AP000208', '1', '1', '1', '1', '0', '0'),
    ('23', 'AP000209', 'Failed to get player balance from provider', 'AP000209', '1', '1', '1', '1', '0', '0'),
    ('24', 'AP000210', 'The specific notes are more than the configured count', 'AP000210', '1', '1', '1', '1', '0', '0'),
    ('25', 'AP000211', 'The total amount in the machine is more than the configured upper limit', 'AP000211', '1', '1', '1', '1', '0', '0'),
    ('26', 'AP000212', 'Not enough change to cashout', 'AP000212', '1', '1', '1', '1', '0', '0'),
    ('27', 'AP000213', 'Message sent when a device failure is being received', 'AP000213', '1', '1', '1', '1', '0', '0'),
    ('28', 'AP000214', 'Transaction Server Communication Error', 'AP000214', '1', '1', '1', '1', '0', '0'),
    ('29', 'AP000215', 'Failed to print customer receipt', 'AP000215', '1', '1', '1', '1', '0', '0'),
    ('30', 'AP000216', 'Robbery in progress', 'AP000216', '1', '1', '1', '1', '0', '0'),
    ('31', 'AP000217', 'Kiosk Out Of Order', 'AP000217', '1', '1', '1', '1', '0', '0'),
    ('32', 'AP000218', 'Kiosk In Order', 'AP000218', '1', '1', '1', '1', '0', '0'),
    ('33', 'AP000219', 'Remote Out Of Order', 'AP000219', '1', '1', '1', '1', '0', '0'),
    ('34', 'AP000220', 'POS Init transaction failed', 'AP000220', '1', '1', '1', '1', '0', '0'),
    ('35', 'AP000221', 'Card transaction preautorization success', 'AP000221', '1', '1', '1', '1', '0', '0'),
    ('36', 'AP000222', 'Card transaction preautorization failed', 'AP000222', '1', '1', '1', '1', '0', '0'),
    ('37', 'AP000223', 'Document retracted', 'AP000223', '1', '1', '1', '1', '0', '0'),
    ('38', 'AP000224', 'Operator Balanced the Account', 'AP000224', '1', '1', '1', '1', '0', '0'),
    ('39', 'AP000227', 'Kiosk Out of Order by the User', 'AP000227', '1', '1', '1', '1', '0', '0'),
    ('40', 'AP000228', 'Transaction Host Communication Error', 'AP000228', '1', '1', '1', '1', '0', '0'),
    ('41', 'AP000229', 'Transaction Host Communication Re-Established', 'AP000229', '1', '1', '1', '1', '0', '0'),
    ('42', 'AP000230', 'Card Transaction Info', 'AP000230', '1', '1', '1', '1', '0', '0'),
    ('43', 'AP0ALLOK', 'AP0ALLOK', 'AP0ALLOK', '1', '1', '1', '1', '0', '0'),
    ('44', 'APTC0000', 'Remote Command', 'APTC0000', '1', '1', '1', '1', '0', '0'),
    ('45', 'BA000000', 'Banknote Acceptor 1 Hardware OK', 'BA000000', '1', '1', '1', '1', '0', '0'),
    ('46', 'BA000001', 'Banknote Acceptor 1 Hardware Error', 'BA000001', '1', '1', '1', '1', '0', '0'),
    ('47', 'BA000002', 'Banknote Acceptor 1 Jam to Customer', 'BA000002', '1', '1', '1', '1', '0', '0'),
    ('48', 'BA000003', 'Banknote Acceptor 1 Jam to Cashbox', 'BA000003', '1', '1', '1', '1', '0', '0'),
    ('49', 'BA000004', 'Banknote Acceptor 1 Note rejected', 'BA000004', '1', '1', '1', '1', '0', '0'),
    ('50', 'BA000005', 'Banknote Acceptor 1 Amount Accepted', 'BA000005', '1', '1', '1', '1', '0', '0'),
    ('51', 'BA000006', 'Device offline', 'BA000006', '1', '1', '1', '1', '0', '0'),
    ('52', 'BA000007', 'Item at input after power up', 'BA000007', '1', '1', '1', '1', '0', '0'),
    ('53', 'BA000008', 'Stacker jam', 'BA000008', '1', '1', '1', '1', '0', '0'),
    ('54', 'BA000009', 'Cash unit OK', 'BA000009', '1', '1', '1', '1', '0', '0'),
    ('55', 'BA000010', 'General BNA info message', 'BA000010', '1', '1', '1', '1', '0', '0'),
    ('56', 'BA000011', 'Put the device out of order', 'BA000011', '1', '1', '1', '1', '0', '0'),
    ('57', 'BA000012', 'Shutter is jammed', 'BA000012', '1', '1', '1', '1', '0', '0'),
    ('58', 'BA000013', 'Insertion Jam', 'BA000013', '1', '1', '1', '1', '0', '0'),
    ('59', 'BA000014', 'Device busy', 'BA000014', '1', '1', '1', '1', '0', '0'),
    ('60', 'BA000015', 'Error in the cash unit', 'BA000015', '1', '1', '1', '1', '0', '0'),
    ('61', 'BA000016', 'Transport Jam', 'BA000016', '1', '1', '1', '1', '0', '0'),
    ('62', 'BA000017', 'Item at input slot', 'BA000017', '1', '1', '1', '1', '0', '0'),
    ('63', 'BA000018', 'Item at output slot', 'BA000018', '1', '1', '1', '1', '0', '0'),
    ('64', 'BA000020', 'Communication error', 'BA000020', '1', '1', '1', '1', '0', '0'),
    ('65', 'BA000021', 'Banknote Acceptor Auto Retracted', 'BA000021', '1', '1', '1', '1', '0', '0'),
    ('66', 'BA0000OK', 'Banknote Acceptor 1 All OK', 'BA0000OK', '1', '1', '1', '1', '0', '0'),
    ('67', 'BA000100', 'Banknote Acceptor 1 Cashbox OK', 'BA000100', '1', '1', '1', '1', '0', '0'),
    ('68', 'BA000101', 'Banknote Acceptor 1 Cashbox Full', 'BA000101', '1', '1', '1', '1', '0', '0'),
    ('69', 'BA000102', 'Banknote Acceptor 1 Cashbox Near Full', 'BA000102', '1', '1', '1', '1', '0', '0'),
    ('70', 'BA000103', 'Banknote Acceptor 1 Cashbox Near Max Amount', 'BA000103', '1', '1', '1', '1', '0', '0'),
    ('71', 'BA000104', 'Banknote Acceptor 1 Cashbox Max Amount Reached', 'BA000104', '1', '1', '1', '1', '0', '0'),
    ('72', 'BA000200', 'Banknote Acceptor 1 Cashbox In Position', 'BA000200', '1', '1', '1', '1', '0', '0'),
    ('73', 'BA000201', 'Banknote Acceptor 1 Cashbox Off Position', 'BA000201', '1', '1', '1', '1', '0', '0'),
    ('74', 'BA010000', 'Banknote Acceptor 2 Hardware OK', 'BA010000', '1', '1', '1', '1', '0', '0'),
    ('75', 'BA010001', 'Banknote Acceptor 2 Hardware Error', 'BA010001', '1', '1', '1', '1', '0', '0'),
    ('76', 'BA010002', 'Banknote Acceptor 2 Jam to Customer', 'BA010002', '1', '1', '1', '1', '0', '0'),
    ('77', 'BA010003', 'Banknote Acceptor 2 Jam to Cashbox', 'BA010003', '1', '1', '1', '1', '0', '0'),
    ('78', 'BA010004', 'Banknote Acceptor 2 Note rejected', 'BA010004', '1', '1', '1', '1', '0', '0'),
    ('79', 'BA010005', 'Banknote Acceptor 2 Amount Accepted', 'BA010005', '1', '1', '1', '1', '0', '0'),
    ('80', 'BA0100OK', 'Banknote Acceptor 2 All OK', 'BA0100OK', '1', '1', '1', '1', '0', '0'),
    ('81', 'BA010100', 'Banknote Acceptor 2 Cashbox OK', 'BA010100', '1', '1', '1', '1', '0', '0'),
    ('82', 'BA010101', 'Banknote Acceptor 2 Cashbox Full', 'BA010101', '1', '1', '1', '1', '0', '0'),
    ('83', 'BA010102', 'Banknote Acceptor 2 Cashbox Near Full', 'BA010102', '1', '1', '1', '1', '0', '0'),
    ('84', 'BA010103', 'Banknote Acceptor 2 Cashbox Near Max Amount', 'BA010103', '1', '1', '1', '1', '0', '0'),
    ('85', 'BA010104', 'Banknote Acceptor 2 Cashbox Max Amount Reached', 'BA010104', '1', '1', '1', '1', '0', '0'),
    ('86', 'BA010200', 'Banknote Acceptor 2 Cashbox In Position', 'BA010200', '1', '1', '1', '1', '0', '0'),
    ('87', 'BA010201', 'Banknote Acceptor 2 Cashbox Off Position', 'BA010201', '1', '1', '1', '1', '0', '0'),
    ('88', 'BD000000', 'Banknote Dispenser Hardware OK', 'BD000000', '1', '1', '1', '1', '0', '0'),
    ('89', 'BD000001', 'Banknote Dispenser Hardware Error', 'BD000001', '1', '1', '1', '1', '0', '0'),
    ('90', 'BD000002', 'Banknote Dispenser Dispense failed', 'BD000002', '1', '1', '1', '1', '0', '0'),
    ('91', 'BD000003', 'Banknote Dispenser Auto-Retracted', 'BD000003', '1', '1', '1', '1', '0', '0'),
    ('92', 'BD000004', 'Banknote Dispenser Amount Dispensed', 'BD000004', '1', '1', '1', '1', '0', '0'),
    ('93', 'BD000005', 'Banknote Dispenser Retract Cassette is Full', 'BD000005', '1', '1', '1', '1', '0', '0'),
    ('94', 'BD000006', 'Banknote Dispenser Dispense Inability', 'BD000006', '1', '1', '1', '1', '0', '0'),
    ('95', 'BD000007', 'Banknote Dispenser Cassettes Unlocked', 'BD000007', '1', '1', '1', '1', '0', '0'),
    ('96', 'BD000008', 'Banknote Dispenser Near Empty Cassette', 'BD000008', '1', '1', '1', '1', '0', '0'),
    ('97', 'BD000009', 'Banknote Dispenser Empty Cassette', 'BD000009', '1', '1', '1', '1', '0', '0'),
    ('98', 'BD000010', 'Banknote Dispenser The requested denomination is not supported by the hopper contents', 'BD000010', '1', '1', '1', '1', '0', '0'),
    ('99', 'BD000011', 'Banknote Dispenser Device must be put out of order, after manufacturer instructions', 'BD000011', '1', '1', '1', '1', '0', '0'),
    ('100', 'BD000012', 'Banknote Dispenser Failed to deliver items, after successful dispense operation', 'BD000012', '1', '1', '1', '1', '0', '0'),
    ('101', 'BD000013', 'Banknote Dispenser Device shutter is jammed', 'BD000013', '1', '1', '1', '1', '0', '0'),
    ('102', 'BD000014', 'Banknote Dispenser Reserved for future use', 'BD000014', '1', '1', '1', '1', '0', '0'),
    ('103', 'BD000015', 'Banknote Dispenser There is an error with a cash unit', 'BD000015', '1', '1', '1', '1', '0', '0'),
    ('104', 'BD000016', 'Banknote Dispenser Reject cassette almost full', 'BD000016', '1', '1', '1', '1', '0', '0'),
    ('105', 'BD000017', 'Banknote Dispenser Notes in bundle output unit', 'BD000017', '1', '1', '1', '1', '0', '0'),
    ('106', 'BD000018', 'Cassette out of position', 'BD000018', '1', '1', '1', '1', '0', '0'),
    ('107', 'BD000019', 'Banknote Dispenser No Communication', 'BD000019', '1', '1', '1', '1', '0', '0'),
    ('108', 'BD0000OK', 'Banknote Dispenser All OK', 'BD0000OK', '1', '1', '1', '1', '0', '0'),
    ('109', 'BD000100', 'Banknote Dispenser Cassette 1 OK', 'BD000100', '1', '1', '1', '1', '0', '0'),
    ('110', 'BD000101', 'Banknote Dispenser Cassette 1 Hardware Error', 'BD000101', '1', '1', '1', '1', '0', '0'),
    ('111', 'BD000102', 'Banknote Dispenser Cassette 1 Near Empty', 'BD000102', '1', '1', '1', '1', '0', '0'),
    ('112', 'BD000103', 'Banknote Dispenser Cassette 1 Empty', 'BD000103', '1', '1', '1', '1', '0', '0'),
    ('113', 'BD000104', 'Banknote Dispenser Cassette 1 Jam', 'BD000104', '1', '1', '1', '1', '0', '0'),
    ('114', 'BD000200', 'Banknote Dispenser Cassette 2 OK', 'BD000200', '1', '1', '1', '1', '0', '0'),
    ('115', 'BD000201', 'Banknote Dispenser Cassette 2 Hardware Error', 'BD000201', '1', '1', '1', '1', '0', '0'),
    ('116', 'BD000202', 'Banknote Dispenser Cassette 2 Near Empty', 'BD000202', '1', '1', '1', '1', '0', '0'),
    ('117', 'BD000203', 'Banknote Dispenser Cassette 2 Empty', 'BD000203', '1', '1', '1', '1', '0', '0'),
    ('118', 'BD000204', 'Banknote Dispenser Cassette 2 Jam', 'BD000204', '1', '1', '1', '1', '0', '0'),
    ('119', 'BD000300', 'Banknote Dispenser Cassette 3 OK', 'BD000300', '1', '1', '1', '1', '0', '0'),
    ('120', 'BD000301', 'Banknote Dispenser Cassette 3 Hardware Error', 'BD000301', '1', '1', '1', '1', '0', '0'),
    ('121', 'BD000302', 'Banknote Dispenser Cassette 3 Near Empty', 'BD000302', '1', '1', '1', '1', '0', '0'),
    ('122', 'BD000303', 'Banknote Dispenser Cassette 3 Empty', 'BD000303', '1', '1', '1', '1', '0', '0'),
    ('123', 'BD000304', 'Banknote Dispenser Cassette 3 Jam', 'BD000304', '1', '1', '1', '1', '0', '0'),
    ('124', 'BD000400', 'Banknote Dispenser Cassette 4 OK', 'BD000400', '1', '1', '1', '1', '0', '0'),
    ('125', 'BD000401', 'Banknote Dispenser Cassette 4 Hardware Error', 'BD000401', '1', '1', '1', '1', '0', '0'),
    ('126', 'BD000402', 'Banknote Dispenser Cassette 4 Near Empty', 'BD000402', '1', '1', '1', '1', '0', '0'),
    ('127', 'BD000403', 'Banknote Dispenser Cassette 4 Empty', 'BD000403', '1', '1', '1', '1', '0', '0'),
    ('128', 'BD000404', 'Banknote Dispenser Cassette 4 Jam', 'BD000404', '1', '1', '1', '1', '0', '0'),
    ('129', 'BD000900', 'Banknote Dispenser Software OK', 'BD000900', '1', '1', '1', '1', '0', '0'),
    ('130', 'BD000901', 'Banknote Dispenser Software Error', 'BD000901', '1', '1', '1', '1', '0', '0'),
    ('131', 'BD000902', 'Banknote Dispenser Hardware Warning', 'BD000902', '1', '1', '1', '1', '0', '0'),
    ('132', 'BD001000', 'General dispenser info message', 'BD001000', '1', '1', '1', '1', '0', '0'),
    ('133', 'BD001001', 'Dispensed banknotes moved to cashbox', 'BD001001', '1', '1', '1', '1', '0', '0'),
    ('134', 'BR0000OK', 'BC_OK_DEVICEOK', 'BR0000OK', '1', '1', '1', '1', '0', '0'),
    ('135', 'BR002100', 'BC_OK_HARDWAREOK', 'BR002100', '1', '1', '1', '1', '0', '0'),
    ('136', 'BR002101', 'BC_ERR_HARDWAREERROR', 'BR002101', '1', '1', '1', '1', '0', '0'),
    ('137', 'BR002200', 'BC_OK_DEVONLINE', 'BR002200', '1', '1', '1', '1', '0', '0'),
    ('138', 'BR002201', 'BC_ERR_DEVOFFLINE', 'BR002201', '1', '1', '1', '1', '0', '0'),
    ('139', 'BR002300', 'BC_OK_SWOK', 'BR002300', '1', '1', '1', '1', '0', '0'),
    ('140', 'BR002301', 'BC_ERR_SWERROR', 'BR002301', '1', '1', '1', '1', '0', '0'),
    ('141', 'BR002400', 'BC_OK_COMMUNICATION', 'BR002400', '1', '1', '1', '1', '0', '0'),
    ('142', 'BR002401', 'BC_ERR_NOCOMMUNICATION', 'BR002401', '1', '1', '1', '1', '0', '0'),
    ('143', 'BR002500', 'BC_OK_DEVICEREADY', 'BR002500', '1', '1', '1', '1', '0', '0'),
    ('144', 'BR002501', 'BC_WRN_DEVICEBUSY', 'BR002501', '1', '1', '1', '1', '0', '0'),
    ('145', 'CA000000', 'Hardware OK', 'CA000000', '1', '1', '1', '1', '0', '0'),
    ('146', 'CA000001', 'Coin Acceptor 1 Hardware Error', 'CA000001', '1', '1', '1', '1', '0', '0'),
    ('147', 'CA000006', 'Coin Acceptor Offline', 'CA000006', '1', '1', '1', '1', '0', '0'),
    ('148', 'CA000009', 'Cash Unit OK', 'CA000009', '1', '1', '1', '1', '0', '0'),
    ('149', 'CA0000OK', 'Coin Acceptor 1 All OK', 'CA0000OK', '1', '1', '1', '1', '0', '0'),
    ('150', 'CA000101', 'Storage Full', 'CA000101', '1', '1', '1', '1', '0', '0'),
    ('151', 'CA000102', 'Storage Almost full', 'CA000102', '1', '1', '1', '1', '0', '0'),
    ('152', 'CD000000', 'Coin Dispenser H/W OK', 'CD000000', '1', '1', '1', '1', '0', '0'),
    ('153', 'CD000001', 'Coin Dispenser H/W Not OK', 'CD000001', '1', '1', '1', '1', '0', '0'),
    ('154', 'CD000002', 'Coin Dispenser H/W JAM', 'CD000002', '1', '1', '1', '1', '0', '0'),
    ('155', 'CD000003', 'Coin Dispenser Retract', 'CD000003', '1', '1', '1', '1', '0', '0'),
    ('156', 'CD000004', 'Coin Dispenser Amount Dispensed', 'CD000004', '1', '1', '1', '1', '0', '0'),
    ('157', 'CD000005', 'Coin Dispenser Retract Hopper Full', 'CD000005', '1', '1', '1', '1', '0', '0'),
    ('158', 'CD000006', 'General Warning Message', 'CD000006', '1', '1', '1', '1', '0', '0'),
    ('159', 'CD000007', 'Coin Dispenser Communication Error', 'CD000007', '1', '1', '1', '1', '0', '0'),
    ('160', 'CD000008', 'Device is offline', 'CD000008', '1', '1', '1', '1', '0', '0'),
    ('161', 'CD0000OK', 'Coin Dispenser OK', 'CD0000OK', '1', '1', '1', '1', '0', '0'),
    ('162', 'CD000100', 'Coin Dispenser OK hopper 1', 'CD000100', '1', '1', '1', '1', '0', '0'),
    ('163', 'CD000101', 'Coin Dispenser H/W error hopper 1', 'CD000101', '1', '1', '1', '1', '0', '0'),
    ('164', 'CD000102', 'Coin Dispenser Near Empty hopper 1', 'CD000102', '1', '1', '1', '1', '0', '0'),
    ('165', 'CD000103', 'Coin Dispenser Empty hopper 1', 'CD000103', '1', '1', '1', '1', '0', '0'),
    ('166', 'CD000104', 'Coin Dispenser Jam hopper 1', 'CD000104', '1', '1', '1', '1', '0', '0'),
    ('167', 'CD000200', 'Coin Dispenser OK hopper 2', 'CD000200', '1', '1', '1', '1', '0', '0'),
    ('168', 'CD000201', 'Coin Dispenser H/W error hopper 2', 'CD000201', '1', '1', '1', '1', '0', '0'),
    ('169', 'CD000202', 'Coin Dispenser Near Empty hopper 2', 'CD000202', '1', '1', '1', '1', '0', '0'),
    ('170', 'CD000203', 'Coin Dispenser Empty hopper 2', 'CD000203', '1', '1', '1', '1', '0', '0'),
    ('171', 'CD000204', 'Coin Dispenser Jam hopper 2', 'CD000204', '1', '1', '1', '1', '0', '0'),
    ('172', 'CD000300', 'Coin Dispenser OK hopper 3', 'CD000300', '1', '1', '1', '1', '0', '0'),
    ('173', 'CD000301', 'Coin Dispenser H/W error hopper 3', 'CD000301', '1', '1', '1', '1', '0', '0'),
    ('174', 'CD000302', 'Coin Dispenser Near Empty hopper 3', 'CD000302', '1', '1', '1', '1', '0', '0'),
    ('175', 'CD000303', 'Coin Dispenser Empty hopper 3', 'CD000303', '1', '1', '1', '1', '0', '0'),
    ('176', 'CD000304', 'Coin Dispenser Jam hopper 3', 'CD000304', '1', '1', '1', '1', '0', '0'),
    ('177', 'CD000400', 'Coin Dispenser OK hopper 4', 'CD000400', '1', '1', '1', '1', '0', '0'),
    ('178', 'CD000401', 'Coin Dispenser H/W error hopper 4', 'CD000401', '1', '1', '1', '1', '0', '0'),
    ('179', 'CD000402', 'Coin Dispenser Near Empty hopper 4', 'CD000402', '1', '1', '1', '1', '0', '0'),
    ('180', 'CD000403', 'Coin Dispenser Empty hopper 4', 'CD000403', '1', '1', '1', '1', '0', '0'),
    ('181', 'CD000404', 'Coin Dispenser Jam hopper 4', 'CD000404', '1', '1', '1', '1', '0', '0'),
    ('182', 'CD000500', 'Coin Dispenser OK hopper 5', 'CD000500', '1', '1', '1', '1', '0', '0'),
    ('183', 'CD000501', 'Coin Dispenser H/W error hopper 5', 'CD000501', '1', '1', '1', '1', '0', '0'),
    ('184', 'CD000502', 'Coin Dispenser Near Empty hopper 5', 'CD000502', '1', '1', '1', '1', '0', '0'),
    ('185', 'CD000503', 'Coin Dispenser Empty hopper 5', 'CD000503', '1', '1', '1', '1', '0', '0'),
    ('186', 'CD000504', 'Coin Dispenser Jam hopper 5', 'CD000504', '1', '1', '1', '1', '0', '0'),
    ('187', 'CM007000', 'Camera Device OK', 'CM007000', '1', '1', '1', '1', '0', '0'),
    ('188', 'CM007001', 'Camera Hardware Error', 'CM007001', '1', '1', '1', '1', '0', '0'),
    ('189', 'CM007002', 'Camera Software Error', 'CM007002', '1', '1', '1', '1', '0', '0'),
    ('190', 'CR0000OK', 'Card Reader Device OK', 'CR0000OK', '1', '1', '1', '1', '0', '0'),
    ('191', 'CR005001', 'Card Reader Hardware OK', 'CR005001', '1', '1', '1', '1', '0', '0'),
    ('192', 'CR005003', 'Card Reader Card Jammed', 'CR005003', '1', '1', '1', '1', '0', '0'),
    ('193', 'CR005004', 'Card Reader Shutter Error', 'CR005004', '1', '1', '1', '1', '0', '0'),
    ('194', 'CR005005', 'Card Reader Sensor Error', 'CR005005', '1', '1', '1', '1', '0', '0'),
    ('195', 'CR005006', 'Card Reader Media Removed Error', 'CR005006', '1', '1', '1', '1', '0', '0'),
    ('196', 'CR005007', 'Card Reader Chip Power Not Supply', 'CR005007', '1', '1', '1', '1', '0', '0'),
    ('197', 'CR005008', 'Card Reader Security Reading Failed', 'CR005008', '1', '1', '1', '1', '0', '0'),
    ('198', 'CR005009', 'Card Reader Hardware Error', 'CR005009', '1', '1', '1', '1', '0', '0'),
    ('199', 'CR005010', 'Card Reader Communication Error', 'CR005010', '1', '1', '1', '1', '0', '0'),
    ('200', 'CR005011', 'Card Reader Unknown Error', 'CR005011', '1', '1', '1', '1', '0', '0'),
    ('201', 'CR005102', 'Card Reader Card Error', 'CR005102', '1', '1', '1', '1', '0', '0'),
    ('202', 'CR005103', 'Card Reader Card too long', 'CR005103', '1', '1', '1', '1', '0', '0'),
    ('203', 'CR005104', 'Card Reader Card too Short', 'CR005104', '1', '1', '1', '1', '0', '0'),
    ('204', 'CR005105', 'Card Reader Read Error', 'CR005105', '1', '1', '1', '1', '0', '0'),
    ('205', 'CR005106', 'Card Reader Invalid Media', 'CR005106', '1', '1', '1', '1', '0', '0'),
    ('206', 'CR005107', 'Card Reader Wrong data syntax', 'CR005107', '1', '1', '1', '1', '0', '0'),
    ('207', 'CR005108', 'Card Reader Invalid Key', 'CR005108', '1', '1', '1', '1', '0', '0'),
    ('208', 'CR005109', 'Card Reader Inconsistent Value Write Error', 'CR005109', '1', '1', '1', '1', '0', '0'),
    ('209', 'CR005202', 'Card Reader Error Unknown Command', 'CR005202', '1', '1', '1', '1', '0', '0'),
    ('210', 'CR005203', 'Card Reader Software Error', 'CR005203', '1', '1', '1', '1', '0', '0'),
    ('211', 'CR005204', 'Card Reader EEPROM Error', 'CR005204', '1', '1', '1', '1', '0', '0'),
    ('212', 'CRDPENDING', 'Credit Card Payment Pending', 'CRDPENDING', '1', '1', '1', '1', '0', '0'),
    ('213', 'DIYARAPPERROR', 'Application Error', 'AP000199', '1', '1', '1', '1', '0', '0'),
    ('214', 'DIYARAPPOK', 'Application is OK', '001', '1', '1', '1', '1', '0', '0'),
    ('215', 'DP003500', 'Hardware OK', 'DP003500', '1', '1', '1', '1', '0', '0'),
    ('216', 'DP003501', 'Hardware Error', 'DP003501', '1', '1', '1', '1', '0', '0'),
    ('217', 'DP003502', 'Communication Error', 'DP003502', '1', '1', '1', '1', '0', '0'),
    ('218', 'DP003505', 'Upper Cover Open OK', 'DP003505', '1', '1', '1', '1', '0', '0'),
    ('219', 'DP003506', 'Upper Cover Open Error', 'DP003506', '1', '1', '1', '1', '0', '0'),
    ('220', 'DP003507', 'Rear Cover Open OK', 'DP003507', '1', '1', '1', '1', '0', '0'),
    ('221', 'DP003508', 'Rear Cover Open Error', 'DP003508', '1', '1', '1', '1', '0', '0'),
    ('222', 'DP003509', 'Paper Mismatch Error', 'DP003509', '1', '1', '1', '1', '0', '0'),
    ('223', 'DP003510', 'Left Cover Open Error', 'DP003510', '1', '1', '1', '1', '0', '0'),
    ('224', 'DP003511', 'Software Error', 'DP003511', '1', '1', '1', '1', '0', '0'),
    ('225', 'DP003600', 'Paper OK', 'DP003600', '1', '1', '1', '1', '0', '0'),
    ('226', 'DP003601', 'End of Paper', 'DP003601', '1', '1', '1', '1', '0', '0'),
    ('227', 'DP003602', 'Near end of Paper', 'DP003602', '1', '1', '1', '1', '0', '0'),
    ('228', 'DP003603', 'Paper Jam', 'DP003603', '1', '1', '1', '1', '0', '0'),
    ('229', 'DP003700', 'Tray1 Paper OK', 'DP003700', '1', '1', '1', '1', '0', '0'),
    ('230', 'DP003701', 'Tray1 Near End of paper', 'DP003701', '1', '1', '1', '1', '0', '0'),
    ('231', 'DP003702', 'Tray1 End of paper', 'DP003702', '1', '1', '1', '1', '0', '0'),
    ('232', 'DP003703', 'Tray2 Paper OK', 'DP003703', '1', '1', '1', '1', '0', '0'),
    ('233', 'DP003704', 'Tray2 Near End of paper', 'DP003704', '1', '1', '1', '1', '0', '0'),
    ('234', 'DP003705', 'Tray2 End of paper', 'DP003705', '1', '1', '1', '1', '0', '0'),
    ('235', 'DP003706', 'Tray3 Paper OK', 'DP003706', '1', '1', '1', '1', '0', '0'),
    ('236', 'DP003707', 'Tray3 Near End of paper', 'DP003707', '1', '1', '1', '1', '0', '0'),
    ('237', 'DP003708', 'Tray3 End of paper', 'DP003708', '1', '1', '1', '1', '0', '0'),
    ('238', 'DP003709', 'Tray4 Paper OK', 'DP003709', '1', '1', '1', '1', '0', '0'),
    ('239', 'DP003710', 'Tray4 Near End of paper', 'DP003710', '1', '1', '1', '1', '0', '0'),
    ('240', 'DP003711', 'Tray4 End of paper', 'DP003711', '1', '1', '1', '1', '0', '0'),
    ('241', 'DP003712', 'Tray5 Paper OK', 'DP003712', '1', '1', '1', '1', '0', '0'),
    ('242', 'DP003713', 'Tray5 Near End of paper', 'DP003713', '1', '1', '1', '1', '0', '0'),
    ('243', 'DP003714', 'Tray5 End of paper', 'DP003714', '1', '1', '1', '1', '0', '0'),
    ('244', 'DP003715', 'Multi Purpose Tray Paper OK', 'DP003715', '1', '1', '1', '1', '0', '0'),
    ('245', 'DP003716', 'Multi Purpose Tray Near End of paper', 'DP003716', '1', '1', '1', '1', '0', '0'),
    ('246', 'DP003717', 'Multi Purpose Tray End of paper', 'DP003717', '1', '1', '1', '1', '0', '0'),
    ('247', 'DP003800', 'Toner OK', 'DP003800', '1', '1', '1', '1', '0', '0'),
    ('248', 'DP003801', 'Out of Toner', 'DP003801', '1', '1', '1', '1', '0', '0'),
    ('249', 'DP003802', 'Near end of Toner', 'DP003802', '1', '1', '1', '1', '0', '0'),
    ('250', 'DP003900', 'Software OK', 'DP003900', '1', '1', '1', '1', '0', '0'),
    ('251', 'DP003902', 'Device is busy', 'DP003902', '1', '1', '1', '1', '0', '0'),
    ('252', 'DP003950', 'Device OK', 'DP003950', '1', '1', '1', '1', '0', '0'),
    ('253', 'ECB6CNT', 'ECB6 Counterfeit Banknote', 'ECB6CNT', '1', '1', '1', '1', '0', '0'),
    ('254', 'ECB6SUSPACC', 'ECB6 Suspect banknote Accounted', 'ECB6SUSPACC', '1', '1', '1', '1', '0', '0'),
    ('255', 'ECB6SUSPNA', 'ECB6 Suspect banknote NOT accounted', 'ECB6SUSPNA', '1', '1', '1', '1', '0', '0'),
    ('256', 'EMV00000010', 'Forgotten Card', 'EMV00000010', '1', '1', '1', '1', '0', '0'),
    ('257', 'EMV00000011', 'Forgotten Card removed', 'EMV00000011', '1', '1', '1', '1', '0', '0'),
    ('258', 'EMV00000012', 'POS Batch closed successfully', 'EMV00000012', '1', '1', '1', '1', '0', '0'),
    ('259', 'EMV00000013', 'POS Close Batch Error', 'EMV00000013', '1', '1', '1', '1', '0', '0'),
    ('260', 'EMV0012000', 'POS device OK', 'EMV0012000', '1', '1', '1', '1', '0', '0'),
    ('261', 'EMV0012001', 'No communication', 'EMV0012001', '1', '1', '1', '1', '0', '0'),
    ('262', 'IS0000OK', 'Item Scanner Device OK', 'IS0000OK', '1', '1', '1', '1', '0', '0'),
    ('263', 'IS007000', 'Item Scanner Invalid Media Dimensions', 'IS007000', '1', '1', '1', '1', '0', '0'),
    ('264', 'IS007001', 'Item Scanner Item Jam', 'IS007001', '1', '1', '1', '1', '0', '0'),
    ('265', 'IS007002', 'Item Scanner Hardware Error', 'IS007002', '1', '1', '1', '1', '0', '0'),
    ('266', 'IS007003', 'Item Scanner Communication Error', 'IS007003', '1', '1', '1', '1', '0', '0'),
    ('267', 'IS007004', 'Item Scanner Hardware OK', 'IS007004', '1', '1', '1', '1', '0', '0'),
    ('268', 'IS007050', 'Item Scanner Software OK', 'IS007050', '1', '1', '1', '1', '0', '0'),
    ('269', 'IS007051', 'Item Scanner Software Error', 'IS007051', '1', '1', '1', '1', '0', '0'),
    ('270', 'IS007055', 'Item Scanner There is an item in the device', 'IS007055', '1', '1', '1', '1', '0', '0'),
    ('271', 'IS007056', 'The device requires calibration', 'IS007056', '1', '1', '1', '1', '0', '0'),
    ('272', 'IS007057', 'The device requires cleaning', 'IS007057', '1', '1', '1', '1', '0', '0'),
    ('273', 'LP004001', 'Log Printer Hardware Error', 'LP004001', '1', '1', '1', '1', '0', '0'),
    ('274', 'LP004002', 'Log Printer No communication', 'LP004002', '1', '1', '1', '1', '0', '0'),
    ('275', 'LP004003', 'Log Printer HeadUp Error', 'LP004003', '1', '1', '1', '1', '0', '0'),
    ('276', 'LP004004', 'Log Printer Shutter Fail', 'LP004004', '1', '1', '1', '1', '0', '0'),
    ('277', 'LP004005', 'Log Printer Cover Opened', 'LP004005', '1', '1', '1', '1', '0', '0'),
    ('278', 'LP004006', 'Log Printer Spooling', 'LP004006', '1', '1', '1', '1', '0', '0'),
    ('279', 'LP004007', 'Log Printer Force pickup after cut', 'LP004007', '1', '1', '1', '1', '0', '0'),
    ('280', 'LP004008', 'Log Printer Peripheral not in position', 'LP004008', '1', '1', '1', '1', '0', '0'),
    ('281', 'LP004009', 'Log Printer Head Temperature Error', 'LP004009', '1', '1', '1', '1', '0', '0'),
    ('282', 'LP0040OK', 'Log Printer Device OK', 'LP0040OK', '1', '1', '1', '1', '0', '0'),
    ('283', 'LP004100', 'Log Printer Paper OK', 'LP004100', '1', '1', '1', '1', '0', '0'),
    ('284', 'LP004101', 'Log Printer End of Paper', 'LP004101', '1', '1', '1', '1', '0', '0'),
    ('285', 'LP004102', 'Log Printer Near End of Paper', 'LP004102', '1', '1', '1', '1', '0', '0'),
    ('286', 'LP004103', 'Log Printer Paper Jam Error', 'LP004103', '1', '1', '1', '1', '0', '0'),
    ('287', 'LP004104', 'Log Printer Paper In output', 'LP004104', '1', '1', '1', '1', '0', '0'),
    ('288', 'LP004105', 'Log Printer Notch found', 'LP004105', '1', '1', '1', '1', '0', '0'),
    ('289', 'LP004200', 'Log Printer Ink OK', 'LP004200', '1', '1', '1', '1', '0', '0'),
    ('290', 'LP004201', 'Log Printer End of Ink', 'LP004201', '1', '1', '1', '1', '0', '0'),
    ('291', 'LP004202', 'Log Printer Near end of Ink', 'LP004202', '1', '1', '1', '1', '0', '0'),
    ('292', 'LP004300', 'Log Printer Toner OK', 'LP004300', '1', '1', '1', '1', '0', '0'),
    ('293', 'LP004301', 'Log Printer End of Toner', 'LP004301', '1', '1', '1', '1', '0', '0'),
    ('294', 'LP004302', 'Log Printer Near end of Toner', 'LP004302', '1', '1', '1', '1', '0', '0'),
    ('295', 'LP004400', 'Log Printer Software OK', 'LP004400', '1', '1', '1', '1', '0', '0'),
    ('296', 'LP004401', 'Log Printer Device Powered Off', 'LP004401', '1', '1', '1', '1', '0', '0'),
    ('297', 'LP004402', 'Log Printer Device Busy', 'LP004402', '1', '1', '1', '1', '0', '0'),
    ('298', 'LP004403', 'Log Printer Waiting until Warm UP', 'LP004403', '1', '1', '1', '1', '0', '0'),
    ('299', 'LP004404', 'Log Printer Cutter Error', 'LP004404', '1', '1', '1', '1', '0', '0'),
    ('300', 'LP004405', 'Log Printer No template found', 'LP004405', '1', '1', '1', '1', '0', '0'),
    ('301', 'LP004406', 'Log Printer No field name found', 'LP004406', '1', '1', '1', '1', '0', '0'),
    ('302', 'LP004407', 'Log Printer Invalid Memory Image', 'LP004407', '1', '1', '1', '1', '0', '0'),
    ('303', 'LP004408', 'Log Printer Image Not Found', 'LP004408', '1', '1', '1', '1', '0', '0'),
    ('304', 'LP004409', 'Log Printer Unsupported Character Set', 'LP004409', '1', '1', '1', '1', '0', '0'),
    ('305', 'LP004410', 'Log Printer Unknown Command', 'LP004410', '1', '1', '1', '1', '0', '0'),
    ('306', 'LP004411', 'Log Printer Software Error', 'LP004411', '1', '1', '1', '1', '0', '0'),
    ('307', 'LP004900', 'Log Printer Hardware OK', 'LP004900', '1', '1', '1', '1', '0', '0'),
    ('308', 'NW000000', 'Communication with terminal has been established', 'NW000000', '1', '1', '1', '1', '0', '0'),
    ('309', 'NW000001', 'Cannot communicate with terminal', 'NW000001', '1', '1', '1', '1', '0', '0'),
    ('310', 'RF002701', 'RfId Hardware OK', 'RF002701', '1', '1', '1', '1', '0', '0'),
    ('311', 'RF002702', 'RfId Software OK', 'RF002702', '1', '1', '1', '1', '0', '0'),
    ('312', 'RF002703', 'RfId Unknown error', 'RF002703', '1', '1', '1', '1', '0', '0'),
    ('313', 'RF002704', 'RfId Software error', 'RF002704', '1', '1', '1', '1', '0', '0'),
    ('314', 'RF002705', 'RfId Communication Error', 'RF002705', '1', '1', '1', '1', '0', '0'),
    ('315', 'RF002706', 'RfId Hardware error', 'RF002706', '1', '1', '1', '1', '0', '0'),
    ('316', 'RF002707', 'RfId Write protected tag memory', 'RF002707', '1', '1', '1', '1', '0', '0'),
    ('317', 'RF002708', 'RfId Device Busy', 'RF002708', '1', '1', '1', '1', '0', '0'),
    ('318', 'RF002709', 'RfId Errors in reading or writing card', 'RF002709', '1', '1', '1', '1', '0', '0'),
    ('319', 'RF0027OK', 'RfId Device ой', 'RF0027OK', '1', '1', '1', '1', '0', '0'),
    ('320', 'RP001000', 'Receipt Printer Hardware OK', 'RP001000', '1', '1', '1', '1', '0', '0'),
    ('321', 'RP001001', 'Receipt Printer End of paper', 'RP001001', '1', '1', '1', '1', '0', '0'),
    ('322', 'RP001002', 'Receipt Printer No Communication', 'RP001002', '1', '1', '1', '1', '0', '0'),
    ('323', 'RP001003', 'Receipt Printer HeadUp Error', 'RP001003', '1', '1', '1', '1', '0', '0'),
    ('324', 'RP001005', 'Receipt Printer Cover Opened', 'RP001005', '1', '1', '1', '1', '0', '0'),
    ('325', 'RP001006', 'Receipt Printer Spooling', 'RP001006', '1', '1', '1', '1', '0', '0'),
    ('326', 'RP001007', 'Receipt Printer Force pickup after cut', 'RP001007', '1', '1', '1', '1', '0', '0'),
    ('327', 'RP001009', 'Receipt Printer Head Temperature Error', 'RP001009', '1', '1', '1', '1', '0', '0'),
    ('328', 'RP0010OK', 'Receipt Printer Device OK', 'RP0010OK', '1', '1', '1', '1', '0', '0'),
    ('329', 'RP001100', 'Receipt Printer Paper OK', 'RP001100', '1', '1', '1', '1', '0', '0'),
    ('330', 'RP001101', 'Receipt Printer Hardware Error', 'RP001101', '1', '1', '1', '1', '0', '0'),
    ('331', 'RP001102', 'Receipt Printer Near End of paper', 'RP001102', '1', '1', '1', '1', '0', '0'),
    ('332', 'RP001103', 'Receipt Printer Paper Jam Error', 'RP001103', '1', '1', '1', '1', '0', '0'),
    ('333', 'RP001104', 'Receipt Printer Paper In output', 'RP001104', '1', '1', '1', '1', '0', '0'),
    ('334', 'RP001105', 'Receipt Printer Notch found', 'RP001105', '1', '1', '1', '1', '0', '0'),
    ('335', 'RP001400', 'Receipt Printer Software OK', 'RP001400', '1', '1', '1', '1', '0', '0'),
    ('336', 'RP001402', 'Receipt Printer Device Busy', 'RP001402', '1', '1', '1', '1', '0', '0'),
    ('337', 'RP001404', 'Receipt Printer Cutter Error', 'RP001404', '1', '1', '1', '1', '0', '0'),
    ('338', 'RP001407', 'Receipt Printer Invalid Memory Image', 'RP001407', '1', '1', '1', '1', '0', '0'),
    ('339', 'RP001410', 'Receipt Printer Unknown Command', 'RP001410', '1', '1', '1', '1', '0', '0'),
    ('340', 'RP001411', 'Device is offline', 'RP001411', '1', '1', '1', '1', '0', '0'),
    ('341', 'RP001420', 'Receipt Printer Software Error', 'RP001420', '1', '1', '1', '1', '0', '0'),
    ('342', 'SE000000', 'Sensors Hardware OK', 'SE005501', '1', '1', '1', '1', '0', '0'),
    ('343', 'SE000001', 'Sensors Hardware Error', 'SE005502', '1', '1', '1', '1', '0', '0'),
    ('344', 'SE000002', 'Sensors Door 1 Openned', 'SE000002', '1', '1', '1', '1', '0', '0'),
    ('345', 'SE000003', 'Sensors Door 1 Closed', 'SE000003', '1', '1', '1', '1', '0', '0'),
    ('346', 'SE000004', 'Sensors Door 2 Openned', 'SE000004', '1', '1', '1', '1', '0', '0'),
    ('347', 'SE000005', 'Sensors Door 2 Closed', 'SE000005', '1', '1', '1', '1', '0', '0'),
    ('348', 'SE000006', 'Sensors Door 3 Openned', 'SE000006', '1', '1', '1', '1', '0', '0'),
    ('349', 'SE000007', 'Sensors Door 3 Closed', 'SE000007', '1', '1', '1', '1', '0', '0'),
    ('350', 'SE000008', 'Sensors Presence On', 'SE000008', '1', '1', '1', '1', '0', '0'),
    ('351', 'SE000009', 'Sensors Presence Off', 'SE000009', '1', '1', '1', '1', '0', '0'),
    ('352', 'SE000011', 'Coin Cashbox In', 'SE000011', '1', '1', '1', '1', '0', '0'),
    ('353', 'SE000012', 'Coin Cashbox Out', 'SE000012', '1', '1', '1', '1', '0', '0'),
    ('354', 'SE005501', 'Sensors Hardware OK', 'SE005501', '1', '1', '1', '1', '0', '0'),
    ('355', 'SE005502', 'Sensors Hardware Error', 'SE005502', '1', '1', '1', '1', '0', '0'),
    ('356', 'SE005503', 'Sensors No communication', 'SE005503', '1', '1', '1', '1', '0', '0'),
    ('357', 'SE005516', 'Sensors Door 1 Status Unknown', 'SE005516', '1', '1', '1', '1', '0', '0'),
    ('358', 'SE005517', 'Sensors Door 2 Status Unknown', 'SE005517', '1', '1', '1', '1', '0', '0'),
    ('359', 'SE005518', 'Sensors Door 3 Status Unknown', 'SE005518', '1', '1', '1', '1', '0', '0'),
    ('360', 'SE005519', 'Sensors Door 4 Status Unknown', 'SE005519', '1', '1', '1', '1', '0', '0'),
    ('361', 'SE005520', 'Sensors Door 5 Status Unknown', 'SE005520', '1', '1', '1', '1', '0', '0'),
    ('362', 'SE005522', 'Sensors Door 4 Opened', 'SE005522', '1', '1', '1', '1', '0', '0'),
    ('363', 'SE005523', 'Sensors Door 4 Closed', 'SE005523', '1', '1', '1', '1', '0', '0'),
    ('364', 'SE005524', 'Sensors Door 5 Opened', 'SE005524', '1', '1', '1', '1', '0', '0'),
    ('365', 'SE005525', 'Sensors Door 5 Closed', 'SE005525', '1', '1', '1', '1', '0', '0'),
    ('366', 'SE005528', 'Coin Cashbox Status Unknown', 'SE005528', '1', '1', '1', '1', '0', '0'),
    ('367', 'SE005550', 'Sensors Jam Condition within the processing module', 'SE005550', '1', '1', '1', '1', '0', '0'),
    ('368', 'SE005551', 'Sensors Hardware Warning', 'SE005551', '1', '1', '1', '1', '0', '0'),
    ('369', 'SE005552', 'Sensors Software Error', 'SE005552', '1', '1', '1', '1', '0', '0'),
    ('370', 'SE005553', 'Sensors Device is busy', 'SE005553', '1', '1', '1', '1', '0', '0'),
    ('371', 'SE005554', 'Sensors Software OK', 'SE005554', '1', '1', '1', '1', '0', '0'),
    ('372', 'SE005555', 'Document Box (retract) near full', 'SE005555', '1', '1', '1', '1', '0', '0'),
    ('373', 'SE005556', 'Document box (retract) full', 'SE005556', '1', '1', '1', '1', '0', '0'),
    ('374', 'SE005557', 'Document box (retract) OK', 'SE005557', '1', '1', '1', '1', '0', '0'),
    ('375', 'SE0055OK', 'Sensors All OK', 'SE0055OK', '1', '1', '1', '1', '0', '0'),
    ('376', 'SP000001', 'No communication with the device', 'SP000001', '1', '1', '1', '1', '0', '0'),
    ('377', 'SP000002', 'Software Error', 'SP000002', '1', '1', '1', '1', '0', '0'),
    ('378', 'SP0000OK', 'Signature Pad is OK', 'SP0000OK', '1', '1', '1', '1', '0', '0'),
    ('379', 'TP0000OK', 'Ticket Printer all OK', 'TP0000OK', '1', '1', '1', '1', '0', '0'),
    ('380', 'TP000220', 'New Ticket Issued', 'TP000220', '1', '1', '1', '1', '0', '0'),
    ('381', 'TP001500', 'Ticket Printer Hardware OK', 'TP001500', '1', '1', '1', '1', '0', '0'),
    ('382', 'TP001501', 'Ticket Printer Hardware Error', 'TP001501', '1', '1', '1', '1', '0', '0'),
    ('383', 'TP001600', 'Ticket Printer Paper OK', 'TP001600', '1', '1', '1', '1', '0', '0'),
    ('384', 'TP001601', 'Ticket Printer End of Paper', 'TP001601', '1', '1', '1', '1', '0', '0'),
    ('385', 'TP001602', 'Ticket Printer Paper Near End', 'TP001602', '1', '1', '1', '1', '0', '0'),
    ('386', 'TP001603', 'Ticket Printer Paper Jam', 'TP001603', '1', '1', '1', '1', '0', '0'),
    ('387', 'UPS003000', 'UPS Power ON', 'UPS003000', '1', '1', '1', '1', '0', '0'),
    ('388', 'UPS003001', 'UPS Power Off', 'UPS003001', '1', '1', '1', '1', '0', '0'),
    ('389', 'UPS003002', 'UPS Software OK', 'UPS003002', '1', '1', '1', '1', '0', '0'),
    ('390', 'UPS003003', 'UPS Software Error', 'UPS003003', '1', '1', '1', '1', '0', '0'),
    ('391', 'UPS003004', 'UPS Battery OK', 'UPS003004', '1', '1', '1', '1', '0', '0'),
    ('392', 'UPS0030OK', 'UPS Device OK', 'UPS0030OK', '1', '1', '1', '1', '0', '0'),
    ('393', 'UPS003100', 'UPS Hardware OK', 'UPS003100', '1', '1', '1', '1', '0', '0'),
    ('394', 'UPS003101', 'UPS Hardware Error', 'UPS003101', '1', '1', '1', '1', '0', '0'),
    ('395', 'UPS003102', 'UPS Communication Error', 'UPS003102', '1', '1', '1', '1', '0', '0'),
    ('396', 'UPS003103', 'UPS Status not defined', 'UPS003103', '1', '1', '1', '1', '0', '0'),
    ('397', 'UPS003104', 'UPS Battery Low', 'UPS003104', '1', '1', '1', '1', '0', '0'),
    ('398', 'UPS003105', 'UPS Stand by mode', 'UPS003105', '1', '1', '1', '1', '0', '0');


	set @id =1
select @count=count(*) from @tableTCMessageCatalogueMapping
while @id<=@count
begin
		select @code=[GlobalCode] from @tableTCMessageCatalogueMapping where id=@id
		select @id2=id from @tableTCGlobalMessages where [GlobalCode]=@code
		update @tableTCMessageCatalogueMapping set GlobalMessageId=@id2 where id=@id
		set @id=@id+1
end


SET IDENTITY_INSERT dbo.tblTCMessageCatalogueMapping ON; 
insert into tblTCMessageCatalogueMapping ([Id]
      ,[OriginalCode]
      ,[Description]
      ,[MessageCatalogueId]
      ,[GlobalMessageId]
      ,[AllowDuplicateMsgId]
      ,[IsActive]
      ,[CreatedAt]
      ,[UpdatedAt])  select   [Id] ,[OriginalCode] ,[Description],[MessageCatalogueId] ,[GlobalMessageId],[AllowDuplicateMsg] ,[IsActive] ,[CreatedAt] ,[UpdatedAt]from @tableTCMessageCatalogueMapping


	  select @maxid=max(Id)+1 from tblTCMessageCatalogueMapping
DBCC CHECKIDENT (tblTCMessageCatalogueMapping, RESEED, @maxid)

	  SET IDENTITY_INSERT dbo.tblTCMessageCatalogueMapping OFF; 


/**************************************************************
		   tblTCMessageCloseBy
  **************************************************************/
use [TotalCare]
--SET IDENTITY_INSERT dbo.[tblTCMessageCloseBy] ON;        >>---->  Table 'dbo.tblTCMessageCloseBy' does not have the identity property. Cannot perform SET operation.  ??????

DECLARE @CL nvarchar(max)

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000100'
set @CL='AP000101, 78,AP000178, AP000199, ECB6CNT, AP000102'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP0000OK'
set @CL='AP000199'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000104'
set @CL='AP000104'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000201'
set @CL='AP000201'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000202'
set @CL='AP000202'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000203'
set @CL='AP000203'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000204'
set @CL='AP000204'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000205'
set @CL='AP000205'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000206'
set @CL='AP000206'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000207'
set @CL='AP000207'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000209'
set @CL='AP000209'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000210'
set @CL='AP000210'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 


select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000211'
set @CL='AP000211'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000211'
set @CL='AP000219, AP000217'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP000229'
set @CL='AP000228'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 


select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BA000009'
set @CL='BA000101, BA000102, BA000103, BA000104'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BA000100'
set @CL='BA000101, BA000102, BA000103, BA000104'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BA000200'
set @CL='BA000201'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BA010000'
set @CL='BA010001, BA010002, BA010003, BA010004'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BA010100'
set @CL='BA010101, BA010102, BA010103, BA010104'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BA010200'
set @CL='BA010103'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 


select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BD000900'
set @CL='BD000901'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 


select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BR0000OK'
set @CL='BR002101, BR002201, BR002301, BR002401, BR002501'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BR002100'
set @CL='BR002101'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BR002200'
set @CL='BR002201'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BR002300'
set @CL='BR002301'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BR002400'
set @CL='BR002401'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BR002500'
set @CL='BR002501'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 


select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='CA000009'
set @CL='CA000001, CA000006'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='CA0000OK'
set @CL='CA000001, CA000006, CA000101, CA000102'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 


select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='CD000000'
set @CL='CD000001, CD000002, CD000003, CD000004, CD000005, CD000007'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='CD000100'
set @CL='CD000101, CD000102, CD000103, CD000104'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='CD000200'
set @CL='CD000201, CD000202, CD000203, CD000204'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='CD000300'
set @CL='CD000301, CD000302, CD000303, CD000304'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='CD000400'
set @CL='CD000401, CD000402, CD000403, CD000404'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='CD000500'
set @CL='CD000501, CD000502, CD000503, CD000504'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='CM007000'
set @CL='CM007001, CM007002'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DIYARAPPOK'
set @CL='1'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DP003500'
set @CL='DP003501, DP003502, DP003603'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DP003505'
set @CL='DP003506'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DP003507'
set @CL='DP003508'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DP003700'
set @CL='DP003701, DP003702'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DP003703'
set @CL='DP003704, DP003705'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DP003706'
set @CL='DP003707, DP003708'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DP003709'
set @CL='DP003710, DP003711'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DP003712'
set @CL='DP003713, DP003714'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DP003715'
set @CL='DP003716, DP003717'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DP003800'
set @CL='DP003801, DP003802'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DP003900'
set @CL='DP003511'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='EMV00000011'
set @CL='EMV00000010'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='EMV00000012'
set @CL='EMV00000013'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='EMV0012000'
set @CL='EMV0012001'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='IS007004'
set @CL='IS007000, IS007001, IS007002, IS007003'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='IS007050'
set @CL='IS007051'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='LP004100'
set @CL='LP004101, LP004102, LP004103'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='LP004200'
set @CL='LP004201, LP004202'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='LP004300'
set @CL='LP004301, LP004302'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='LP004400'
set @CL='LP004411'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='NW000000'
set @CL='NW000001'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='RF0027OK'
set @CL='RF002703, RF002704, RF002705, RF002706, RF002707, RF002708'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='RP001000'
set @CL='RP000102, RP000103, RP000105, RP000106, RP000107, RP000109, RP001103'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='RP001100'
set @CL='RP001101, RP001102, RP001104, RP001105, RP001001'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='RP001400'
set @CL='RP001402, RP001404, RP001407, RP001410, RP001420'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='SE000000'
set @CL='SE000001'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='SE000003'
set @CL='SE000002, SE005516'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='SE000005'
set @CL='SE000004, SE005517'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='SE000007'
set @CL='SE000006'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='SE000011'
set @CL='SE000012, SE005528'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='SE005501'
set @CL='SE005502, SE005550, SE005552, SE005551, SE005553, SE005503'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='SE005523'
set @CL='SE005519, SE005522'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='SE005525'
set @CL='SE005520, SE005524'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='SE005554'
set @CL='SE005552'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='SE005557'
set @CL='SE005556, SE005555'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='SP0000OK'
set @CL='SP000001, SP000002'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='TP0000OK'
set @CL='TP001501, TP001601, TP001602, TP001603'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='TP001500'
set @CL='TP001501'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='TP001600'
set @CL='TP001601, TP001602, TP001603'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='UPS003000'
set @CL='UPS003001'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='UPS003002'
set @CL='UPS003003'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='UPS003004'
set @CL='UPS003104'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='UPS003100'
set @CL='UPS003101, UPS003102, UPS003103, UPS003104, UPS003105'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='AP0ALLOK'
set @CL='DP003502,BD000000,BD000018,CD000302,IS007004,CR005006,BA000003,CR005011,AP000202,78,CD000401,CR005008,RP001411,RP001420,UPS0030OK,LP004409,DP003501,DP003900,DIYARAPPOK,UPS003103,SE005518,BA000015,CD000200,BD000001,BD000017,AP000210,AP000220,SE005555,CD000400,CD000000,AP000219,SE005550,DP003602,BD000201,BA000101,CD000008,CM007002,AP000102,CR005105,RF002705,SP0000OK,RP001006,CD000203,LP004102,LP004405,SE000002,EMV0012000,CD000301,RP001007,DP003510,CA000000,CD000201,IS007055,TP001603,BA000011,RF002701,BA000009,BD000100,SE005502,LP004402,BA000012,LP0040OK,SE000008,CD000504,CR005009,DP003500,BR002201,BD000302,LP004302,SE005523,RP001002,BD000014,DP003712,BA000004,CD000102,CR005204,DP003703,LP004003,IS007002,LP004408,AP000206,BD000019,CD000006,LP004411,RP001001,BA010005,CD000500,BA010003,IS007050,LP004200,BA010102,LP004407,SE005525,DP003603,CD0000OK,BD000404,BA000020,CR005004,BD000009,DP003700,BA010001,SE000004,BD000015,IS007057,BR002301,UPS003001,CRDPENDING,CD000304,BA0100OK,SE005556,SE000003,SE005520,BD0000OK,RP0010OK,AP000199,UPS003101,SE005522,BD000004,BR002101,IS007000,RP001104,BD000902,AP000214,BA000001,CD000001,NW000001,TP001600,BD000006,CR0000OK,BD000011,RP001103,AP000227,LP004104,SE000012,BD000401,BA010004,BD000013,AP000223,RP001102,BR0000OK,UPS003004,SE000007,AP000106,LP004006,AP000104,CD000303,BA000016,CR005108,LP004005,BR002500,BD000202,BR002501,LP004410,BA000201,AP000216,LP004007,DP003507,CR005007,AP0000OK,300,LP004301,AP000105,DP003705,DP003508,EMV00000010,BD000010,DP003902,AP000217,DP003701,CD000300,LP004401,UPS003105,IS007056,RP001000,BA000102,BR002100,SP000002,AP000103,DP003716,DP003711,BA010201,CD000402,BD000900,AP000101,SE005554,TP001500,LP004400,RF0027OK,LP004900,SE005551,BA010002,DP003717,DP003509,TP001501,CR005001,CD000103,AP000215,BA000002,TP0000OK,LP004103,CA000001,AP000201,SE000005,DP003710,ECB6SUSPNA,DP003707,AP000221,AP000107,SE005516,CM007000,LP004406,AP000200,DP003704,LP004101,CR005107,UPS003002,IS007003,AP000212,AP000213,DP003709,BR002400,BR002200,AP000222,RP001005,AP000178,BA000200,BD000200,CD000002,CD000501,UPS003003,BA000006,CM007001,DP003801,CD000101,TP001601,DP003702,SE005557,TP001602,AP000100,BD000300,IS007001,EMV0012001,BA000014,RF002706,ECB6SUSPACC,SE005501,LP004001,SE000000,AP000218,CR005005,BA000000,RP001407,SE000009,BD000002,DP003802,AP000209,BD000303,LP004009,BA010200,AP000203,BD000003,LP004004,BA000008,DP003800,BD000007,CR005102,LP004404,BD000102,DP003715,BD000304,CD000202,BA000103,BD000901,BA000010,NW000000,AP000204,BA010000,RP001105,BA010103,BD000012,SE005528,DP003714,SE0055OK,BD000016,CD000502,BD000008,APTC0000,LP004403,RP001400,CA000009,BD000400,CD000100,LP004202,ECB6CNT,LP004201,CD000104,CD000403,BR002401,CD000503,CR005106,CA000006,CA000102,UPS003102,RP001009,DP003708,TP000220,BA000005,CD000004,RF002707,RF002702,CR005003,IS0000OK,SE000001,CR005203,DP003505,EMV00000011,UPS003104,BA010100,BA0000OK,CD000007,CR005109,LP004100,CR005010,DP003506,SE005517,BD001000,RP001410,BD000402,CD000404,AP000208,BA010104,BA010101,BD000403,RP001100,CR005202,SE005519,RP001003,BA000018,UPS003000,AP000205,CA000101,BA000100,RP001404,CD000204,SE005552,LP004008,BD000301,LP004105,SE000011,BD000103,BA000017,AP000207,AP000211,BD000101,LP004300,AP0ALLOK,BD000104,LP004002,DP003601,DP003600,DP003706,BD000204,BR002300,CR005104,SE005503,UPS003100,SP000001,BA000007,CD000005,BD000005,BD000203,BA000104,CR005103,DIYARAPPERROR,RF002703,DP003713,SE000006,RP001402,RF002704,SE005553,DP003950,DP003511,RF002709,CA0000OK,CD000003,BA000013,RP001101,RF002708,IS007051'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BA000000'
set @CL='BA000018,BA000014,BA000013,BA000008,BA000016,BA000020,BA000017,BA000015,BA000003,BA000002,BA000201,BA000006,BA000012,BA000011,BA000001,BA000007'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BA0000OK'
set @CL='BA000102,BA000103,BA000003,BA000101,BA000002,BA000201,BA000104,BA000006'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BA0100OK'
set @CL='BA010002,BA010104,BA010003,BA010201,BA010102,BA010103,BA010001,BA010101'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BD000000'
set @CL='BD000013,BD000003,BD000902,BD000002,BD000008,BD000016,BD000017,BD000009,BD000015,BD000011,BD000014,BD000005,BD000001,BD000006,BD000007,BD000004,BD000010,BD000018,BD000019'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='BD0000OK'
set @CL='BD000301,BD000304,BD000302,BD000403,BD000202,BD000008,BD000002,BD000104,BD000009,BD000102,BD000404,BD000005,BD000401,BD000303,BD000203,BD000103,BD000201,BD000001,BD000006,BD000101,BD000402,BD000018,BD000019,BD000204'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='CD0000OK'
set @CL='CD000502,CD000400,CD000300,CD000401,CD000404,CD000500,CD000402,CD000000,CD000005,CD000501,CD000004,CD000003,CD000504,CD000203,CD000302,CD000304,CD000204,CD000101,CD000403,CD000103,CD000503,CD000201,CD000104,CD000102,CD000100,CD000303,CD000200,CD000202,CD000002,CD000301,CD000008'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='CR0000OK'
set @CL='CR005006,CR005202,CR005204,CR005104,CR005011,CR005005,CR005109,CR005102,CR005105,CR005003,CR005010,CR005004,CR005108,CR005203,CR005007,CR005009,CR005103,CR005008,CR005107'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='CR005001'
set @CL='CR005006,CR005202,CR005204,CR005104,CR005011,CR005005,CR005109,CR005102,CR005105,CR005003,CR005010,CR005004,CR005108,CR005203,CR005007,CR005009,CR005103,CR005008,CR005107'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DP003600'
set @CL='DP003711,DP003714,DP003701,DP003705,DP003601,DP003708,DP003713,DP003602,DP003716,DP003710,DP003702,DP003717,DP003704'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='DP003950'
set @CL='DP003505,DP003603,DP003501,DP003801,DP003602,DP003509,DP003902,DP003510,DP003502,DP003802,DP003601'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='IS0000OK'
set @CL='IS007003,IS007002,IS007055,IS007051,IS007000,IS007001'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='LP0040OK'
set @CL='LP004403,LP004009,LP004006,LP004408,LP004409,LP004406,LP004005,LP004104,LP004008,LP004003,LP004401,LP004405,LP004410,LP004007,LP004407,LP004105,LP004404,LP004002,LP004004,LP004402'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='RP0010OK'
set @CL='RP001003,RP001006,RP001411,RP001102,RP001404,RP001002,RP001104,RP001007,RP001105,RP001101,RP001410,RP001402,RP001407,RP001103,RP001009,RP001001'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='SE0055OK'
set @CL='SE005502,SE005550,SE005552,SE005551,SE005553,SE000004,SE005555,SE005503,SE000006,SE000001'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 

select @Id=id from tblTCMessageCatalogueMapping where OriginalCode ='UPS0030OK'
set @CL='UPS003103,UPS003101,13,UPS003102,UPS003003,UPS003104,UPS003001,UPS003105'
INSERT INTO [dbo].[tblTCMessageCloseBy]([OriginalCodeId],[CloseOriginalCodeId],[IsActive],[CreatedAt],[UpdatedAt],[Id])  select @Id, id, 1, 0, 0, isnull(( select max(isnull([Id],0))  from [tblTCMessageCloseBy] ),0) + ( ROW_NUMBER() over (order by [Id]) ) from tblTCMessageCatalogueMapping where OriginalCode in (SELECT Trim(value) FROM STRING_SPLIT( @CL, ',')) 


--select @maxid=max(Id)+1 from [tblTCMessageCloseBy]
--DBCC CHECKIDENT ([tblTCMessageCloseBy], RESEED, @maxid)

--SET IDENTITY_INSERT dbo.[tblTCMessageCloseBy] OFF; 


/**************************************************************
				 SET IDENTITY_INSERT  OFF
**************************************************************/
use [CommonFoundation]
SET IDENTITY_INSERT dbo.[tblCommonMachineFamilies] OFF; 
SET IDENTITY_INSERT dbo.[tblCommonPeripherals] off; 
SET IDENTITY_INSERT dbo.[tblCommonPeripheralsTypes] OFF; 
SET IDENTITY_INSERT dbo.tblCommonMachineModels OFF; 
SET IDENTITY_INSERT dbo.[tblCommonMachineModelPeripherals] OFF; 
SET IDENTITY_INSERT dbo.[tblCommonPeripheralsTypes] OFF;
SET IDENTITY_INSERT dbo.tblCommonContactTypes OFF; 
use [TotalCare]
SET IDENTITY_INSERT dbo.[tblTCGlobalCategories] OFF; 
SET IDENTITY_INSERT dbo.[tblTCMessageCatalogues] OFF; 
SET IDENTITY_INSERT dbo.[tblTCGlobalMessages] OFF; 
SET IDENTITY_INSERT dbo.tblTCMessageCatalogueMapping OFF; 
--SET IDENTITY_INSERT dbo.[tblTCMessageCloseBy] OFF; 




print ''
print '>>>>>>>>> REQUIRE IIS RESTART <<<<<<<<<<<<<'
print ''



-- no locale:   tblTCGlobalMessages


--- SELECT *  FROM [CommonFoundation].[dbo].[tblCommonLocalizations] where ScreenId=8 and IsConfigurationalData=1