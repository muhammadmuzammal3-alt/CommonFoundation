using CF.Shared.Models;
using System;

namespace CF.TotalCare.Api.Models
{
    public class AlertHistoryModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public long Id { get; set; }

        public DateTime AlertWasSent { get; set; }

        public string? ServicePoint { get; set; }

        public long? AlertWasSentUtc { get; set; }

        public long AlertId { get; set; }

        public AlertModel Alert { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage Id.
        /// </summary>
        public long GlobalMessageId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage.
        /// </summary>
        public virtual GlobalMessagesModel GlobalMessage { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannel Id.
        /// </summary>
        public long CommunicationChannelId { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannel.
        /// </summary>
        public virtual CommunicationChannelModel CommunicationChannel { get; set; }

        /// <summary>
        /// Gets or sets {2 = Reminder,1 = Notification}
        /// </summary>
        public long AlertTypeId { get; set; }

        /// <summary>
        /// Gets or sets the AlertType.
        /// </summary>
        public virtual IdNameModelBase AlertType { get; set; }

        /// <summary>
        /// Gets or sets {1 = Success,2 = In Process & 3 = Failed}
        /// </summary>
        public long AlertHistoryStatusId { get; set; }

        /// <summary>
        /// Gets or sets the AlertHistoryStatus.
        /// </summary>
        public virtual IdNameModelBase AlertHistoryStatus { get; set; }
    }
}
