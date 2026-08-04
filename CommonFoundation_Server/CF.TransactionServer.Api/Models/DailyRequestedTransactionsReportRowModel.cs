namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// DailyRequestedTransactionsReportRowModel
    /// </summary>
    public class DailyRequestedTransactionsReportRowModel : BaseReportRowModel
    {
        /// <summary>
        /// Network
        /// </summary>
        public string Network
           => RowType == GetDataRowType() ? ServicePointCode : (RowType == GetSubTotalRowType() ? LocationCode : nameof(Network));

        /// <summary>
        /// Get or Set LocationCode
        /// </summary>
        public string LocationCode { get; set; }

        /// <summary>
        /// Get or Set ServicePointCode
        /// </summary>
        public string ServicePointCode { get; set; }

        /// <summary>
        /// Get or Set Unknown
        /// </summary>
        public int Unknown { get; set; }

        /// <summary>
        /// Get or Set NotProcessed
        /// </summary>
        public int NotProcessed { get; set; }

        /// <summary>
        /// Get or Set InProcess
        /// </summary>
        public int InProcess { get; set; }

        /// <summary>
        /// Get or Set CanceledByUser
        /// </summary>
        public int CanceledByUser { get; set; }

        /// <summary>
        /// Get or Set CanceledByTimeout
        /// </summary>
        public int CanceledByTimeout { get; set; }

        /// <summary>
        /// Get or Set WaitforDelivery
        /// </summary>
        public int WaitForDelivery { get; set; }

        /// <summary>
        /// Get or Set Completed
        /// </summary>
        public int Completed { get; set; }

        /// <summary>
        /// Get or Set Refused
        /// </summary>
        public int Refused { get; set; }

        /// <summary>
        /// Get or Set Get or Set LocationCode
        /// </summary>
        /// <returns></returns>
        public DailyRequestedTransactionsReportRowModel Clone() => MemberwiseClone() as DailyRequestedTransactionsReportRowModel;

    }
}
