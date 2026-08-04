using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models.Privileges
{
    /// <summary>
    /// Base role Model.
    /// </summary>
    public class RoleBaseModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the RoleDescription.
        /// </summary>
        [Required]
        public string RoleDescription { get; set; }

        /// <summary>
        /// Gets or sets DefaultApplication Id
        /// </summary>
        [Required]
        public int DefaultApplicationId { get; set; }

        /// <summary>
        /// Gets or sets AllowedApplication Ids.
        /// </summary>
        public List<int> AllowedApplicationIds { get; set; }

        /// <summary>
        /// Gets or sets the privileges.
        /// </summary>
        public List<PrivilegesModel> Privileges { get; set; }
    }
}
