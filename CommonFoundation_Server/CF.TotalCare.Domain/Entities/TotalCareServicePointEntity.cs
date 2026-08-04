using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Total Care Service Point Entity class is use to migrate its property to database
    /// </summary>
    public partial class TotalCareServicePointEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the ServicePoint Id.
        /// </summary>
        public long ServicePointId { get; set; }

        /// <summary>
        /// Gets or sets the Code.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the Status.
        /// </summary>
        public short Status { get; set; }

        /// <summary>
        /// Gets or sets the MessageCataloge Id.
        /// </summary>
        public long MessageCatalogueId { get; set; }

        /// <summary>
        /// Gets or sets the TimeStatusChanged.
        /// </summary>
        public DateTime TimeStatusChanged { get; set; }

        /// <summary>
        /// Gets or sets the DowntimeMessageCategoryId.
        /// </summary>
        public long? DowntimeMessageCategoryId { get; set; }

        /// <summary>
        /// Gets or sets the DowntimeMessageCategory.
        /// </summary>
        public DowntimeMessageCategoryEntity DowntimeMessageCategory { get; set; }

        /// <summary>
        /// Gets or sets the MessageCataloge.
        /// </summary>
        public virtual MessageCatalogueEntity MessageCatalogue { get; set; }
    }
}
