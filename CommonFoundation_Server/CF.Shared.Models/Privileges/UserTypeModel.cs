using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models.Privileges
{
    /// <summary>
    /// The User Type Model.
    /// </summary>
    public class UserTypeModel
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user type name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether entity is active or not.
        /// </summary>
        [Required]
        public bool IsActive { get; set; }
    }
}
