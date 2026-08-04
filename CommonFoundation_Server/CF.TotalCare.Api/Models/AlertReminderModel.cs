using CF.Shared.Models;
using CF.Shared.Models.Privileges;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class AlertReminderModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool IsActive { get; set; }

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
        /// Gets or sets the UserTypesIds.
        /// </summary>
        public List<long> ContactTypesIds { get; set; }

        /// <summary>
        /// Gets or sets the UserIds.
        /// </summary>
        public List<UserReadModel> Users { get; set; }

        /// <summary>
        /// Gets or sets the UserProfileIds.
        /// </summary>
        public List<RoleModel> UserRoles { get; set; }

        /// <summary>
        /// Gets or sets the UserGroupIds.
        /// </summary>
        public List<IdNameModelBase> UserGroups { get; set; }

        /// <summary>
        /// Gets or sets ReminderAlertTemplates
        /// </summary>
        public List<AlertTemplateRelationalBaseModel> ReminderAlertTemplate { get; set; }
    }
}
