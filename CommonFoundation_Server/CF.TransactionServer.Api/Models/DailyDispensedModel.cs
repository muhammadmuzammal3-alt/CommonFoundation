using System.Collections.Generic;

namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// Daily Dispensed Model
    /// </summary>
    public class DailyDispensedModel : TransactionReportBaseModel
    {
        /// <summary>
        /// CashOutType
        /// </summary>
        public List<string> CashOutType { get; set; }
    }
}
