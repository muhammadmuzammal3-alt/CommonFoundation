using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class AlertNotificationEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets a value indicating whether is SendNotification.
        /// </summary>
        public bool SendNotification { get; set; }

        /// <summary>
        /// Gets or sets 1 = uponTriggerEnable, 2 = If alert still triggered....Enable
        /// </summary>
        public short UponTriggered { get; set; }

        /// <summary>
        /// Gets or sets TriggerAfter.
        /// </summary>
        [StringLength(50)]
        public string? TriggerAfter { get; set; }

        /// <summary>
        /// Gets or sets {true =  IgnoreAlertTimeDisable, false = IgnoreAlertTimeEnable}.
        /// </summary>
        public bool IgnoreAlert { get; set; }

        /// <summary>
        /// Gets or sets IgnoreAlertTime.
        /// </summary>
        [StringLength(50)]
        public string? IgnoreAlertTime { get; set; }

        public long AlertWorkingScheduleId { get; set; }

        public AlertWorkingScheduleEntity AlertWorkingSchedule { get; set; }

        /// <summary>
        /// Gets or sets SendNotificationInActive
        /// </summary>
        public bool SendNotificationInActive { get; set; }

        public virtual ICollection<NotificationAlertTemplateEntity> NotificationAlertTemplate { get; set; }

    }
}
