using CF.Domain.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services
{
    /// <summary>
    /// The jwt token service.
    /// </summary>
    public interface IJWTTokenService
    {
        /// <summary>
        /// Generates the JWT token.
        /// </summary>
        /// <param name="userInfo">The user info.</param>
        /// <param name="allowedScreensList">The allowed screens list.</param>
        /// <returns>A Task.</returns>
        Task<string> GenerateJWTToken(UserEntity userInfo, List<string> allowedScreensList);
    }
}