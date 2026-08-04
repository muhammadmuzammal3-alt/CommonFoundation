using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Notifications Rule Entity class is use to migrate its property to database
    /// </summary>
    public partial class NotificationsRuleEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the NotificationRecipientsGroup Id.
        /// </summary>
        public long? NotificationRecipientsGroupId { get; set; }

        /// <summary>
        /// Gets or sets the ReminderRecipientsGroup Id.
        /// </summary>
        public long? ReminderRecipientsGroupId { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroupId.
        /// </summary>
        public long? ServicePointGroupId { get; set; }

        /// <summary>
        /// Gets or sets the MessageGroupId.
        /// </summary>
        public long? MessageGroupId { get; set; }

        /// <summary>
        /// Gets or sets the NotificationTempate Id.
        /// </summary>
        public long? NotificationTempateId { get; set; }

        /// <summary>
        /// Gets or sets the ReminderTempate Id.
        /// </summary>
        public long? ReminderTempateId { get; set; }

        /// <summary>
        /// Gets or sets the IsRecurrent.
        /// </summary>
        public bool? IsRecurrent { get; set; }

        /// <summary>
        /// Gets or sets the RecurrentHours.
        /// </summary>
        public int? RecurrentHours { get; set; }

        /// <summary>
        /// Gets or sets the RecurrentMinutes.
        /// </summary>
        public int? RecurrentMinutes { get; set; }

        /// <summary>
        /// Gets or sets the HasSilence.
        /// </summary>
        public bool? HasSilence { get; set; }

        /// <summary>
        /// Gets or sets the SilenceHours.
        /// </summary>
        public int? SilenceHours { get; set; }

        /// <summary>
        /// Gets or sets the SilenceMinutes.
        /// </summary>
        public int? SilenceMinutes { get; set; }

        /// <summary>
        /// Gets or sets the InBusinessHour.
        /// </summary>
        public bool? InBusinessHour { get; set; }

        /// <summary>
        /// Gets or sets the InReminderBusinessHour.
        /// </summary>
        public bool? InReminderBusinessHour { get; set; }

        /// <summary>
        /// Gets or sets the InheritRecipients.
        /// </summary>
        public bool? InheritRecipients { get; set; }

        /// <summary>
        /// Gets or sets the HasNotification.
        /// </summary>
        public bool? HasNotification { get; set; }

        /// <summary>
        /// Gets or sets the HasReminder.
        /// </summary>
        public bool? HasReminder { get; set; }

        /// <summary>
        /// Gets or sets the ReceipentChanelType Id.
        /// </summary>
        public int? ReceipentChanelTypeId { get; set; }
    }
}
