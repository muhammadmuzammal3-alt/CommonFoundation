using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TransactionServer.Domain.Entities
{
    public class OrderImbalanceEntity
    {
        /// <summary>
        /// DB Id
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Orders.Id external key
        /// </summary>
        /// 
        public Guid OrderId { get; set; }

        /// <summary>
        /// Concurrency index
        /// </summary>
        /// 
        public long Concurrent { get; set; }

        /// <summary>
        /// PaymentType.Id external key
        /// </summary>
        /// 
        public Guid PaymentTypeId { get; set; }

        /// <summary>
        /// Amount  did not returned to customer by kiosk
        /// </summary>
        /// 
        public decimal Amount { get; set; }

        /// <summary>
        /// Reason of Imbalance [IncompletePayment=1, UnableToDispense = 2, UnableToDispenseWithError = 3,ChangesRetracted =4 ]
        /// </summary>
        /// 
        public int ImbalanceType { get; set; }

        /// <summary>
        /// Create Time
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// Create User
        /// </summary>
        /// 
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

        public virtual OrderEntity Order { get; set; }
        public virtual OrderPaymentTypeEntity OrderPaymentType { get; set; }
    }
}
