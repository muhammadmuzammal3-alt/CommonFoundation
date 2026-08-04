using System.Collections.Generic;

namespace CF.Monitoring.Api.Models
{
    /// <summary>
    /// the result that /healthCheck call returns
    /// </summary>
    public class MonitoringResult
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the total duration.
        /// </summary>
        public string TotalDuration { get; set; }

        /// <summary>
        /// Gets or sets the entries.
        /// </summary>
        public Dictionary<string, MonitoringEntry> Entries { get; set; }

        /// <summary>
        /// Are the service healthy.
        /// </summary>
        /// <returns>A bool.</returns>
        public bool IsHealthy()
        {
            return !string.IsNullOrWhiteSpace(Status) && string.Compare(Status, "healthy", true) == 0;
        }
    }
}
