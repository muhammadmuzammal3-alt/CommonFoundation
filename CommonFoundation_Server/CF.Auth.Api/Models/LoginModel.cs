using System.ComponentModel.DataAnnotations;

namespace CF.Auth.Api.Models
{
    /// <summary>
    /// To encapsulate UserName and Password fields
    /// </summary>
    public class LoginModel
    {
        /// <summary>
        /// Gets or sets the user name.
        /// </summary>
        [Required]
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        [Required]
        public string Password { get; set; }
    }
}
