using System;

namespace CF.TotalCare.Api.Models
{
    public class UptimePerDayModel
    {
        public DateTime Date { get; set; }

        public string ExpectedOperationTime { get; set; }

        public string ActualOperationTime { get; set; }

        public double Uptime { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoint code.
        /// </summary>
        public string Code { get; set; }
    }
}
