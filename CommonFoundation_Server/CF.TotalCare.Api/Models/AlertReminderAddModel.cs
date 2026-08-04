using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class AlertReminderAddModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether is EnableReminder.
        /// </summary>
        public bool EnableReminder { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        [StringLength(200)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the RemiderAfterTrigger.
        /// </summary>
        [StringLength(50)]
        public string? ReminderAfterTrigger { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is EnableRecurrent.
        /// </summary>
        public bool EnableRecurrent { get; set; }

        /// <summary>
        /// Gets or sets the RemiderAfterTrigger.
        /// </summary>
        [StringLength(50)]
        public string? RecurrentTime { get; set; }

        public long AlertWorkingScheduleId { get; set; }


        /// <summary>
        /// Gets or sets the Emails.
        /// </summary>
        public string? Emails { get; set; }

        /// <summary>
        /// Gets or sets the ContactTypesIds.
        /// </summary>
        public List<long> ContactTypesIds { get; set; }

        /// <summary>
        /// Gets or sets the UserIds.
        /// </summary>
        public List<long> UserIds { get; set; }

        /// <summary>
        /// Gets or sets the UserProfileIds.
        /// </summary>
        public List<long> UserRolesIds { get; set; }

        /// <summary>
        /// Gets or sets the UserGroupIds.
        /// </summary>
        public List<long> UserGroupIds { get; set; }

        /// <summary>
        /// Gets or sets NotificationTemplates
        /// </summary>
        public List<AlertTemplateRelationalBaseModel> ReminderAlertTemplate { get; set; }

        public long AlertId { get; set; }
    }
}
