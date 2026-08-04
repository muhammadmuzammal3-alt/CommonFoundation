using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class ContactEntity : BaseEntity
    {
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Surname { get; set; }

        [StringLength(50)]
        public string Email { get; set; }

        [StringLength(50)]
        public string Telephone { get; set; }

        [StringLength(50)]
        public string Mobile { get; set; }

        public bool Status { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroups associated with the ServicePoint.
        /// </summary>
        public ICollection<ContactServicePointEntity> ContactServicePoints { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoints associated with the ServicePointGroup.
        /// </summary>
        public ICollection<ContactServicePointGroupEntity> ContactServicePointGroups { get; set; }

        /// <summary>
        /// Gets or sets the service points.
        /// </summary>
        public ICollection<ContactLocationEntity> ContactLocations { get; set; }

        /// <summary>
        /// Gets or sets the working schedules.
        /// </summary>
        public ICollection<ContactOrganizationEntity> ContactOrganizations { get; set; }

        /// <summary>
        /// Gets or sets the Contact Contact Types.
        /// </summary>
        public ICollection<ContactContactTypeEntity> ContactContactTypes { get; set; }
    }
}
