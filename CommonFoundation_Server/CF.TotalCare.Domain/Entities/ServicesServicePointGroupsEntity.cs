using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ServicesServicePointGroupsEntity : CustomBaseEntity
    {
        public long ServicesId { get; set; }

        public long ServicePointGroupId { get; set; }

        public short IsCritical { get; set; }

        public virtual ServicesEntity Services { get; set; }
    }
}
