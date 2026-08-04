using CF.Shared.Models;
using CF.Shared.Models.Privileges;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class AlertModel 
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
        /// Gets or sets the OrganizationIds.
        /// </summary>
        public List<IdNameModelBase> Organizations { get; set; }


        /// <summary>
        /// Gets or sets the OpperationalStatusIds.
        /// </summary>
        public List<long> OpperationalStatusIds { get; set; }

        /// <summary>
        /// Gets or sets the SeverityIds.
        /// </summary>
        public List<long> SeverityIds { get; set; }

        /// <summary>
        /// Gets or sets the GlobalCategoryIds.
        /// </summary>
        public List<GlobalCategoryModel> GlobalCategories { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessageIds.
        /// </summary>
        public List<GlobalMessagesModel> GlobalMessages { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroupIds.
        /// </summary>
        public List<ServicePointGroupModel> ServicePointGroups { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointIds.
        /// </summary>
        public List<ServicePointModel> ServicePoints { get; set; }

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
        /// Gets or sets the Emails.
        /// </summary>
        public string? Emails { get; set; }

        public AlertNotificationModel Notification { get; set; }

        public List<AlertReminderUpdateModel> Reminders { get; set; }
    }
}
