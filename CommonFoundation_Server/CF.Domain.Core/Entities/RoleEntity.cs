using CF.Domain.Core.Entities.AppContainer;
using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The role of a user. A user can have n-n relation with a role
    /// </summary>
    public class RoleEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the role description.
        /// </summary>
        public string RoleDescription { get; set; }

        /// <summary>
        /// Gets or sets DefaultApplication Id
        /// </summary>
        public int? DefaultApplicationId { get; set; }

        public ApplicationEntity DefaultApplication { get; set; }

        /// <summary>
        /// Gets or sets the user roles.
        /// </summary>
        public ICollection<UserRoleEntity> UserRoles { get; set; }

        /// <summary>
        /// Gets or sets the screens that are associated with a role.
        /// Along with their privileges.
        /// </summary>
        public ICollection<RoleScreenEntity> RoleScreens { get; set; }

        /// <summary>
        /// Gets or sets role applications
        /// </summary>
        public ICollection<RoleApplicationEntity> RoleApplications { get; set; }

        /// <summary>
        /// Gets or sets the role screen columns.
        /// </summary>
        public ICollection<RoleScreenColumnEntity> RoleScreenColumns { get; set; }

        /// <summary>
        /// Gets or sets the screen elements that are associated with a role.
        /// Along with their privileges.
        /// </summary>
        public ICollection<RoleScreenElementEntity> RoleScreenElements { get; set; }

        public ICollection<RolesReportEntity> RolesReport { get; set; }
    }
}
