using CF.TransactionServer.Api.Enums;

namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// The transaction search model.
    /// FROM DATE: default today (date format DD/MM/YYYY)
    /// UNTIL DATE: default today(date format DD/MM/YYYY)
    /// STATUS: Single Value Selection List Box | Available Values: SUSPECT, MANUALLY COLSED | Default Value: SUSPECT
    /// </summary>
    public class TransactionSearchModel : DateTimeFilterModel
    {
        /// <summary>
        /// Gets or sets the transaction status.
        /// </summary>
        public TransactionStatusEnum Status { get; set; }
    }
}
