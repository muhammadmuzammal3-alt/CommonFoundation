using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ServicesEntity : CustomBaseEntity
    {
        [StringLength(200)]
        public string ServiceName { get; set; }

        public string? Description { get; set; }

        public int? WorkingScheduleId { get; set; }

        public virtual ICollection<ServicesServicePointsEntity> tblTCServicesServicePoints { get; set; }

        public virtual ICollection<ServicesServicePointGroupsEntity> tblTCServicesServicePointGroups { get; set; }

        public virtual ICollection<ServicesRulesEntity> tblTCServicesRules { get; set; }

        public virtual ICollection<ServiceDownEntity> ServiceDowns { get; set; }
    }
}
