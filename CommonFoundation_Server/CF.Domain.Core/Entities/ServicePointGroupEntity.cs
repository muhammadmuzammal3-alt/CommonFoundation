using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The service point group entity.
    /// </summary>
    public class ServicePointGroupEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroup name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoints associated with the ServicePointGroup.
        /// </summary>
        public ICollection<ServicePointGroupSPEntity> ServicePointGroupSPs { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoints associated with the ServicePointGroup.
        /// </summary>
        public ICollection<ContactServicePointGroupEntity> ContactServicePointGroups { get; set; }

        /// <summary>
        /// Gets or sets the UserGroups associated with the ServicePointGroup.
        /// </summary>
        public ICollection<UserGroupServicePointGroupEntity> UserGroupServicePointGroups { get; set; }
    }
}
