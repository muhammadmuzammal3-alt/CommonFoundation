using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Message Catalogue Mapping Entity class is use to migrate its property to database
    /// </summary>
    public partial class MessageCatalogueMappingEntity : CustomBaseEntity
    {
        public MessageCatalogueMappingEntity()
        {
            TblTcmessageCloseByCloseOriginalCodes = new HashSet<MessageCloseByEntity>();
            TblTcmessageCloseByOriginalCodes = new HashSet<MessageCloseByEntity>();
        }

        /// <summary>
        /// Gets or sets the OriginalCode.
        /// </summary>
        public string OriginalCode { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the MessageCatalogue Id.
        /// </summary>
        public long MessageCatalogueId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessageId.
        /// </summary>
        public long GlobalMessageId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessageId.
        /// </summary>
        public long AllowDuplicateMsgId { get; set; }

        /// <summary>
        /// Gets or sets the AllowDuplicateMsg.
        /// </summary>
        public virtual AllowDuplicateMsgEntity AllowDuplicateMsg { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage.
        /// </summary>
        public virtual GlobalMessageEntity GlobalMessage { get; set; }

        /// <summary>
        /// Gets or sets the MessageCatalogue.
        /// </summary>
        public virtual MessageCatalogueEntity MessageCatalogue { get; set; }

        /// <summary>
        /// Gets or sets the TblTcmessageCloseByCloseOriginalCodes.
        /// </summary>
        public virtual ICollection<MessageCloseByEntity> TblTcmessageCloseByCloseOriginalCodes { get; set; }

        /// <summary>
        /// Gets or sets the TblTcmessageCloseByOriginalCodes.
        /// </summary>
        public virtual ICollection<MessageCloseByEntity> TblTcmessageCloseByOriginalCodes { get; set; }
    }
}
