using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class ContactContactTypeEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the ContactTypeId.
        /// </summary>
        public int ContactTypeId { get; set; }

        /// <summary>
        /// Gets or sets the ContactId.
        /// </summary>
        public int ContactId { get; set; }

        /// <summary>
        /// Gets or sets the ContactType.
        /// </summary>
        public ContactTypeEntity ContactType { get; set; }

        /// <summary>
        /// Gets or sets the Contact.
        /// </summary>
        public ContactEntity Contact { get; set; }
    }
}
