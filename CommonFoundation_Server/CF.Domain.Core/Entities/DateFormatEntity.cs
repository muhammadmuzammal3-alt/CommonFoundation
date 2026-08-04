using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class DateFormatEntity : BaseEntity
    {
        [StringLength(50)]
        public string Format { get; set; }

        /// <summary>
        /// Gets or sets the Organizations.
        /// </summary>
        public ICollection<OrganizationEntity> Organizations { get; set; }
    }
}
