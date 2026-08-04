using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Out Of Order Detail Entity class is use to migrate its property to database
    /// </summary>
    public partial class OutOfOrderDetailEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the OutOfOrderSummary Id.
        /// </summary>
        public long OutOfOrderSummaryId { get; set; }

        /// <summary>
        /// Gets or sets the IncommingMessage Id.
        /// </summary>
        public long IncommingMessageId { get; set; }

        /// <summary>
        /// Gets or sets the Duration.
        /// </summary>
        public int Duration { get; set; }

        /// <summary>
        /// Gets or sets the FromTime.
        /// </summary>
        public DateTime FromTime { get; set; }

        /// <summary>
        /// Gets or sets the UntilTime.
        /// </summary>
        public DateTime? UntilTime { get; set; }

        /// <summary>
        /// Gets or sets the Initiator.
        /// </summary>
        public bool? Initiator { get; set; }

        /// <summary>
        /// Gets or sets the OutOfOrderSummary.
        /// </summary>
        public virtual OutOfOrderSummaryEntity OutOfOrderSummary { get; set; }
    }
}
