using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ServicesRulesMessageCategoriesEntity : CustomBaseEntity
    {
        public long RuleId { get; set; }

        public virtual ServicesRulesEntity Rule { get; set; }

        public long MessageCategoryId { get; set; }

        public virtual GlobalCategoryEntity MessageCategory { get; set; }
    }
}
