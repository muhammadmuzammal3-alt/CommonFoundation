using System;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class DatePlusReturnModel
    {
        public DateTime Date { get; set; }

        public List<ServicePointAvailibalityMessagesModel> SubRows { get; set; }

        public double Availability { get; set; } = 100.0;
    }
}
