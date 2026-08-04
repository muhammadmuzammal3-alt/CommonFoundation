using System;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class ServiceNameDateModel
    {
        public string ServiceName { get; set; }
        
        public List<DatePlusReturnModel> SubRows { get; set; }

        public double Availability { get; set; } = 100.0;
    }
}
