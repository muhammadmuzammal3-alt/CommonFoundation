using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class ContactServicePointEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the ServicePointId.
        /// </summary>
        public int ServicePointId { get; set; }

        /// <summary>
        /// Gets or sets the ContactId.
        /// </summary>
        public int ContactId { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoint.
        /// </summary>
        public ServicePointEntity ServicePoint { get; set; }

        /// <summary>
        /// Gets or sets the Contact.
        /// </summary>
        public ContactEntity Contact { get; set; }
    }
}
