using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class ContactOrganizationEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the OrganizationId.
        /// </summary>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the ContactId.
        /// </summary>
        public int ContactId { get; set; }

        /// <summary>
        /// Gets or sets the Organization.
        /// </summary>
        public OrganizationEntity Organization { get; set; }

        /// <summary>
        /// Gets or sets the Contact.
        /// </summary>
        public ContactEntity Contact { get; set; }
    }
}
