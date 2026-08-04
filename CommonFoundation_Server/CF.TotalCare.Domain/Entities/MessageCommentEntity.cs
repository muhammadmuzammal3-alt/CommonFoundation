using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Message Comment Entity class is use to migrate its property to database
    /// </summary>
    public partial class MessageCommentEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the IncommingMessage Id.
        /// </summary>
        public long IncommingMessageId { get; set; }

        /// <summary>
        /// Gets or sets the User Id.
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// Gets or sets the Author.
        /// </summary>
        [StringLength(50)]
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets the TimeStamp.
        /// </summary>
        public DateTime TimeStamp { get; set; }

        /// <summary>
        /// Gets or sets the Comments.
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the IncommingMessage.
        /// </summary>
        public virtual IncommingMessageEntity IncommingMessage { get; set; }
    }
}
