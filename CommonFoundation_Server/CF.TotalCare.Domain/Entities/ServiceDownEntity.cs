using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ServiceDownEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the ServicePoint Id.
        /// </summary>
        public long ServicePointId { get; set; }

        /// <summary>
        /// Gets or sets the ServicesId.
        /// </summary>
        public long ServicesId { get; set; }

        /// <summary>
        /// Gets or sets the ServiceWentDown.
        /// </summary>
        public DateTime ServiceWentDown { get; set; }

        /// <summary>
        /// Gets or sets the ServiceRestored.
        /// </summary>
        public DateTime? ServiceRestored { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessageId.
        /// </summary>
        public long GlobalMessageId { get; set; }

        /// <summary>
        /// Gets or sets the Services.
        /// </summary>
        public virtual ServicesEntity Services { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage.
        /// </summary>
        public virtual GlobalMessageEntity GlobalMessage { get; set; }
    }
}
