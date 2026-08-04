using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class ServiceUptimePerDayModel
    {

        public string ServiceName { get; set; }

        public string ExpectedOperationTime { get; set; }

        public string ActualOperationTime { get; set; }

        public double Uptime { get; set; }

        public List<ServiceUptimePerDayModel> SubRows { get; set; } = null;

    }
}
