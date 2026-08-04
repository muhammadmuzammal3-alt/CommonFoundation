using CF.TotalCare.Domain.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class ServicesRuleModel
    {
        public long Id { get; set; }

        [StringLength(500)]
        public string RuleName { get; set; }

        public string? Description { get; set; }

        public short MessageRelation { get; set; }

        public List<GlobalMessagesModel> Messages { get; set; }

        public List<GlobalCategoryModel> MessageCategories { get; set; }
    }
}
