using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ReminderQueueEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the ServicePoint Id.
        /// </summary>
        public long ServicePointId { get; set; }

        public long AlertId { get; set; }

        public AlertEntity Alert { get; set; }

        public long AlertReminderId { get; set; }

        public AlertReminderEntity AlertReminder { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessageId.
        /// </summary>
        public long GlobalMessageId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage.
        /// </summary>
        public virtual GlobalMessageEntity GlobalMessage { get; set; }

        /// <summary>
        /// Gets or sets the SendNotificationTime.
        /// </summary>
        public DateTime? SendNotificationTime { get; set; }

        [StringLength(50)]
        public string? RecurrentTime { get; set; }

        public string? Emails { get; set; }

        public string? Numbers { get; set; }
    }
}
