using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The user group entity.
    /// </summary>
    public class UserGroupEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the user group name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the user group description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the users associated with the UserGroup.
        /// </summary>
        public ICollection<UserGroupUserEntity> UserGroupUsers { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroup associated with the UserGroup.
        /// </summary>
        public ICollection<UserGroupServicePointGroupEntity> UserGroupServicePointGroups { get; set; }
    }
}
