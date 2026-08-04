using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class AlertEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool IsAlertActive { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        [StringLength(50)]
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        [StringLength(200)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the Emails.
        /// </summary>
        public string? Emails { get; set; }

        public long? AlertNotificationId { get; set; }

        public AlertNotificationEntity AlertNotification { get; set; }

        public virtual ICollection<AlertOrganizationEntity> AlertOrganizations { get; set; }

        public virtual ICollection<AlertServicePointGroupEntity> AlertServicePointGroup { get; set; }

        public virtual ICollection<AlertServicePointEntity> AlertServicePoint { get; set; }

        public virtual ICollection<AlertOperationalStatusEntity> AlertOperationalStatus { get; set; }

        public virtual ICollection<AlertGlobalCategoryEntity> AlertGlobalCategory { get; set; }

        public virtual ICollection<AlertGlobalMessageEntity> AlertGlobalMessage { get; set; }

        public virtual ICollection<AlertContactTypesEntity> AlertContactTypes { get; set; }

        public virtual ICollection<AlertUserEntity> AlertUser { get; set; }

        public virtual ICollection<AlertUserGroupEntity> AlertUserGroup { get; set; }

        public virtual ICollection<AlertUserRoleEntity> AlertUserRole { get; set; }

        public virtual ICollection<ReminderAlertEntity> ReminderAlert { get; set; }

        public virtual ICollection<AlertMessageSeverityEntity> AlertMessageSeverity { get; set; }

    }
}
