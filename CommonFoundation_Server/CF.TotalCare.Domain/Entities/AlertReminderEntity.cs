using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class AlertReminderEntity : CustomBaseEntity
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

        public AlertWorkingScheduleEntity AlertWorkingSchedule { get; set; }


        /// <summary>
        /// Gets or sets the Emails.
        /// </summary>
        public string? Emails { get; set; }

        public virtual ICollection<ReminderContactTypesEntity> ReminderContactTypes { get; set; }

        public virtual ICollection<ReminderUserEntity> ReminderUser { get; set; }

        public virtual ICollection<ReminderUserRoleEntity> ReminderUserRole { get; set; }

        public virtual ICollection<ReminderUserGroupEntity> ReminderUserGroup { get; set; }

        public virtual ICollection<ReminderAlertTemplateEntity> ReminderAlertTemplate { get; set; }

        public virtual ICollection<ReminderAlertEntity> ReminderAlert { get; set; }

    }
}
