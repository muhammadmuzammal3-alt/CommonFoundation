using System.Collections.Generic;

namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// DailyRequestedTransactionsModel
    /// </summary>
    public class DailyRequestedTransactionsModel : TransactionReportBaseModel
    {
        /// <summary>
        /// Get or Set OrderStatuses.
        /// </summary>
        public List<int> OrderStatuses { get; set; }
    }
}
