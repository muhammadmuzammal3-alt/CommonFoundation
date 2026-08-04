using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class ServicePointUptimeRequestModel: ServicePointUptimeRequestBaseModel
    {

        public List<int> OrganizationIds { get; set; }

        public List<long> ServicePointIds { get; set; }

        public List<int> ServicePointGroupIds { get; set; }
    }
}
