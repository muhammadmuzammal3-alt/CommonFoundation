using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class ServiceUptimeRequestModel: ServicePointUptimeRequestModel
    {
        public List<int> ServiceIds { get; set; }
    }
}
