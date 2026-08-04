using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ConsoleOperationalStatusMappingEntity : CustomBaseEntity
    {
        public long ConsoleId { get; set; }
        public long OperationalStatusId { get; set; }

        public ConsoleEntity Console { get; set; }
        public OperationalStatusEntity OperationalStatus { get; set; }

    }
}
