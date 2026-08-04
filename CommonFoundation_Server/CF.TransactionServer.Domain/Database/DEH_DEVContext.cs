using CF.TransactionServer.Domain.Entities;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace CF.TransactionServer.Domain.Database
{
    /// <summary>
    /// The database context.
    /// </summary>
    public partial class DEH_DEVContext : DbContext
    {
        public DEH_DEVContext(DbContextOptions<DEH_DEVContext> options)
            : base(options)
        {
            ChangeTracker.LazyLoadingEnabled = false;
        }

        public virtual DbSet<BankProductEntity> BankProducts { get; set; }
        public virtual DbSet<HostqEntity> Hostqs { get; set; }
        public virtual DbSet<TdfEntity> Tdfs { get; set; }
        public virtual DbSet<TlfEntity> Tlves { get; set; }
        public virtual DbSet<OrderEntity> Orders { get; set; }
        public virtual DbSet<CashInEntity> OrdersCashIn { get; set; }
        public virtual DbSet<CashOutEntity> OrdersCashOut { get; set; }
        public virtual DbSet<OrderImbalanceEntity> OrderImbalance { get; set; }
        public virtual DbSet<OrderPaymentTypeEntity> OrderPaymentType { get; set; }
        public virtual DbSet<OrderStatusResponseEntity> OrderStatusResponse { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderEntity>(entity => entity.ToTable("SMOrders"));

            modelBuilder.Entity<CashInEntity>(entity => entity.ToTable("SMCashIns"));

            modelBuilder.Entity<OrderPaymentTypeEntity>(entity => entity.ToTable("SMOrderPaymentTypes"));

            modelBuilder.Entity<CashOutEntity>(entity => entity.ToTable("SMCashOuts"));

            modelBuilder.Entity<OrderImbalanceEntity>(entity => entity.ToTable("SMImbalances"));

            modelBuilder.Entity<OrderPaymentTypeEntity>(entity =>
            {
                entity.Property(e => e.Currency).HasMaxLength(50);
                entity.Property(e => e.CardInfo).HasMaxLength(50);
            });
            modelBuilder.Entity<OrderEntity>(entity =>
            {
                entity.Property(e => e.OrderId).HasMaxLength(50);
                entity.Property(e => e.PickupCode).HasMaxLength(50);
                entity.Property(e => e.CustomerName).HasMaxLength(50);
                entity.Property(e => e.Mobile).HasMaxLength(50);  
                entity.Property(e => e.ServicePointCode).HasMaxLength(50);
                entity.Property(e => e.LocationCode).HasMaxLength(50);
                entity.Property(e => e.DeliveredByUser).HasMaxLength(50);
            });

            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<BankProductEntity>(entity =>
            {
                entity.HasKey(e => e.Productcode);

                entity.ToTable("BANK_PRODUCTS");

                entity.Property(e => e.Productcode)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("PRODUCTCODE");

                entity.Property(e => e.AcceptAllAmount).HasColumnName("ACCEPT_ALL_AMOUNT");

                entity.Property(e => e.ApsonlineCode)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("APSONLINE_CODE");

                entity.Property(e => e.BarcodeCheckDigitAmount).HasColumnName("BARCODE_CHECK_DIGIT_AMOUNT");

                entity.Property(e => e.CardPaymentEnable).HasColumnName("CARD_PAYMENT_ENABLE");

                entity.Property(e => e.CompanyId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("COMPANY_ID");

                entity.Property(e => e.CompanyName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("COMPANY_NAME");

                entity.Property(e => e.EcbProductEnabled).HasColumnName("ECB_PRODUCT_ENABLED");

                entity.Property(e => e.EnablePayment).HasColumnName("ENABLE_PAYMENT");

                entity.Property(e => e.EngDescription)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ENG_DESCRIPTION");

                entity.Property(e => e.ExternalProdCode)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("EXTERNAL_PROD_CODE");

                entity.Property(e => e.Flg1).HasColumnName("FLG1");

                entity.Property(e => e.Flg2).HasColumnName("FLG2");

                entity.Property(e => e.Flg3).HasColumnName("FLG3");

                entity.Property(e => e.Flg4).HasColumnName("FLG4");

                entity.Property(e => e.Flg5).HasColumnName("FLG5");

                entity.Property(e => e.Flg6).HasColumnName("FLG6");

                entity.Property(e => e.Flg7).HasColumnName("FLG7");

                entity.Property(e => e.GrDescription)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("GR_DESCRIPTION");

                entity.Property(e => e.MenuPlace).HasColumnName("MENU_PLACE");

                entity.Property(e => e.MiniInstallmentsAmount).HasColumnName("MINI_INSTALLMENTS_AMOUNT");

                entity.Property(e => e.MultiPayment).HasColumnName("MULTI_PAYMENT");

                entity.Property(e => e.NotOnUs).HasColumnName("NOT_ON_US");

                entity.Property(e => e.OnUs).HasColumnName("ON_US");

                entity.Property(e => e.Parentproduct)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PARENTPRODUCT");

                entity.Property(e => e.PaymentCode)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PAYMENT_CODE");

                entity.Property(e => e.RiBarcodeFlg).HasColumnName("RI_BARCODE_FLG");

                entity.Property(e => e.RiCardtype)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("RI_CARDTYPE");

                entity.Property(e => e.RiCommission).HasColumnName("RI_COMMISSION");

                entity.Property(e => e.RiCommissionFlg).HasColumnName("RI_COMMISSION_FLG");

                entity.Property(e => e.RiCommissionForCard).HasColumnName("RI_COMMISSION_FOR_CARD");

                entity.Property(e => e.RiDctOnline)
                    .HasColumnName("RI_DCT_ONLINE")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RiEnReceipt)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("RI_EN_RECEIPT");

                entity.Property(e => e.RiEnScreen)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("RI_EN_SCREEN");

                entity.Property(e => e.RiEnabled).HasColumnName("RI_ENABLED");

                entity.Property(e => e.RiGrReceipt)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("RI_GR_RECEIPT");

                entity.Property(e => e.RiGrScreen)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("RI_GR_SCREEN");

                entity.Property(e => e.RiInstallMinAmount).HasColumnName("RI_INSTALL_MIN_AMOUNT");

                entity.Property(e => e.RiMaxAmount).HasColumnName("RI_MAX_AMOUNT");

                entity.Property(e => e.RiMid)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("RI_MID");

                entity.Property(e => e.RiMinAmount).HasColumnName("RI_MIN_AMOUNT");

                entity.Property(e => e.RiNumOfInstallmentsText)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("RI_NUM_OF_INSTALLMENTS_TEXT");

                entity.Property(e => e.RiPaymentCodeStandard)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("RI_PAYMENT_CODE_STANDARD");

                entity.Property(e => e.RiPaymentMethod).HasColumnName("RI_PAYMENT_METHOD");

                entity.Property(e => e.RiRoundingFlg).HasColumnName("RI_ROUNDING_FLG");

                entity.Property(e => e.RiTid)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("RI_TID");

                entity.Property(e => e.RiTimestamp)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("RI_TIMESTAMP");

                entity.Property(e => e.RiUpdatedFile)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("RI_UPDATED_FILE");

                entity.Property(e => e.SourceMid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SOURCE_MID");

                entity.Property(e => e.SourceTid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SOURCE_TID");

                entity.Property(e => e.TermMid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TERM_MID");

                entity.Property(e => e.TermTid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TERM_TID");
            });

            modelBuilder.Entity<HostqEntity>(entity =>
            {
                entity.HasKey(e => e.Serialnum);

                entity.ToTable("HOSTQ");

                entity.Property(e => e.AccountNumber)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ACCOUNT_NUMBER");

                entity.Property(e => e.AccountType)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("ACCOUNT_TYPE");

                entity.Property(e => e.ActualPostDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("ACTUAL_POST_DATE");

                entity.Property(e => e.Amount)
                    .HasColumnType("decimal(18, 3)")
                    .HasColumnName("AMOUNT");

                entity.Property(e => e.ApsDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("APS_DATE");

                entity.Property(e => e.ApsGmtDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("APS_GMT_DATE");

                entity.Property(e => e.ApsGmtTime)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("APS_GMT_TIME");

                entity.Property(e => e.ApsNumber)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("APS_NUMBER");

                entity.Property(e => e.ApsStatus)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("APS_STATUS")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ApsTime)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("APS_TIME");

                entity.Property(e => e.AttachedCardNumber)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ATTACHED_CARD_NUMBER")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.BillInvoice)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("BILL_INVOICE")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Branch)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH");

                entity.Property(e => e.CardExpiration)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("CARD_EXPIRATION");

                entity.Property(e => e.CardTrack2)
                    .HasMaxLength(37)
                    .IsUnicode(false)
                    .HasColumnName("CARD_TRACK2")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CardTrack3)
                    .HasMaxLength(104)
                    .IsUnicode(false)
                    .HasColumnName("CARD_TRACK3")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CashingPeriod)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CASHING_PERIOD")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CurrencyType)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CURRENCY_TYPE");

                entity.Property(e => e.EmvCardNumber)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("EMV_CARD_NUMBER");

                entity.Property(e => e.EmvCardStatus).HasColumnName("EMV_CARD_STATUS");

                entity.Property(e => e.FacpDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("FACP_DATE")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength(true);

                entity.Property(e => e.FapsTimestamp)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("FAPS_TIMESTAMP")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Filler1)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("FILLER1")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Filler2)
                    .HasColumnName("FILLER2")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Filler3)
                    .HasColumnName("FILLER3")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Filler4)
                    .HasColumnType("decimal(18, 3)")
                    .HasColumnName("FILLER4")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.InstitutionCode)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("INSTITUTION_CODE");

                entity.Property(e => e.LocalDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCAL_DATE");

                entity.Property(e => e.LocalTime)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("LOCAL_TIME");

                entity.Property(e => e.MsgStatus).HasColumnName("MSG_STATUS");

                entity.Property(e => e.MsgType)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("MSG_TYPE");

                entity.Property(e => e.OwnerPhone)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("OWNER_PHONE")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PaymentMethod).HasColumnName("PAYMENT_METHOD");

                entity.Property(e => e.PostDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("POST_DATE");

                entity.Property(e => e.ProcessingCode)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("PROCESSING_CODE")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.RcvNumber).HasColumnName("RCV_NUMBER");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ReturnedErrorCode)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("RETURNED_ERROR_CODE")
                    .HasDefaultValueSql("('0000')");

                entity.Property(e => e.Serialnum)
                    .HasColumnType("decimal(28, 0)")
                    .ValueGeneratedOnAdd()
                    .HasColumnName("SERIALNUM");

                entity.Property(e => e.Serverid).HasColumnName("SERVERID");

                entity.Property(e => e.TlfSerialnum)
                    .HasColumnType("decimal(28, 0)")
                    .HasColumnName("TLF_SERIALNUM");

                entity.Property(e => e.TransactionNumber).HasColumnName("TRANSACTION_NUMBER");

                entity.Property(e => e.TransferToHistory).HasColumnName("TRANSFER_TO_HISTORY");

                entity.Property(e => e.Tun)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TUN")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TdfEntity>(entity =>
            {
                entity.ToTable("TDF");

                entity.Property(e => e.ApsNumber)
                    .IsRequired()
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("APS_NUMBER");

                entity.Property(e => e.AuthenticationProfileCode).HasColumnName("AUTHENTICATION_PROFILE_CODE");

                entity.Property(e => e.AuthenticationProfileEnable).HasColumnName("AUTHENTICATION_PROFILE_ENABLE");

                entity.Property(e => e.BinTimestamp)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("BIN_TIMESTAMP");

                entity.Property(e => e.Branch)
                    .IsRequired()
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH");

                entity.Property(e => e.BusinessDateStamp)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("BUSINESS_DATE_STAMP")
                    .HasDefaultValueSql("('00000000000000')");

                entity.Property(e => e.CardPaymentEnabled)
                    .HasColumnName("CARD_PAYMENT_ENABLED")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Changetime)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("CHANGETIME")
                    .HasDefaultValueSql("('1500')");

                entity.Property(e => e.ClientKey)
                    .HasMaxLength(45)
                    .IsUnicode(false)
                    .HasColumnName("CLIENT_KEY")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ClientModel)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CLIENT_MODEL");

                entity.Property(e => e.ClientType)
                    .HasColumnName("CLIENT_TYPE")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CommissionTime)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("COMMISSION_TIME")
                    .HasDefaultValueSql("('19700101000000')");

                entity.Property(e => e.ComputerName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("COMPUTER_NAME");

                entity.Property(e => e.ConfigurationPath)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("CONFIGURATION_PATH")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CurrBusinessDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("CURR_BUSINESS_DATE")
                    .HasDefaultValueSql("('19700101')");

                entity.Property(e => e.DebitAccount)
                    .HasMaxLength(16)
                    .IsUnicode(false)
                    .HasColumnName("DEBIT_ACCOUNT")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Ecb6Enabled)
                    .HasColumnName("ECB6_ENABLED")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.EmvCloseBatch)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("EMV_CLOSE_BATCH");

                entity.Property(e => e.Filler1)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("FILLER1")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Filler2)
                    .HasColumnName("FILLER2")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Filler3)
                    .HasColumnName("FILLER3")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Filler4)
                    .HasColumnType("decimal(18, 3)")
                    .HasColumnName("FILLER4")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Flg1).HasColumnName("FLG1");

                entity.Property(e => e.Flg2).HasColumnName("FLG2");

                entity.Property(e => e.Flg3).HasColumnName("FLG3");

                entity.Property(e => e.Flg4).HasColumnName("FLG4");

                entity.Property(e => e.Flg5).HasColumnName("FLG5");

                entity.Property(e => e.FullApsclientName)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("FULL_APSCLIENT_NAME")
                    .IsFixedLength(true);

                entity.Property(e => e.Future1)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("FUTURE1");

                entity.Property(e => e.Future2)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("FUTURE2");

                entity.Property(e => e.Future3)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("FUTURE3");

                entity.Property(e => e.Future4)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("FUTURE4");

                entity.Property(e => e.Future5)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("FUTURE5");

                entity.Property(e => e.InstallationProfileCode)
                    .HasColumnName("INSTALLATION_PROFILE_CODE")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.InstallmentsEnabled)
                    .HasColumnName("INSTALLMENTS_ENABLED")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IpAddr)
                    .IsRequired()
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("IP_ADDR");

                entity.Property(e => e.IpPort).HasColumnName("IP_PORT");

                entity.Property(e => e.NameDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("NAME_DESC");

                entity.Property(e => e.Narrative)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("NARRATIVE")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.NextBusinessDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("NEXT_BUSINESS_DATE")
                    .HasDefaultValueSql("('19700101')");

                entity.Property(e => e.PopularProfileCode)
                    .HasColumnName("POPULAR_PROFILE_CODE")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PopularTimestamp)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("POPULAR_TIMESTAMP");

                entity.Property(e => e.ProductConfigTimestamp)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("PRODUCT_CONFIG_TIMESTAMP");

                entity.Property(e => e.ReceiptWidth).HasColumnName("RECEIPT_WIDTH");

                entity.Property(e => e.RuntimeServerid).HasColumnName("RUNTIME_SERVERID");

                entity.Property(e => e.Serverid).HasColumnName("SERVERID");

                entity.Property(e => e.SocketHandler).HasColumnName("SOCKET_HANDLER");

                entity.Property(e => e.StationCity)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("STATION_CITY");

                entity.Property(e => e.StationCountry)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("STATION_COUNTRY")
                    .HasDefaultValueSql("('GR')");

                entity.Property(e => e.StationEnable)
                    .HasColumnName("STATION_ENABLE")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.StationOwner)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("STATION_OWNER")
                    .HasDefaultValueSql("('First Data Hellas')");

                entity.Property(e => e.StationState)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("STATION_STATE")
                    .HasDefaultValueSql("('01')");

                entity.Property(e => e.StationStatus).HasColumnName("STATION_STATUS");

                entity.Property(e => e.TermMid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TERM_MID");

                entity.Property(e => e.TermTid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TERM_TID");
            });

            modelBuilder.Entity<TlfEntity>(entity =>
            {
                entity.HasKey(e => e.Serialnum);

                entity.ToTable("TLF");

                entity.Property(e => e.AccountNumber)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ACCOUNT_NUMBER");

                entity.Property(e => e.AccountType)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("ACCOUNT_TYPE");

                entity.Property(e => e.ActualPostDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("ACTUAL_POST_DATE");

                entity.Property(e => e.Amount)
                    .HasColumnType("decimal(18, 3)")
                    .HasColumnName("AMOUNT");

                entity.Property(e => e.ApsDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("APS_DATE");

                entity.Property(e => e.ApsGmtDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("APS_GMT_DATE");

                entity.Property(e => e.ApsGmtTime)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("APS_GMT_TIME");

                entity.Property(e => e.ApsNumber)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("APS_NUMBER");

                entity.Property(e => e.ApsStatus)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("APS_STATUS")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ApsTime)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("APS_TIME");

                entity.Property(e => e.AttachedCardNumber)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ATTACHED_CARD_NUMBER")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.BalanceDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("BALANCE_DATE")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.BalanceStatus)
                    .HasColumnName("BALANCE_STATUS")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BalanceTime)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("BALANCE_TIME")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.BillInvoice)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("BILL_INVOICE")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Branch)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH");

                entity.Property(e => e.CardExpiration)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("CARD_EXPIRATION");

                entity.Property(e => e.CardTrack2)
                    .HasMaxLength(37)
                    .IsUnicode(false)
                    .HasColumnName("CARD_TRACK2")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CardTrack3)
                    .HasMaxLength(104)
                    .IsUnicode(false)
                    .HasColumnName("CARD_TRACK3")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CashingPeriod)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CASHING_PERIOD")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CurrencyType)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CURRENCY_TYPE");

                entity.Property(e => e.EmvCardNumber)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("EMV_CARD_NUMBER");

                entity.Property(e => e.EmvCardStatus).HasColumnName("EMV_CARD_STATUS");

                entity.Property(e => e.FacpDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("FACP_DATE")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength(true);

                entity.Property(e => e.FapsTimestamp)
                    .HasMaxLength(14)
                    .IsUnicode(false)
                    .HasColumnName("FAPS_TIMESTAMP")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Filler1)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("FILLER1")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Filler2)
                    .HasColumnName("FILLER2")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Filler3)
                    .HasColumnName("FILLER3")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Filler4)
                    .HasColumnType("decimal(18, 3)")
                    .HasColumnName("FILLER4")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.InstitutionCode)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("INSTITUTION_CODE");

                entity.Property(e => e.LocalDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCAL_DATE");

                entity.Property(e => e.LocalTime)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("LOCAL_TIME");

                entity.Property(e => e.MsgStatus).HasColumnName("MSG_STATUS");

                entity.Property(e => e.MsgType)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("MSG_TYPE");

                entity.Property(e => e.OwnerPhone)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("OWNER_PHONE")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PaymentMethod).HasColumnName("PAYMENT_METHOD");

                entity.Property(e => e.PostDate)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("POST_DATE");

                entity.Property(e => e.ProcessingCode)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("PROCESSING_CODE")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.RcvNumber).HasColumnName("RCV_NUMBER");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ReturnedErrorCode)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("RETURNED_ERROR_CODE")
                    .HasDefaultValueSql("('0000')");

                entity.Property(e => e.Serialnum)
                    .HasColumnType("decimal(28, 0)")
                    .ValueGeneratedOnAdd()
                    .HasColumnName("SERIALNUM");

                entity.Property(e => e.Serverid).HasColumnName("SERVERID");

                entity.Property(e => e.TransactionNumber).HasColumnName("TRANSACTION_NUMBER");

                entity.Property(e => e.TransferToHistory).HasColumnName("TRANSFER_TO_HISTORY");

                entity.Property(e => e.Tun)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TUN")
                    .HasDefaultValueSql("('')");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
