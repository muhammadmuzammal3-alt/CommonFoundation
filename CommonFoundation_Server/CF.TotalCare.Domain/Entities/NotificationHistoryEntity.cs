using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Notification History Entity class is use to migrate its property to database
    /// </summary>
    public partial class NotificationHistoryEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the NotificationRule Id.
        /// </summary>
        public long NotificationRuleId { get; set; }

        /// <summary>
        /// Gets or sets the TimeStamp.
        /// </summary>
        public DateTime TimeStamp { get; set; }

        /// <summary>
        /// Gets or sets the IncommingMessage Id.
        /// </summary>
        public long IncommingMessageId { get; set; }

        /// <summary>
        /// Gets or sets the RecipientsTo.
        /// </summary>
        public string RecipientsTo { get; set; }

        /// <summary>
        /// Gets or sets the RecipientsCc.
        /// </summary>
        public string RecipientsCc { get; set; }

        /// <summary>
        /// Gets or sets the RecipientsBcc.
        /// </summary>
        public string RecipientsBcc { get; set; }

        /// <summary>
        /// Gets or sets the NotificationType Id.
        /// </summary>
        public int? NotificationTypeId { get; set; }
    }
}
