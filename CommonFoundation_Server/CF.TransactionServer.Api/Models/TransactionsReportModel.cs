using System.Collections.Generic;

namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// TransactionsReportModel
    /// </summary>
    public class TransactionsReportModel: TransactionReportBaseModel
    {
        /// <summary>
        /// Gets or sets the TransactionType.
        /// </summary>
        public string? TransactionType { get; set; }

        /// <summary>
        /// Gets or sets the PaymentType.
        /// </summary>
        public string? PaymentType { get; set; }
    }
}
