using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ConsoleGlobalMessageMappingEntity: CustomBaseEntity
    {
        public long ConsoleId { get; set; }
        public long GlobalMessageId { get; set; }

        public ConsoleEntity Console { get; set; }
        public GlobalMessageEntity GlobalMessage { get; set; }
    }
}
