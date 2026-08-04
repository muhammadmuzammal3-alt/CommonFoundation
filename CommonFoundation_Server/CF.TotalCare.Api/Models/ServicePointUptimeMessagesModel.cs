using System;

namespace CF.TotalCare.Api.Models
{
    public class ServicePointUptimeMessagesModel
    {
        /// <summary>
        /// Gets or sets the ShortDescription.
        /// </summary>
        public string DowntimeCategory { get; set; }

        /// <summary>
        /// Gets or sets the Global Code.
        /// </summary>
        public string GlobalMessageCode { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string GlobalMessageDescription { get; set; }

        /// <summary>
        /// Gets or sets the TimeOccured.
        /// </summary>
        public DateTime TimeOccurred { get; set; }

        /// <summary>
        /// Gets or sets the event started.
        /// </summary>
        public DateTime DowntimeStart { get; set; }

        /// <summary>
        /// Gets or sets the event stopped.
        /// </summary>
        public DateTime DowntimeEnd { get; set; }

        /// <summary>
        /// Gets or sets the event started.
        /// </summary>
        public TimeSpan Duration { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage Id.
        /// </summary>
        public long GlobalMessageId { get; set; }
    }
}
