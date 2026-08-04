using Microsoft.AspNetCore.Identity;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The extended identity user.
    /// The extension creates 1 to 1 relation between System User and Identity User.
    /// </summary>
    public class UserAuthEntity : IdentityUser
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the user.
        /// </summary>
        public UserEntity User { get; set; }
    }
}
