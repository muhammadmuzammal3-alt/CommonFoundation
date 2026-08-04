#nullable disable

namespace CF.TransactionServer.Domain.Entities
{
    public partial class BankProductEntity
    {
        public string Productcode { get; set; }
        public string Parentproduct { get; set; }
        public string EngDescription { get; set; }
        public string GrDescription { get; set; }
        public string ApsonlineCode { get; set; }
        public string ExternalProdCode { get; set; }
        public int? EnablePayment { get; set; }
        public int? CardPaymentEnable { get; set; }
        public int? OnUs { get; set; }
        public int? NotOnUs { get; set; }
        public int? MultiPayment { get; set; }
        public int? MenuPlace { get; set; }
        public int? AcceptAllAmount { get; set; }
        public int? BarcodeCheckDigitAmount { get; set; }
        public int? EcbProductEnabled { get; set; }
        public string SourceTid { get; set; }
        public string SourceMid { get; set; }
        public string TermTid { get; set; }
        public string TermMid { get; set; }
        public int? MiniInstallmentsAmount { get; set; }
        public string CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string PaymentCode { get; set; }
        public int? Flg1 { get; set; }
        public int? Flg2 { get; set; }
        public int? Flg3 { get; set; }
        public int? Flg4 { get; set; }
        public int? Flg5 { get; set; }
        public int? Flg6 { get; set; }
        public int? Flg7 { get; set; }
        public int? RiEnabled { get; set; }
        public int? RiMinAmount { get; set; }
        public int? RiMaxAmount { get; set; }
        public string RiPaymentCodeStandard { get; set; }
        public int? RiCommissionFlg { get; set; }
        public string RiEnReceipt { get; set; }
        public string RiGrReceipt { get; set; }
        public string RiEnScreen { get; set; }
        public string RiGrScreen { get; set; }
        public int? RiBarcodeFlg { get; set; }
        public int? RiRoundingFlg { get; set; }
        public int? RiPaymentMethod { get; set; }
        public int? RiCommission { get; set; }
        public int? RiCommissionForCard { get; set; }
        public string RiCardtype { get; set; }
        public string RiTid { get; set; }
        public string RiMid { get; set; }
        public string RiNumOfInstallmentsText { get; set; }
        public int? RiInstallMinAmount { get; set; }
        public string RiUpdatedFile { get; set; }
        public string RiTimestamp { get; set; }
        public int? RiDctOnline { get; set; }
    }
}
