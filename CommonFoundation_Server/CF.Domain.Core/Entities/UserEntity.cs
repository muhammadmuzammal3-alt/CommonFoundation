using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The user entity.
    /// </summary>
    public class UserEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the user name.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the user's email address.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the user's email address.
        /// </summary>
        [StringLength(50)]
        public string? Telephone { get; set; }

        /// <summary>
        /// Gets or sets the user's Locked.
        /// </summary>
        public bool IsLocked { get; set; }

        /// <summary>
        /// Gets or sets the PasswordResetTime.
        /// </summary>
        public DateTime PasswordResetTime { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the UserTypeId.
        /// </summary>
        public int? UserTypeId { get; set; }

        /// <summary>
        /// Gets or sets the OrganizationId.
        /// </summary>
        public int? OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the organization.
        /// </summary>
        public OrganizationEntity Organization { get; set; }

        /// <summary>
        /// Gets or sets the UserType.
        /// </summary>
        public UserTypeEntity UserType { get; set; }

        /// <summary>
        /// Gets or sets the UserRoles.
        /// </summary>
        public ICollection<UserRoleEntity> UserRoles { get; set; }

        /// <summary>
        /// Gets or sets the UserPreferences.
        /// </summary>
        public UserPreferencesEntity Preferences { get; set; }

        /// <summary>
        /// Gets or sets the UserGroups associated with the User.
        /// </summary>
        public ICollection<UserGroupUserEntity> UserGroupUsers { get; set; }

        /// <summary>
        /// Gets or sets the user's column preferences.
        /// </summary>
        public ICollection<ColumnPreferenceEntity> ColumnPreferences { get; set; }

        /// <summary>
        /// Gets or sets the user screen preferences.
        /// </summary>
        public ICollection<UserScreenPreferenceEntity> UserScreenPreferences { get; set; }

        /// <summary>
        /// Gets or sets the user screen page size preferences.
        /// </summary>
        public ICollection<UserScreenPageSizePreferenceEntity> UserScreenPageSizePreferences { get; set; }

        /// <summary>
        /// Gets or sets the user screen filter preferences.
        /// </summary>
        public ICollection<FilterPreferenceEntity> FilterPreferences { get; set; }
    }
}
