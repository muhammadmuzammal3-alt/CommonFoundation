using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class ServiceRulesMessageCodesModel
    {
        public string RuleName { get; set; }

        public string? Description { get; set; }

        public short MessageRelation { get; set; }

        public List<string> MessageCodes { get; set; }
    }
}
