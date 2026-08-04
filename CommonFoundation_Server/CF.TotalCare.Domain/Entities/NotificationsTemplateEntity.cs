using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Notifications Template Entity class is use to migrate its property to database
    /// </summary>
    public partial class NotificationsTemplateEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Subject.
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the Body.
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// Gets or sets the ReceipentChanelType Id.
        /// </summary>
        public int ReceipentChanelTypeId { get; set; }

        /// <summary>
        /// Gets or sets the DefaultTemplate.
        /// </summary>
        public bool DefaultTemplate { get; set; }
    }
}
