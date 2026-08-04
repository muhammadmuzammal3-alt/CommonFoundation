using System.ComponentModel.DataAnnotations;

namespace CF.Auth.Api.Models
{
    /// <summary>
    /// The RegistrationModel to encapsulate UserName, Email and Password fields
    /// the purpose of this class is to gather the information from the user during the registration Use case
    /// </summary>
    public class RegistrationModel
    {
        /// <summary>
        /// Gets or sets the user name.
        /// </summary>
        [Required]
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        [Required]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        [Required]
        public string Password { get; set; }
    }
}
