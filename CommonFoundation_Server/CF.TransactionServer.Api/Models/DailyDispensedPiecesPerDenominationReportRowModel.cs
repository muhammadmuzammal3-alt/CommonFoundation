using System.Collections.Generic;

namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// DailyDispensedPiecesPerDenominationReportRow Model
    /// </summary>
    public class DailyDispensedPiecesPerDenominationReportRowModel : BaseReportRowModel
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
        /// Get or Set DenoItems
        /// </summary>
        public Dictionary<string, int> DenominationItems { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// Get or Set Get or Set LocationCode
        /// </summary>
        /// <returns></returns>
        public DailyDispensedPiecesPerDenominationReportRowModel Clone()
        {
            var model = MemberwiseClone() as DailyDispensedPiecesPerDenominationReportRowModel;
            model.DenominationItems = new Dictionary<string, int>();
            foreach (var item in DenominationItems)
            {
                model.DenominationItems.Add(item.Key, item.Value);
            }
            return model;
        }
    }
}
