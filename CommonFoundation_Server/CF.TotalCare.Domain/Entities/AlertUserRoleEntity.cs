using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class AlertUserRoleEntity : CustomBaseEntity
    {
        public long AlertId { get; set; }
        public long UserRoleId { get; set; }

        public AlertEntity Alert { get; set; }
    }
}
