
namespace CF.Auth.Api.Models
{
    /// <summary>
    /// The user login result.
    /// </summary>
    public class UserLoginResultModel : UserRegistrationResultModel
    {
        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        public string Message { get; set; }
    }
}
