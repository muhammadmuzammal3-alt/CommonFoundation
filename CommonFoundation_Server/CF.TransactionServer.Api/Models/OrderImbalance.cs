using System;
using System.ComponentModel.DataAnnotations;

namespace TestPlugin.PickUP
{
    /// <summary>
    /// describe money did not returned to customer by kiosk
    /// </summary>
    public class OrderImbalance: BasicModel
    {

        /// <summary>
        /// Orders.Id external key
        /// </summary>
        /// 
        [Required]
        public Guid OrderId { get; set; }

        /// <summary>
        /// PaymentType.Id external key
        /// </summary>
        /// 
        [Required]
        public Guid PaymentTypeId { get; set; }

        /// <summary>
        /// Amount  did not returned to customer by kiosk
        /// </summary>
        /// 
        [Required]
        public decimal Amount { get; set; }

        /// <summary>
        /// Reason of Imbalance [IncompletePayment=1, UnableToDispense = 2, UnableToDispenseWithError = 3,ChangesRetracted =4 ]
        /// </summary>
        /// 
        [Required]
        public int ImbalanceType { get; set; }
       
    }
}
