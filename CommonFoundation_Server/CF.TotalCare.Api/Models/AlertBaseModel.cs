using CF.Shared.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class AlertBaseModel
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
        /// Gets or sets a value indicating whether is SendNotification.
        /// </summary>
        public bool SendNotification { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is EnableReminder.
        /// </summary>
        public bool EnableReminder { get; set; }
    }
}
