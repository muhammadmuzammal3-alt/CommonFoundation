using CF.Monitoring.Api.Models;
using CF.Shared.Mvc.Options;
using System;

namespace CF.Monitoring.Api.Entities
{
    /// <summary>
    /// Keep the current status of a service (microservice, sqlserver, rabbit)
    /// </summary>
    public class MonitoredStatus
    {
        /// <summary>
        /// The unique Url of monitoring server (for microservices) or unique name (for sqlservers, rabbitmq)
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the info.
        /// </summary>
        public ServiceInformation Info { get; set; } = null;

        /// <summary>
        /// Gets or sets the last update.
        /// </summary>
        public DateTime? LastUpdated { get; private set; } = null;

        /// <summary>
        /// Gets or sets the failure count.
        /// </summary>
        public int FailureCount { get; private set; } = 0;

        /// <summary>
        /// Gets or sets the last email sent.
        /// </summary>
        public DateTime? EmailSentOn { get; private set; } = null;

        /// <summary>
        /// Gets or sets the monitoring result.
        /// </summary>
        public MonitoringResult Result { get; private set; } = new();

        /// <summary>
        /// Sets the status healthy.
        /// </summary>
        public void SetStatusHealthy(MonitoringResult result)
        {
            if (result.IsHealthy())
            {
                Result = result;
                FailureCount = 0;
                EmailSentOn = null;
                LastUpdated = DateTime.Now;
            }
        }

        /// <summary>
        /// Sets the status unhealthy.
        /// </summary>
        public void SetStatusUnhealthy(MonitoringResult result)
        {
            FailureCount++;

            if (result != null)
                Result = result;
            else
                Result.Status = "Unhealthy";

            LastUpdated = DateTime.Now;
        }

        /// <summary>
        /// Is status critical.
        /// </summary>
        /// <param name="consectiveFailureCount">The consective failure count.</param>
        /// <param name="waitingTime">The waiting time.</param>
        /// <returns>A bool.</returns>
        internal bool IsCritical(int consectiveFailureCount, int waitingTime)
        {
            return FailureCount > consectiveFailureCount && (EmailSentOn == null || EmailSentOn.Value.AddMinutes(waitingTime) > DateTime.Now);
        }

        /// <summary>
        /// Email sent successfully.
        /// </summary>
        public void EmailSentSuccessfully()
        {
            EmailSentOn = DateTime.Now;
        }
    }
}
