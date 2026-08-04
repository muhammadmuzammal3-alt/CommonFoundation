using System;

namespace CF.TotalCare.Api.Models
{
    public class ServicePointAvailibalityMessagesModel
    {
        /// <summary>
        /// Gets or sets the ShortDescription.
        /// </summary>
        public string DowntimeCategory { get; set; } = "";

        /// <summary>
        /// Gets or sets the Global Code.
        /// </summary>
        public string GlobalMessageCode { get; set; } = "";

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string GlobalMessageDescription { get; set; } = "";

        /// <summary>
        /// Gets or sets the event started.
        /// </summary>
        public DateTime ServiceWentDown { get; set; }

        /// <summary>
        /// Gets or sets the event stopped.
        /// </summary>
        public DateTime ServiceRestored { get; set; }

        /// <summary>
        /// Gets or sets the event started.
        /// </summary>
        public string Duration { get; set; }

        public double? Availability { get; set; } = null;
    }
}
