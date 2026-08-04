using CF.Shared.Models.Models;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class ServiceAvailabilityUptimeModel
    {
        public long ServiceId { get; set; }

        public string ServiceName { get; set; }

        public string ExpectedOperationTime { get; set; }

        public string ActualOperationTime { get; set; }

        public double Uptime { get; set; }

        /// <summary>
        /// Gets or sets the working schedule.
        /// </summary>
        public WorkingScheduleReadModel WorkingSchedule { get; set; } = new()
        {
            Name = ""
        };

        public List<ServiceAvailabilityModel> SubRows { get; set; }
    }
}
