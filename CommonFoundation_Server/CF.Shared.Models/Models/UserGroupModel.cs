using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{
    /// <summary>
    /// The user group model.
    /// </summary>
    public class UserGroupModel
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        [MaxLength(500)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Gets or sets the user ids.
        /// </summary>
        public int[] UserIds { get; set; }

        /// <summary>
        /// Gets or sets the service point group ids.
        /// </summary>
        public int[] ServicePointGroupIds { get; set; }
    }
}
