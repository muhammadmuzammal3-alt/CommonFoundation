using System.Collections.Generic;

namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// CardPaymentModel
    /// </summary>
    public class CardPaymentModel : TransactionReportBaseModel
    {
        /// <summary>
        ///  Gets or sets the Cards.
        /// </summary>
        public List<string>? Cards { get; set; }
    }
}
