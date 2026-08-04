using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class ThousandSeparatorEntity : BaseEntity
    {
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Separator { get; set; }

        /// <summary>
        /// Gets or sets the Organizations.
        /// </summary>
        public ICollection<OrganizationEntity> OrganizationsThousandSeparator { get; set; }

        public ICollection<OrganizationEntity> OrganizationsDecimalSeparator { get; set; }
    }
}
