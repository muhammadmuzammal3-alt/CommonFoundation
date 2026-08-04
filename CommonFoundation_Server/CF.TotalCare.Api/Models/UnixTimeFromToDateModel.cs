namespace CF.TotalCare.Api.Models
{
    public class UnixTimeFromToDateModel
    {
        /// <summary>
        /// Gets or sets the event started.
        /// </summary>
        public long InActivationStarted { get; set; }

        /// <summary>
        /// Gets or sets the event stopped.
        /// </summary>
        public long? InActivationStopped { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage Id.
        /// </summary>
        public long GlobalMessageId { get; set; }
    }
}
