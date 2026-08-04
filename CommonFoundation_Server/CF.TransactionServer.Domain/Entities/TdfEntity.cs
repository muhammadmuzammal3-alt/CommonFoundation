#nullable disable

namespace CF.TransactionServer.Domain.Entities
{
    public partial class TdfEntity
    {
        public int Id { get; set; }
        public string NameDesc { get; set; }
        public string Branch { get; set; }
        public string ApsNumber { get; set; }
        public string IpAddr { get; set; }
        public string ComputerName { get; set; }
        public int IpPort { get; set; }
        public int SocketHandler { get; set; }
        public byte StationStatus { get; set; }
        public byte StationEnable { get; set; }
        public byte Serverid { get; set; }
        public string StationOwner { get; set; }
        public string StationCity { get; set; }
        public string StationState { get; set; }
        public string StationCountry { get; set; }
        public string FullApsclientName { get; set; }
        public string DebitAccount { get; set; }
        public string Narrative { get; set; }
        public string CommissionTime { get; set; }
        public string CurrBusinessDate { get; set; }
        public string NextBusinessDate { get; set; }
        public string Changetime { get; set; }
        public string BusinessDateStamp { get; set; }
        public string ConfigurationPath { get; set; }
        public string ClientKey { get; set; }
        public string Filler1 { get; set; }
        public int? Filler2 { get; set; }
        public int? Filler3 { get; set; }
        public decimal? Filler4 { get; set; }
        public int? ClientType { get; set; }
        public byte? RuntimeServerid { get; set; }
        public string ClientModel { get; set; }
        public int? PopularProfileCode { get; set; }
        public string BinTimestamp { get; set; }
        public int? InstallationProfileCode { get; set; }
        public string ProductConfigTimestamp { get; set; }
        public string PopularTimestamp { get; set; }
        public int? Ecb6Enabled { get; set; }
        public int? CardPaymentEnabled { get; set; }
        public string EmvCloseBatch { get; set; }
        public int? ReceiptWidth { get; set; }
        public string Future1 { get; set; }
        public string Future2 { get; set; }
        public string Future3 { get; set; }
        public string Future4 { get; set; }
        public string Future5 { get; set; }
        public int? Flg1 { get; set; }
        public int? Flg2 { get; set; }
        public int? Flg3 { get; set; }
        public int? Flg4 { get; set; }
        public int? Flg5 { get; set; }
        public string TermTid { get; set; }
        public string TermMid { get; set; }
        public int? InstallmentsEnabled { get; set; }
        public int? AuthenticationProfileEnable { get; set; }
        public int? AuthenticationProfileCode { get; set; }
    }
}
