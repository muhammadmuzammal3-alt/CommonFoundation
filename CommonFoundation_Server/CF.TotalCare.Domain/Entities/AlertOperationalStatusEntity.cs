using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class AlertOperationalStatusEntity : CustomBaseEntity
    {
        public long AlertId { get; set; }
        public long OperationalStatusId { get; set; }

        public AlertEntity Alert { get; set; }
        public OperationalStatusEntity OperationalStatus { get; set; }

    }
}
