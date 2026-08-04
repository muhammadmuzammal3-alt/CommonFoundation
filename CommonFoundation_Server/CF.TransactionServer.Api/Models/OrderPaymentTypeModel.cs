using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TestPlugin.PickUP
{
    /// <summary>
    /// describes a way (cash, card,...) a customer has payed for his order
    /// </summary>
    public class OrderPaymentTypeModel : BasicModel
    {

        /// <summary>
        /// Orders.Id Orders.Id external key
        /// </summary>
        /// 
        [Required]
        public Guid OrderId { get; set; }

        /// <summary>
        /// Type of the payment [Cash=0,Card=1]
        /// </summary>
        /// 
        [Required]
        public int OrderPaymentType { get; set; }

        /// <summary>
        /// Total amount (Actual) of payment type. Ex: 20€ cash, 15€ card
        /// </summary>
        /// 
        [Required]
        public decimal Amount { get; set; }

        /// <summary>
        /// Currency. ex: euro, dollar,...
        /// </summary>
        /// 
        public string Currency { get; set; }

        /// <summary>
        /// additional card info (only if OrderPaymentType  cash)
        /// </summary>
        /// 
        public string CardInfo { get; set; }
    }
}
