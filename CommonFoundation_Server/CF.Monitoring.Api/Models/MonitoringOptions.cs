using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Monitoring.Api.Models
{
    public class MonitoringOptions
    {
        public string ServicesListEndpoint { get; set; }

        public int ConsectiveFailureCount { get; set; }

        public int WaitingTime { get; set; }

        public List<string> EmailRecipient { get; set; }
    }
}
