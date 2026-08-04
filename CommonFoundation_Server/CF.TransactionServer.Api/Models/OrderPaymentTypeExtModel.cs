using System.Collections.Generic;

namespace TestPlugin.PickUP
{
    /// <summary>
    /// The Order Payment Type Extension Model
    /// </summary>
    public class OrderPaymentTypeExtModel: OrderPaymentTypeModel
    {
        /// <summary>
        /// cashed-in analysis per denomination (only if OrderPaymentType = cash)
        /// </summary>
        public List<CashInModel> CashIns { get; set; }

        /// <summary>
        /// cashed-out analysis per denomination (only if OrderPaymentType = cash)
        /// </summary>
        public List<CashOutModel> CashOuts { get; set; }

        /// <summary>
        /// The list of changes imbalances (only if OrderPaymentType = cash)
        /// </summary>
        public List<OrderImbalance> Imbalances { get; set; }
    }
}
