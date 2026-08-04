#nullable disable

namespace CF.TransactionServer.Domain.Entities
{
    public partial class TlfEntity
    {
        public decimal Serialnum { get; set; }
        public string Branch { get; set; }
        public string ApsNumber { get; set; }
        public int? RcvNumber { get; set; }
        public int? TransactionNumber { get; set; }
        public string AccountNumber { get; set; }
        public string AccountType { get; set; }
        public string ApsTime { get; set; }
        public string ApsDate { get; set; }
        public string ApsGmtTime { get; set; }
        public string ApsGmtDate { get; set; }
        public string LocalTime { get; set; }
        public string LocalDate { get; set; }
        public string MsgType { get; set; }
        public decimal? Amount { get; set; }
        public string CurrencyType { get; set; }
        public string ApsStatus { get; set; }
        public byte? MsgStatus { get; set; }
        public string CardExpiration { get; set; }
        public string CardTrack2 { get; set; }
        public string CardTrack3 { get; set; }
        public string InstitutionCode { get; set; }
        public byte? Serverid { get; set; }
        public byte? BalanceStatus { get; set; }
        public string BalanceTime { get; set; }
        public string BalanceDate { get; set; }
        public byte TransferToHistory { get; set; }
        public string PostDate { get; set; }
        public string ActualPostDate { get; set; }
        public string FacpDate { get; set; }
        public string FapsTimestamp { get; set; }
        public string ProcessingCode { get; set; }
        public string BillInvoice { get; set; }
        public string OwnerPhone { get; set; }
        public string CashingPeriod { get; set; }
        public string Filler1 { get; set; }
        public int? Filler2 { get; set; }
        public int? Filler3 { get; set; }
        public decimal? Filler4 { get; set; }
        public string Tun { get; set; }
        public string AttachedCardNumber { get; set; }
        public string Remarks { get; set; }
        public string ReturnedErrorCode { get; set; }
        public int? PaymentMethod { get; set; }
        public string EmvCardNumber { get; set; }
        public int? EmvCardStatus { get; set; }
    }
}
