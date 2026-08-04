using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class AlertUserEntity:CustomBaseEntity
    {
        public long AlertId { get; set; }
        public long UserId { get; set; }

        public AlertEntity Alert { get; set; }
    }
}
