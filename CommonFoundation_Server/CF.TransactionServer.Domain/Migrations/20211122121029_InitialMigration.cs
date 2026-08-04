using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TransactionServer.Domain.Migrations
{
    public partial class InitialMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BANK_PRODUCTS",
                columns: table => new
                {
                    PRODUCTCODE = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: false),
                    PARENTPRODUCT = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: true),
                    ENG_DESCRIPTION = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    GR_DESCRIPTION = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    APSONLINE_CODE = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true),
                    EXTERNAL_PROD_CODE = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    ENABLE_PAYMENT = table.Column<int>(type: "int", nullable: true),
                    CARD_PAYMENT_ENABLE = table.Column<int>(type: "int", nullable: true),
                    ON_US = table.Column<int>(type: "int", nullable: true),
                    NOT_ON_US = table.Column<int>(type: "int", nullable: true),
                    MULTI_PAYMENT = table.Column<int>(type: "int", nullable: true),
                    MENU_PLACE = table.Column<int>(type: "int", nullable: true),
                    ACCEPT_ALL_AMOUNT = table.Column<int>(type: "int", nullable: true),
                    BARCODE_CHECK_DIGIT_AMOUNT = table.Column<int>(type: "int", nullable: true),
                    ECB_PRODUCT_ENABLED = table.Column<int>(type: "int", nullable: true),
                    SOURCE_TID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    SOURCE_MID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    TERM_TID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    TERM_MID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    MINI_INSTALLMENTS_AMOUNT = table.Column<int>(type: "int", nullable: true),
                    COMPANY_ID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    COMPANY_NAME = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    PAYMENT_CODE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    FLG1 = table.Column<int>(type: "int", nullable: true),
                    FLG2 = table.Column<int>(type: "int", nullable: true),
                    FLG3 = table.Column<int>(type: "int", nullable: true),
                    FLG4 = table.Column<int>(type: "int", nullable: true),
                    FLG5 = table.Column<int>(type: "int", nullable: true),
                    FLG6 = table.Column<int>(type: "int", nullable: true),
                    FLG7 = table.Column<int>(type: "int", nullable: true),
                    RI_ENABLED = table.Column<int>(type: "int", nullable: true),
                    RI_MIN_AMOUNT = table.Column<int>(type: "int", nullable: true),
                    RI_MAX_AMOUNT = table.Column<int>(type: "int", nullable: true),
                    RI_PAYMENT_CODE_STANDARD = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    RI_COMMISSION_FLG = table.Column<int>(type: "int", nullable: true),
                    RI_EN_RECEIPT = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    RI_GR_RECEIPT = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    RI_EN_SCREEN = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    RI_GR_SCREEN = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    RI_BARCODE_FLG = table.Column<int>(type: "int", nullable: true),
                    RI_ROUNDING_FLG = table.Column<int>(type: "int", nullable: true),
                    RI_PAYMENT_METHOD = table.Column<int>(type: "int", nullable: true),
                    RI_COMMISSION = table.Column<int>(type: "int", nullable: true),
                    RI_COMMISSION_FOR_CARD = table.Column<int>(type: "int", nullable: true),
                    RI_CARDTYPE = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: true),
                    RI_TID = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    RI_MID = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    RI_NUM_OF_INSTALLMENTS_TEXT = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    RI_INSTALL_MIN_AMOUNT = table.Column<int>(type: "int", nullable: true),
                    RI_UPDATED_FILE = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    RI_TIMESTAMP = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    RI_DCT_ONLINE = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BANK_PRODUCTS", x => x.PRODUCTCODE);
                });

            migrationBuilder.CreateTable(
                name: "HOSTQ",
                columns: table => new
                {
                    SERIALNUM = table.Column<decimal>(type: "decimal(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BRANCH = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: true),
                    APS_NUMBER = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: true),
                    RCV_NUMBER = table.Column<int>(type: "int", nullable: true),
                    TRANSACTION_NUMBER = table.Column<int>(type: "int", nullable: true),
                    ACCOUNT_NUMBER = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    ACCOUNT_TYPE = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true),
                    APS_TIME = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true),
                    APS_DATE = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true),
                    APS_GMT_TIME = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true),
                    APS_GMT_DATE = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true),
                    LOCAL_TIME = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true),
                    LOCAL_DATE = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true),
                    MSG_TYPE = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    CURRENCY_TYPE = table.Column<string>(type: "varchar(3)", unicode: false, maxLength: 3, nullable: true),
                    APS_STATUS = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: true, defaultValueSql: "((0))"),
                    MSG_STATUS = table.Column<byte>(type: "tinyint", nullable: true),
                    CARD_EXPIRATION = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: true),
                    CARD_TRACK2 = table.Column<string>(type: "varchar(37)", unicode: false, maxLength: 37, nullable: true, defaultValueSql: "('')"),
                    CARD_TRACK3 = table.Column<string>(type: "varchar(104)", unicode: false, maxLength: 104, nullable: true, defaultValueSql: "('')"),
                    INSTITUTION_CODE = table.Column<string>(type: "varchar(11)", unicode: false, maxLength: 11, nullable: true),
                    SERVERID = table.Column<byte>(type: "tinyint", nullable: true),
                    TLF_SERIALNUM = table.Column<decimal>(type: "decimal(28,0)", nullable: false),
                    POST_DATE = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true),
                    ACTUAL_POST_DATE = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true),
                    TRANSFER_TO_HISTORY = table.Column<byte>(type: "tinyint", nullable: false),
                    FACP_DATE = table.Column<string>(type: "char(8)", unicode: false, fixedLength: true, maxLength: 8, nullable: true, defaultValueSql: "('')"),
                    FAPS_TIMESTAMP = table.Column<string>(type: "varchar(14)", unicode: false, maxLength: 14, nullable: true, defaultValueSql: "('')"),
                    PROCESSING_CODE = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true, defaultValueSql: "('')"),
                    BILL_INVOICE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValueSql: "('')"),
                    OWNER_PHONE = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true, defaultValueSql: "('')"),
                    CASHING_PERIOD = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValueSql: "('')"),
                    FILLER1 = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValueSql: "('')"),
                    FILLER2 = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))"),
                    FILLER3 = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))"),
                    FILLER4 = table.Column<decimal>(type: "decimal(18,3)", nullable: true, defaultValueSql: "((0))"),
                    TUN = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValueSql: "('')"),
                    ATTACHED_CARD_NUMBER = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true, defaultValueSql: "('')"),
                    REMARKS = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValueSql: "('')"),
                    RETURNED_ERROR_CODE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValueSql: "('0000')"),
                    PAYMENT_METHOD = table.Column<int>(type: "int", nullable: true),
                    EMV_CARD_NUMBER = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    EMV_CARD_STATUS = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "TDF",
                columns: table => new
                {
                    NAME_DESC = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    BRANCH = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: false),
                    APS_NUMBER = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: false),
                    IP_ADDR = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: false),
                    COMPUTER_NAME = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    IP_PORT = table.Column<int>(type: "int", nullable: false),
                    SOCKET_HANDLER = table.Column<int>(type: "int", nullable: false),
                    STATION_STATUS = table.Column<byte>(type: "tinyint", nullable: false),
                    STATION_ENABLE = table.Column<byte>(type: "tinyint", nullable: false, defaultValueSql: "((1))"),
                    SERVERID = table.Column<byte>(type: "tinyint", nullable: false),
                    STATION_OWNER = table.Column<string>(type: "varchar(22)", unicode: false, maxLength: 22, nullable: true, defaultValueSql: "('First Data Hellas')"),
                    STATION_CITY = table.Column<string>(type: "varchar(14)", unicode: false, maxLength: 14, nullable: true),
                    STATION_STATE = table.Column<string>(type: "varchar(3)", unicode: false, maxLength: 3, nullable: true, defaultValueSql: "('01')"),
                    STATION_COUNTRY = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: true, defaultValueSql: "('GR')"),
                    FULL_APSCLIENT_NAME = table.Column<string>(type: "char(8)", unicode: false, fixedLength: true, maxLength: 8, nullable: true),
                    DEBIT_ACCOUNT = table.Column<string>(type: "varchar(16)", unicode: false, maxLength: 16, nullable: true, defaultValueSql: "('')"),
                    NARRATIVE = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true, defaultValueSql: "('')"),
                    COMMISSION_TIME = table.Column<string>(type: "varchar(14)", unicode: false, maxLength: 14, nullable: true, defaultValueSql: "('19700101000000')"),
                    CURR_BUSINESS_DATE = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true, defaultValueSql: "('19700101')"),
                    NEXT_BUSINESS_DATE = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true, defaultValueSql: "('19700101')"),
                    CHANGETIME = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: true, defaultValueSql: "('1500')"),
                    BUSINESS_DATE_STAMP = table.Column<string>(type: "varchar(14)", unicode: false, maxLength: 14, nullable: true, defaultValueSql: "('00000000000000')"),
                    CONFIGURATION_PATH = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true, defaultValueSql: "('')"),
                    CLIENT_KEY = table.Column<string>(type: "varchar(45)", unicode: false, maxLength: 45, nullable: true, defaultValueSql: "('')"),
                    FILLER1 = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValueSql: "('')"),
                    FILLER2 = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))"),
                    FILLER3 = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))"),
                    FILLER4 = table.Column<decimal>(type: "decimal(18,3)", nullable: true, defaultValueSql: "((0))"),
                    CLIENT_TYPE = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))"),
                    RUNTIME_SERVERID = table.Column<byte>(type: "tinyint", nullable: true),
                    CLIENT_MODEL = table.Column<string>(type: "varchar(3)", unicode: false, maxLength: 3, nullable: true),
                    POPULAR_PROFILE_CODE = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))"),
                    BIN_TIMESTAMP = table.Column<string>(type: "varchar(14)", unicode: false, maxLength: 14, nullable: true),
                    INSTALLATION_PROFILE_CODE = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))"),
                    PRODUCT_CONFIG_TIMESTAMP = table.Column<string>(type: "varchar(14)", unicode: false, maxLength: 14, nullable: true),
                    POPULAR_TIMESTAMP = table.Column<string>(type: "varchar(14)", unicode: false, maxLength: 14, nullable: true),
                    ECB6_ENABLED = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((1))"),
                    CARD_PAYMENT_ENABLED = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))"),
                    EMV_CLOSE_BATCH = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: true),
                    RECEIPT_WIDTH = table.Column<int>(type: "int", nullable: true),
                    FUTURE1 = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    FUTURE2 = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    FUTURE3 = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    FUTURE4 = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    FUTURE5 = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    FLG1 = table.Column<int>(type: "int", nullable: true),
                    FLG2 = table.Column<int>(type: "int", nullable: true),
                    FLG3 = table.Column<int>(type: "int", nullable: true),
                    FLG4 = table.Column<int>(type: "int", nullable: true),
                    FLG5 = table.Column<int>(type: "int", nullable: true),
                    TERM_TID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    TERM_MID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    INSTALLMENTS_ENABLED = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))"),
                    AUTHENTICATION_PROFILE_ENABLE = table.Column<int>(type: "int", nullable: true),
                    AUTHENTICATION_PROFILE_CODE = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "TLF",
                columns: table => new
                {
                    SERIALNUM = table.Column<decimal>(type: "decimal(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BRANCH = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: true),
                    APS_NUMBER = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: true),
                    RCV_NUMBER = table.Column<int>(type: "int", nullable: true),
                    TRANSACTION_NUMBER = table.Column<int>(type: "int", nullable: true),
                    ACCOUNT_NUMBER = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    ACCOUNT_TYPE = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true),
                    APS_TIME = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true),
                    APS_DATE = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true),
                    APS_GMT_TIME = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true),
                    APS_GMT_DATE = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true),
                    LOCAL_TIME = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true),
                    LOCAL_DATE = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true),
                    MSG_TYPE = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: true),
                    AMOUNT = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    CURRENCY_TYPE = table.Column<string>(type: "varchar(3)", unicode: false, maxLength: 3, nullable: true),
                    APS_STATUS = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: true, defaultValueSql: "((0))"),
                    MSG_STATUS = table.Column<byte>(type: "tinyint", nullable: true),
                    CARD_EXPIRATION = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: true),
                    CARD_TRACK2 = table.Column<string>(type: "varchar(37)", unicode: false, maxLength: 37, nullable: true, defaultValueSql: "('')"),
                    CARD_TRACK3 = table.Column<string>(type: "varchar(104)", unicode: false, maxLength: 104, nullable: true, defaultValueSql: "('')"),
                    INSTITUTION_CODE = table.Column<string>(type: "varchar(11)", unicode: false, maxLength: 11, nullable: true),
                    SERVERID = table.Column<byte>(type: "tinyint", nullable: true),
                    BALANCE_STATUS = table.Column<byte>(type: "tinyint", nullable: true, defaultValueSql: "((0))"),
                    BALANCE_TIME = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true, defaultValueSql: "('')"),
                    BALANCE_DATE = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true, defaultValueSql: "('')"),
                    TRANSFER_TO_HISTORY = table.Column<byte>(type: "tinyint", nullable: false),
                    POST_DATE = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true),
                    ACTUAL_POST_DATE = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true),
                    FACP_DATE = table.Column<string>(type: "char(8)", unicode: false, fixedLength: true, maxLength: 8, nullable: true, defaultValueSql: "('')"),
                    FAPS_TIMESTAMP = table.Column<string>(type: "varchar(14)", unicode: false, maxLength: 14, nullable: true, defaultValueSql: "('')"),
                    PROCESSING_CODE = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: true, defaultValueSql: "('')"),
                    BILL_INVOICE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValueSql: "('')"),
                    OWNER_PHONE = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true, defaultValueSql: "('')"),
                    CASHING_PERIOD = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValueSql: "('')"),
                    FILLER1 = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValueSql: "('')"),
                    FILLER2 = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))"),
                    FILLER3 = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))"),
                    FILLER4 = table.Column<decimal>(type: "decimal(18,3)", nullable: true, defaultValueSql: "((0))"),
                    TUN = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValueSql: "('')"),
                    ATTACHED_CARD_NUMBER = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true, defaultValueSql: "('')"),
                    REMARKS = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValueSql: "('')"),
                    RETURNED_ERROR_CODE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValueSql: "('0000')"),
                    PAYMENT_METHOD = table.Column<int>(type: "int", nullable: true),
                    EMV_CARD_NUMBER = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    EMV_CARD_STATUS = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BANK_PRODUCTS");

            migrationBuilder.DropTable(
                name: "HOSTQ");

            migrationBuilder.DropTable(
                name: "TDF");

            migrationBuilder.DropTable(
                name: "TLF");
        }
    }
}
