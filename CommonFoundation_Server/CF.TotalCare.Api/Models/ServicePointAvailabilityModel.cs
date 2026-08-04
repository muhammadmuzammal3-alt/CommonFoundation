using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class ServicePointAvailabilityModel
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public List<ServiceNameDateModel> SubRows { get; set; }

        public double Availability { get; set; } = 100.0;
    }
}
