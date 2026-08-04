using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TransactionServer.Domain.Entities
{
    public class OrderStatusResponseEntity
    {
        public Guid Id { get; set; }
        public int Availability { get; set; }
        public string OrderId { get; set; }
        public decimal CollectableAmount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal VatAmount { get; set; }
        public string CustomerName { get; set; }
        public string Mobile { get; set; }
        public int OrderType { get; set; }
        public string Pin { get; set; }
        public virtual OrderEntity Order { get; set; }
    }
}
