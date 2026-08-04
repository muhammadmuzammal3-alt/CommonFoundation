using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Models
{
    public class ServicePointUptimeModel: ServicePointModel
    {
        public string ExpectedOperationTime { get; set; }

        public string ActualOperationTime { get; set; }

        public double Uptime { get; set; }

        public bool IsAverage { get; set; } = false;

        public OrganizationModel Organization { get; set; }

        public List<ServicePointUptimeModel> SubRows { get; set; } = null;
    }
}
