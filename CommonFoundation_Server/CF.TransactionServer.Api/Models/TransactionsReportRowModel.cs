namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// TransactionsReportRowModel
    /// </summary>
    public class TransactionsReportRowModel : BaseReportRowModel
    {
        /// <summary>
        /// Gets or sets Network
        /// </summary>
        public string Network 
            => RowType == GetDataRowType() ? ServicePointCode : (RowType == GetSubTotalRowType() ? LocationCode : nameof(Network));

        /// <summary>
        /// Gets or sets LocationCode
        /// </summary>
        public string LocationCode { get; set; }

        /// <summary>
        /// Gets or sets ServicePointCode
        /// </summary>
        public string ServicePointCode { get; set; }

        /// <summary>
        /// Gets or sets TotalDeliveredTransactions
        /// </summary>
        public int TotalDeliveredTransactions => PrepaidTransactions + PaymentTransactions;

        /// <summary>
        /// Gets or sets PrepaidTransactions
        /// </summary>
        public int PrepaidTransactions { get; set; }

        /// <summary>
        /// Gets or sets PaymentTransactions
        /// </summary>
        public int PaymentTransactions { get; set; }

        /// <summary>
        /// Gets or sets CashTransactions
        /// </summary>
        public int CashTransactions { get; set; }

        /// <summary>
        /// Gets or sets CollectedByCash
        /// </summary>
        public decimal CollectedByCash { get; set; }

        /// <summary>
        /// Gets or sets CardTransactions
        /// </summary>
        public int CardTransactions { get; set; }

        /// <summary>
        /// Gets or sets CollectedByCard
        /// </summary>
        public decimal CollectedByCard { get; set; }

        /// <summary>
        /// Gets or sets Clone
        /// </summary>
        public TransactionsReportRowModel Clone() => MemberwiseClone() as TransactionsReportRowModel;
    }
}
