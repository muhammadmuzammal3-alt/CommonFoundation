using System;
using System.ComponentModel.DataAnnotations;

namespace TestPlugin.PickUP
{
    /// <summary>
    /// The CashFlowModel for CashIns and CashOuts
    /// </summary>
    public abstract class CashFlowModel: BasicModel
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
        /// Denomination ex: 0.01, 0.5, 2 euros
        /// </summary>
        /// 
        [Required]
        public decimal Denomination { get; set; }

        /// <summary>
        /// Number of banknotes or coins
        /// </summary>
        /// 
        [Required]
        public int Items { get; set; }
       
       
    }
}
