using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The organization type entity.
    /// </summary>
    public class OrganizationTypeEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the organizations of the OrganizationType.
        /// </summary>
        public ICollection<OrganizationEntity> Organizations { get; set; }
    }
}
