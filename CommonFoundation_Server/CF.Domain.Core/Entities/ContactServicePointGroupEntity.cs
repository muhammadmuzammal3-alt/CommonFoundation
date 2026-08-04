using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class ContactServicePointGroupEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the OrganizationId.
        /// </summary>
        public int ServicePointGroupId { get; set; }

        /// <summary>
        /// Gets or sets the ContactId.
        /// </summary>
        public int ContactId { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroup.
        /// </summary>
        public ServicePointGroupEntity ServicePointGroup { get; set; }

        /// <summary>
        /// Gets or sets the Contact.
        /// </summary>
        public ContactEntity Contact { get; set; }
    }
}
