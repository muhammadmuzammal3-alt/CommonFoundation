using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Message Custom Entity class is use to migrate its property to database
    /// </summary>
    public partial class MessageCustomEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the IncommingMessage Id.
        /// </summary>
        public long IncommingMessageId { get; set; }

        /// <summary>
        /// Gets or sets the OpenByUser Id.
        /// </summary>
        public long OpenByUserId { get; set; }

        /// <summary>
        /// Gets or sets the TimeOccured.
        /// </summary>
        public DateTime TimeOccured { get; set; }

        /// <summary>
        /// Gets or sets the TimeClosed.
        /// </summary>
        public string TimeClosed { get; set; }

        /// <summary>
        /// Gets or sets the ClosedByUser Id.
        /// </summary>
        public long? ClosedByUserId { get; set; }

        /// <summary>
        /// Gets or sets the IncommingMessage.
        /// </summary>
        public virtual IncommingMessageEntity IncommingMessage { get; set; }
    }
}
