using Microsoft.AspNetCore.Identity;
using System;

namespace CF.Auth.Api.Models
{
    /// <summary>
    /// The user registration result.
    /// </summary>
    public class UserRegistrationResultModel
    {
        /// <summary>
        /// Gets or sets the identity result.
        /// </summary>
        public IdentityResult IdentityResult { get; set; }

        /// <summary>
        /// Gets or sets the created user.
        /// </summary>
        public Domain.Core.Entities.UserEntity User { get; set; }

        /// <summary>
        /// Gets or sets the error.
        /// </summary>
        public Exception Error { get; set; }
    }
}
