using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class TotalCareConsoleServicePointEntity : CustomBaseEntity
    {
        public long ConsoleId { get; set; }
        public long ServicePointId { get; set; }
        public virtual ConsoleEntity Console { get; set; }
    }
}
