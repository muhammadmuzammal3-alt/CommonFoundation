using System.ComponentModel.DataAnnotations;

namespace CF.Auth.Api.Models
{
    /// <summary>
    /// The user credentials update Model.
    /// </summary>
    public class UserCredentialsModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        [Required]
        public string Password { get; set; }
    }
}
