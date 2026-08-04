using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Message Close By Entity class is use to migrate its property to database.
    /// </summary>
    public partial class MessageCloseByEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the OriginalCode Id.
        /// </summary>
        public long OriginalCodeId { get; set; }

        /// <summary>
        /// Gets or sets the CloseOriginalCode Id.
        /// The message with Id equal to OriginalCodeId closes the message
        /// with Id equal to CloseOriginalCodeId.
        /// </summary>
        public long CloseOriginalCodeId { get; set; }

        /// <summary>
        /// Gets or sets the CloseOriginalCode.
        /// </summary>
        public virtual MessageCatalogueMappingEntity CloseOriginalCode { get; set; }

        /// <summary>
        /// Gets or sets the Original Code.
        /// </summary>
        public virtual MessageCatalogueMappingEntity OriginalCode { get; set; }
    }
}
