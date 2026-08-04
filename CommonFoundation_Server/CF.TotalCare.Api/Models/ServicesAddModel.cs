using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class ServicesAddModel
    {

        [StringLength(200)]
        public string ServiceName { get; set; }

        public string? Description { get; set; }

        public short IsCritical { get; set; }

        public int? WorkingScheduleId { get; set; }

        public List<long> ServicePointsIds { get; set; }

        public List<long> ServicePointGroupsIds { get; set; }

        public List<ServicesRulesModel> ServicesRules { get; set; }

    }
}
