using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class AlertMessageSeverityEntity : CustomBaseEntity
    {
        public long SeverityId { get; set; }
        public long AlertId { get; set; }

        public AlertEntity Alert { get; set; }
        public SeverityEntity Severity { get; set; }
    }
}
