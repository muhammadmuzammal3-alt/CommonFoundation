using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TransactionServer.Domain.Entities
{
    public class CashOutEntity
    {
        /// <summary>
        /// DB Id
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Orders.Id external key
        /// </summary>
        public Guid OrderId { get; set; }

        /// <summary>
        /// Concurrency index
        /// </summary>
        public long Concurrent { get; set; }

        /// <summary>
        /// PaymentType.Id external key
        /// </summary>
        public Guid PaymentTypeId { get; set; }

        /// <summary>
        /// Denomination ex: 0.01, 0.5, 2 euros
        /// </summary>
        public decimal Denomination { get; set; }

        /// <summary>
        /// Number of banknotes or coins
        /// </summary>
        public int Items { get; set; }

        /// <summary>
        /// Create Time
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// Create User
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
        /// Order
        /// </summary>
        public virtual OrderEntity Order { get; set; }

        /// <summary>
        /// OrderPaymentType
        /// </summary>
        public virtual OrderPaymentTypeEntity OrderPaymentType { get; set; }
    }
}
