using CF.Domain.Core.Entities;
using CF.Shared.Models.Constants;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.impl
{
    /// <summary>
    /// The jwt token service
    /// </summary>
    public class JWTTokenService : IJWTTokenService
    {
        private readonly IConfiguration _config;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthService"/> class.
        /// </summary>
        /// <param name="config">The config object to be Injected via IOC</param>
        public JWTTokenService(IConfiguration config)
        {
            _config = config;
        }

        /// <summary>
        /// Generates the JWT token.
        /// </summary>
        /// <param name="userInfo">The user info.</param>
        /// <param name="allowedScreensList">The allowed screens list.</param>
        /// <returns>A Task.</returns>
        public async Task<string> GenerateJWTToken(UserEntity userInfo, List<string> allowedScreensList)
        {
            return await Task.Run(() =>
            {
                // JWT private key from the config
                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config[IAuthConstants.JwtSecretKey]));

                // creating the credentials from the secret key
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                // creating the claims array for the JWT token
                var claims = new[]
                {
                    new Claim(IAuthConstants.UserId,userInfo.Id.ToString()),
                    new Claim(IAuthConstants.UserName, userInfo.UserName),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(IAuthConstants.Privileges, JsonConvert.SerializeObject(allowedScreensList)),
                };

                // Generating the token object
                var token = new JwtSecurityToken(
                    issuer: _config[IAuthConstants.JwtIssuer],
                    audience: _config[IAuthConstants.JwtAudience],
                    claims: claims,
                    expires: DateTime.Now.AddHours(24),
                    signingCredentials: credentials
                );

                // Writing the Token to a String
                return new JwtSecurityTokenHandler().WriteToken(token);
            });
        }
    }
}
