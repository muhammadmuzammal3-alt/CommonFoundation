using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class AlertGlobalCategoryEntity : CustomBaseEntity
    {
        public long AlertId { get; set; }
        public long GlobalCategoryId { get; set; }

        public AlertEntity Alert { get; set; }
        public GlobalCategoryEntity GlobalCategory { get; set; }
    }
}
