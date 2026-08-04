using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TransactionServer.Domain.Entities
{
    public class OrderStatusRequestEntity
    {
        public string OrderId { get; set; }
        public string PickupCode { get; set; }
        public int OrderIdentification { get; set; }
        public virtual OrderEntity Order { get; set; }
    }
}
