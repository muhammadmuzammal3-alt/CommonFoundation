using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ServicesRulesMessagesEntity : CustomBaseEntity
    {
        public long RuleId { get; set; }

        public virtual ServicesRulesEntity Rule { get; set; }

        public long MessageId { get; set; }

        public virtual GlobalMessageEntity Message { get; set; }
    }
}
