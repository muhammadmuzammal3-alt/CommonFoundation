using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Severity Entity class is use to migrate its property to database
    /// </summary>
    public class SeverityEntity
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage.
        /// </summary>
        public List<GlobalMessageEntity> GlobalMessage { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage.
        /// </summary>
        public List<IncommingMessageEntity> IncommingMessage { get; set; }

        public virtual ICollection<AlertMessageSeverityEntity> AlertMessageSeverity { get; set; }

    }
}
