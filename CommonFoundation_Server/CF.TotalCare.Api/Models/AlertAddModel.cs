using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class AlertAddModel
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
        /// Gets or sets the OrganizationIds.
        /// </summary>
        public List<long> OrganizationIds { get; set; }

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
        public List<long> GlobalCategoryIds { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessageIds.
        /// </summary>
        public List<long> GlobalMessageIds { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroupIds.
        /// </summary>
        public List<long> ServicePointGroupIds { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointIds.
        /// </summary>
        public List<long> ServicePointIds { get; set; }

        /// <summary>
        /// Gets or sets the UserTypesIds.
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
        /// Gets or sets the Emails.
        /// </summary>
        public string? Emails { get; set; }

        public AlertNotificationModel Notification { get; set; }
    }
}
