using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class ContactTypeEntity : BaseEntity
    {
        [StringLength(50)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Contact Contact Types.
        /// </summary>
        public ICollection<ContactContactTypeEntity> ContactContactTypes { get; set; }
    }
}
