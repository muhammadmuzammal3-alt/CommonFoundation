using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ServicesRulesEntity : CustomBaseEntity
    {
        [StringLength(500)]
        public string RuleName { get; set; }

        public string? Description { get; set; }

        public long ServicesId { get; set; }

        public short MessageRelation { get; set; }

        public virtual ServicesEntity Services { get; set; }

        public virtual ICollection<ServicesRulesMessageCategoriesEntity> tblTCServicesRulesMessageCategories { get; set; }

        public virtual ICollection<ServicesRulesMessagesEntity> tblTCServicesRulesMessages { get; set; }
    }
}
