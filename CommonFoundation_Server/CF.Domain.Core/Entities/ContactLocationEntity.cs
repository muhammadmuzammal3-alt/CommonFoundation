using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class ContactLocationEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the OrganizationId.
        /// </summary>
        public int LocationId { get; set; }

        /// <summary>
        /// Gets or sets the ContactId.
        /// </summary>
        public int ContactId { get; set; }

        /// <summary>
        /// Gets or sets the Location.
        /// </summary>
        public LocationEntity Location { get; set; }

        /// <summary>
        /// Gets or sets the Contact.
        /// </summary>
        public ContactEntity Contact { get; set; }
    }
}
