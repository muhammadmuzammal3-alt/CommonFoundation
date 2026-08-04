using CF.Shared.Models.Privileges.AppContainer;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models.Privileges
{
    /// <summary>
    /// The user read Model.
    /// </summary>
    public class UserReadModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether user is active or not.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Gets or sets the user type id.
        /// </summary>
        public int? UserTypeId { get; set; }

        /// <summary>
        /// Gets or sets the user's Locked.
        /// </summary>
        public bool IsLocked { get; set; }

        /// <summary>
        /// Gets or sets the organization id.
        /// </summary>
        public int? OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the user's email.
        /// </summary>
        [Required]
        [MaxLength(256)]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the user's email address.
        /// </summary>
        [StringLength(50)]
        public string? Telephone { get; set; }

        /// <summary>
        /// Gets or sets the user type.
        /// </summary>
        public UserTypeModel UserType { get; set; }

        /// <summary>
        /// Gets or sets the organization.
        /// </summary>
        public OrganizationModel Organization { get; set; }

        /// <summary>
        /// Gets or sets the user's role ids.
        /// </summary>
        public List<int> RoleIds { get; set; }

        /// <summary>
        /// Gets or sets the user roles.
        /// </summary>
        public IEnumerable<RoleBaseModel> Roles { get; set; }

        /// <summary>
        /// Gets or sets the user group ids.
        /// </summary>
        public List<int> UserGroupIds { get; set; }

        /// <summary>
        /// Gets or sets the user groups.
        /// </summary>
        public IEnumerable<UserGroupModel> UserGroups { get; set; }
    }
}
