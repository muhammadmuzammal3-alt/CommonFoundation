using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class AlertNotificationModel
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
        public string? TriggerAfter { get; set; }

        /// <summary>
        /// Gets or sets {true =  IgnoreAlertTimeDisable, IgnoreAlertEnable, false = IgnoreAlertTimeEnable, IgnoreAlertDisable}.
        /// </summary>
        public bool IgnoreAlert { get; set; }

        /// <summary>
        /// Gets or sets IgnoreAlertTime.
        /// </summary>
        public string? IgnoreAlertTime { get; set; }

        public long AlertWorkingScheduleId { get; set; }

        /// <summary>
        /// Gets or sets SendNotificationInActive
        /// </summary>
        public bool SendNotificationInActive { get; set; }

        /// <summary>
        /// Gets or sets NotificationTemplates
        /// </summary>
        public List<AlertTemplateRelationalModel> NotificationAlertTemplate { get; set; }
    }
}
