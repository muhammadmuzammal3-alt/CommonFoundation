using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Out Of Order Rules Detail Entity class is use to migrate its property to database
    /// </summary>
    public partial class OutOfOrderRulesDetailEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the RulesHeader Id.
        /// </summary>
        public long RulesHeaderId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage Id.
        /// </summary>
        public long GlobalMessageId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage.
        /// </summary>
        public virtual GlobalMessageEntity GlobalMessage { get; set; }

        /// <summary>
        /// Gets or sets the RulesHeader.
        /// </summary>
        public virtual OutOfOrderRulesHeaderEntity RulesHeader { get; set; }
    }
}
