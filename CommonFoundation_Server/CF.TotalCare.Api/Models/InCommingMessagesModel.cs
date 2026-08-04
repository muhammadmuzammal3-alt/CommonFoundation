using CF.Shared.Models;
using System;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// The in comming messages model.
    /// </summary>
    public class InCommingMessagesModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Gets or sets the severity.
        /// </summary>
        public SeverityModel Severity { get; set; }

        /// <summary>
        /// Gets or sets the Colour Id.
        /// </summary>
        public long ColourId { get; set; }

        /// <summary>
        /// Gets or sets the Colour.
        /// </summary>
        public string ColourB { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the MessageReceived Id.
        /// </summary>
        public long MessageReceivedId { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoint Id.
        /// </summary>
        public long ServicePointId { get; set; }

        /// <summary>
        /// Gets or sets the Additional Data.
        /// </summary>
        public string AdditionalData { get; set; }

        /// <summary>
        /// Gets or sets the Global Message Code.
        /// </summary>
        public string GlobalMessageCode { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoints.
        /// </summary>
        public GlobalMessagesModel GlobalMessage { get; set; }

        /// <summary>
        /// Gets or sets the event started.
        /// </summary>
        public long EventStarted { get; set; }

        /// <summary>
        /// Gets or sets the event stopped.
        /// </summary>
        public long? EventStopped { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether message comment added or not.
        /// </summary>
        public bool MessageComment { get; set; }

        /// <summary>
        /// Gets or sets the MessageStatus.
        /// </summary>
        public bool MessageStatus { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoints.
        /// </summary>
        public ServicePointModel ServicePoints { get; set; }

        /// <summary>
        /// Gets or sets the MessageReceived.
        /// </summary>
        public MessagesReceivedModel MessageReceived { get; set; }

    }
}
