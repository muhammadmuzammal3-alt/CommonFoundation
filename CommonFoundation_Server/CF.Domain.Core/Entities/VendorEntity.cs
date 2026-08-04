using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class VendorEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        [StringLength(200)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        [StringLength(50)]
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the machine models.
        /// </summary>
        public ICollection<MachineFamilyEntity> MachineFamilies { get; set; }
    }
}
