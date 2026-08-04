using CF.Auth.Api.Models;
using CF.Auth.Api.Services;
using CF.Auth.Api.Services.VerifyUser;
using CF.Domain.Core.Entities;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Controllers.v1
{
    /// <summary>
    /// The authentication controller.
    /// This controller is responsible for authenticating a user and if authenticated returns JWT token for corresponding api calls.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuthController : PilotBaseController
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;
        private readonly IPrivilegesService _privilegesService;
        private readonly IJWTTokenService _tokenService;
        private readonly IUserVerificationService _verifyUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthController"/> class.
        /// </summary>
        /// <param name="authService">The auth service.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="privilegesService">The privileges service.</param>
        /// <param name="tokenService">The Jwt token service.</param>
        /// <param name="verifyUser">User verification service.</param>
        public AuthController(IAuthService authService, 
            ILogger<AuthController> logger, 
            IPrivilegesService privilegesService,
            IJWTTokenService tokenService,
            IUserVerificationService verifyUser)
        {
            _authService = authService;
            _logger = logger;
            _privilegesService = privilegesService;
            _tokenService = tokenService;
            _verifyUser = verifyUser;
        }

        /// <summary>
        /// Authenticate the user and generates JWT token.
        /// </summary>
        /// <returns>User login result.</returns>
        /// <response code="200">JWT token and user Object</response>
        /// <response code="404">Error in case the user was not found.</response>
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidLoginCredentials);
            }

            // Validating if the passed data corresponds to a valid user
            var result = await _authService.ValidateUser(model);

            if (result.Error != null)
            {
                return BadRequest(new { result.Message, Errors = result.Error });
            }

            // If verification failed
            if (!result.IdentityResult.Succeeded)
            {
                var dictionary = new Dictionary<string, string>();

                // Collect all errors in a dictionary
                foreach (var error in result.IdentityResult.Errors)
                {
                    dictionary[error.Code] = error.Description;
                }

                // Passing the errors dictionary to the json response
                return BadRequest(new { result.Message, Errors = dictionary });
            }

            _logger.LogInformation("User logged in: {UserId}", result.User.Id);

            // Return user login json
            return await GetUserLoginResult(result.User);
        }

        /// <summary>
        /// Gets the user login result.
        /// </summary>
        /// <param name="user">The user object.</param>
        /// <returns>User model and jwt token as anonymous object.</returns>
        private async Task<IActionResult> GetUserLoginResult(UserEntity user)
        {
            // get user privileges model
            var model = await _privilegesService.GetUserPrivilegesAsync(user.Id);

            // valid user found, generate JWT token against the fetched user
            var token = await _tokenService.GenerateJWTToken(user, model.GetAllowedScreensList());

            //Check the user' organization is unixfor (i.e. organization Id = 1)
            bool isUnixforUser = new();
            if (user.Organization != null)
                isUnixforUser = user.Organization.Id.Equals(1);

            // Pass the user details and the generated token to the response
            return Ok(new
            {
                user = model,
                token,
                isUnixforUser
            });
        }

        /// <summary>
        /// Verifies the email of registered user (new user or email changed).
        /// </summary>
        /// <param name="model">The model containing user identity, token and code.</param>
        /// <returns>Returns user login result if email is verified successfully.</returns>
        [HttpGet]
        [AllowAnonymous]
        [Route("VerifyEmail")]
        public async Task<IActionResult> VerifyEmail([FromQuery] VerifyEmailModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            _logger.LogInformation("Verify email link requested for UserId: {UserId}", model.UserId);

            // Verifying user email
            var result = await _verifyUser.VerifyEmail(model);

            if (result.Error != null || !result.IdentityResult.Succeeded)
                return BadRequest(result.Message);

            if (model.Flag == 0)
                _logger.LogInformation("User email token verified successfully: {UserEmail}", result.User.Email);
            else
                _logger.LogInformation("User password reset token verified successfully: {UserId}", result.User.Id);

            // Return user login json
            return await GetUserLoginResult(result.User);
        }

        /// <summary>
        /// Verifies the password reset token of the user.
        /// </summary>
        /// <param name="model">The model containing user identity, token and code.</param>
        /// <returns>A success or failure message.</returns>
        [HttpPost]
        [AllowAnonymous]
        [Route("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            _logger.LogInformation("Forgot password requested for email: {Email}", model.Email);

            string errorMsg = await _verifyUser.SendPasswordResetLink(model.Email);
            if (string.IsNullOrEmpty(errorMsg))
            {
                _logger.LogInformation("Password reset link sent to email: {Email}", model.Email);
                return Ok(MsgKeys.PasswordResetSent);
            }
            return BadRequest(errorMsg);
        }
    }
}