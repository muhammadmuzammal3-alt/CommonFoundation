using System;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class ServicePointServiceUptimePerDayModel
    {
        public DateTime Date { get; set; }

        public List<ServiceUptimePerDayModel> SubRows { get; set; }
    }
}
