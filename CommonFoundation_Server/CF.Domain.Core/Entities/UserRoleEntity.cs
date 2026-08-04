using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The user role mapping entity to resolve n-n relation between Users and Roles Entity.
    /// Roles are assigned to users.
    /// </summary>
    public class UserRoleEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the user.
        /// </summary>
        public UserEntity User { get; set; }

        /// <summary>
        /// Gets or sets the role id.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Gets or sets the role.
        /// </summary>
        public RoleEntity Role { get; set; }
    }
}
