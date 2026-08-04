using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Messages Received Entity class is use to migrate its property to database
    /// </summary>
    public partial class MessagesReceivedEntity : CustomBaseEntity
    {
        public MessagesReceivedEntity()
        {
            TblTcincommingMessages = new HashSet<IncommingMessageEntity>();
        }

        /// <summary>
        /// Gets or sets the Message Id.
        /// </summary>
        public string MessageId { get; set; }

        /// <summary>
        /// Gets or sets the RequestBody.
        /// </summary>
        public string RequestBody { get; set; }

        /// <summary>
        /// Gets or sets the IsProcessed.
        /// </summary>
        public bool IsProcessed { get; set; }

        /// <summary>
        /// Gets or sets the ErrorCode.
        /// </summary>
        public string ErrorCode { get; set; }

        /// <summary>
        /// Gets or sets the ErrorDescription.
        /// </summary>
        public string ErrorDescription { get; set; }

        /// <summary>
        /// Gets or sets the ResponseBody.
        /// </summary>
        public string ResponseBody { get; set; }

        /// <summary>
        /// Gets or sets the TimeReceived.
        /// </summary>
        public DateTime TimeReceived { get; set; }

        /// <summary>
        /// Gets or sets the CountReceived.
        /// </summary>
        public int CountReceived { get; set; }

        /// <summary>
        /// Gets or sets the TblTcincommingMessages.
        /// </summary>
        public virtual ICollection<IncommingMessageEntity> TblTcincommingMessages { get; set; }
    }
}
