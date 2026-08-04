using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class AlertHistoryEntity : CustomBaseEntity
    {
        public DateTime AlertWasSent { get; set; }

        public long? AlertWasSentUtc { get; set; }

        public long AlertId { get; set; }

        [StringLength(50)]
        public string? ServicePoint { get; set; }

        public AlertEntity Alert { get; set; }


        /// <summary>
        /// Gets or sets the GlobalMessage Id.
        /// </summary>
        public long GlobalMessageId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage.
        /// </summary>
        public virtual GlobalMessageEntity GlobalMessage { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannel Id.
        /// </summary>
        public long CommunicationChannelId { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannel.
        /// </summary>
        public virtual CommunicationChannelEntity CommunicationChannel { get; set; }

        /// <summary>
        /// Gets or sets {2 = Reminder,1 = Notification}
        /// </summary>
        public long AlertTypeId { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannel.
        /// </summary>
        public virtual AlertTypeEntity AlertType { get; set; }

        /// <summary>
        /// Gets or sets {1 = Success,2 = In Process & 3 = Failed}
        /// </summary>
        public long AlertHistoryStatusId { get; set; }

        /// <summary>
        /// Gets or sets the AlertHistoryStatus.
        /// </summary>
        public virtual AlertHistoryStatusEntity AlertHistoryStatus { get; set; }
    }
}
