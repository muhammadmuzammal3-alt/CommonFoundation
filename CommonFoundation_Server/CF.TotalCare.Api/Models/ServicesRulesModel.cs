using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class ServicesRulesModel
    {
        [StringLength(500)]
        public string RuleName { get; set; }

        public string? Description { get; set; }

        public short MessageRelation { get; set; }

        public List<long> MessagesIds { get; set; }

        public List<long> MessageCategoriesIds { get; set; }
    }
}
