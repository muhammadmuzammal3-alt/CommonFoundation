using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Message Catalogue Entity class is use to migrate its property to database
    /// </summary>
    public partial class MessageCatalogueEntity : CustomBaseEntity
    {
        public MessageCatalogueEntity()
        {
            TblTcmessageCatalogueMappings = new HashSet<MessageCatalogueMappingEntity>();
            TblTcservicePoints = new HashSet<TotalCareServicePointEntity>();
        }

        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the TblTcmessageCatalogueMappings.
        /// </summary>
        public virtual ICollection<MessageCatalogueMappingEntity> TblTcmessageCatalogueMappings { get; set; }

        /// <summary>
        /// Gets or sets the TblTcservicePoints.
        /// </summary>
        public virtual ICollection<TotalCareServicePointEntity> TblTcservicePoints { get; set; }
    }
}
