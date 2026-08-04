namespace CF.Shared.Models.Constants
{
    /// <summary>
    /// The auth configuration property names.
    /// </summary>
    public interface IAuthConstants
    {
        /// <summary>
        /// The jwt token issuer configuration property name.
        /// </summary>
        public const string JwtIssuer = "Jwt:Issuer";

        /// <summary>
        /// The jwt token audience configuration property name.
        /// </summary>
        public const string JwtAudience = "Jwt:Audience";

        /// <summary>
        /// The jwt secret key configuration property name.
        /// The secret key will be used to encrypt jwt token.
        /// </summary>
        public const string JwtSecretKey = "Jwt:SecretKey";
        
        /// <summary>
        /// The user name claim configuration property name.
        /// The user name of the user for which the token is being generated.
        /// </summary>
        public const string UserName = nameof(UserName);

        /// <summary>
        /// The user ID claim configuration property ID.
        /// The user ID of the user for which the token is being generated.
        /// </summary>
        public const string UserId = nameof(UserId);

        /// <summary>
        /// The privileges claim name.
        /// </summary>
        public const string Privileges = nameof(Privileges);

        /// <summary>
        /// The corelation id.
        /// </summary>
        public const string CorelationId = nameof(CorelationId);
    }
}
