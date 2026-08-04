using System.Collections.Generic;

namespace TestPlugin.PickUP
{
    /// <summary>
    /// The Order Extension Model
    /// </summary>
    public class OrderExtModel:OrderModel
    {
        /// <summary>
        /// List of OrderPaymentTypeExtModel
        /// </summary>
        public List<OrderPaymentTypeExtModel> PaymentTypes { get; set; }
     
    }
}
