using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class NotificationQueueEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the ServicePoint Id.
        /// </summary>
        public long ServicePointId { get; set; }

        public long AlertId { get; set; }

        public AlertEntity Alert { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessageId.
        /// </summary>
        public long GlobalMessageId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage.
        /// </summary>
        public virtual GlobalMessageEntity GlobalMessage { get; set; }

        /// <summary>
        /// Gets or sets the FirstAlertTrigger.
        /// </summary>
        public DateTime FirstAlertTrigger { get; set; }

        /// <summary>
        /// Gets or sets the LastAlertTrigger.
        /// </summary>
        public DateTime LastAlertTrigger { get; set; }

        /// <summary>
        /// Gets or sets the SendNotificationTime.
        /// </summary>
        public DateTime? SendNotificationTime { get; set; }

        public string? Emails { get; set; }

        public string? Numbers { get; set; }

    }
}
