using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TransactionServer.Domain.Entities
{
    public class OrderPaymentTypeEntity
    {
        /// <summary>
        /// DB Id
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Orders.Id Orders.Id external key
        /// </summary>
        public Guid OrderId { get; set; }

        /// <summary>
        /// Type of the payment [Cash=0,Card=1]
        /// </summary>
        public int OrderPaymentType { get; set; }

        /// <summary>
        /// Total amount (Actual) of payment type. Ex: 20€ cash, 15€ card
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Currency. ex: euro, dollar,...
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// additional card info (only if OrderPaymentType  cash)
        /// </summary>
        public string CardInfo { get; set; }

        /// <summary>
        /// Create Time
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// Concurrency index
        /// </summary>
        [MaxLength(100)]
        public string CreateUser { get; set; }

        /// <summary>
        /// Update Time
        /// </summary>
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// Update User
        /// </summary>
        [MaxLength(100)] 
        public string UpdateUser { get; set; }

        /// <summary>
        /// Concurrency index
        /// </summary>
        public long Concurrent { get; set; }

        /// <summary>
        /// Order
        /// </summary>
        public virtual OrderEntity Order { get; set; }
    }
}
