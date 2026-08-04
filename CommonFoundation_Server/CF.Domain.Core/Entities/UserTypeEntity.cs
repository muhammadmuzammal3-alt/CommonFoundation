using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The user type entity.
    /// </summary>
    public class UserTypeEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the user type name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the users.
        /// </summary>
        public ICollection<UserEntity> Users { get; set; }
    }
}
