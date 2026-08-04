using System.Collections.Generic;

namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// TransactionReportBaseModel
    /// </summary>
    public class TransactionReportBaseModel : DateTimeFilterModel
    {
        /// <summary>
        ///  Gets or sets the LocationCodes.
        /// </summary>
        public List<string>? LocationCodes { get; set; }

        /// <summary>
        ///  Gets or sets the ServicePointCodes.
        /// </summary>
        public List<string>? ServicePointCodes { get; set; }
    }
}
