using System;
using System.Collections.Generic;

namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// CardPaymentTransactionsReportRowModel
    /// </summary>
    public class CardPaymentTransactionsReportRowModel : BaseReportRowModel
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
        /// Get or Set DeliveredTransactions
        /// </summary>
        public int DeliveredTransactions { get; set; }

        /// <summary>
        /// Get or Set CollectedByCardInTotal
        /// </summary>
        public decimal CollectedByCardInTotal { get; set; }

        /// <summary>
        /// Get or Set DenoItems
        /// </summary>
        public Dictionary<string, decimal> CardValue { get; set; } = new Dictionary<string, decimal>();

        /// <summary>
        /// Get or Set Get or Set LocationCode
        /// </summary>
        /// <returns></returns>
        public CardPaymentTransactionsReportRowModel Clone()
        {
            var model = MemberwiseClone() as CardPaymentTransactionsReportRowModel;
            model.CardValue = new Dictionary<string, decimal>();
            foreach (var item in CardValue)
            {
                model.CardValue.Add(item.Key, item.Value);
            }
            return model;
        } 

    }
}
