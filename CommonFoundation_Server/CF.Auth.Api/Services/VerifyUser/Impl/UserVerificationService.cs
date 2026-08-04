using CF.Auth.Api.Helpers;
using CF.Auth.Api.Models;
using CF.Auth.Api.Services.impl;
using CF.Communication.Core.Constants;
using CF.Communication.Core.Models;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Mvc.Extensions;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Text;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.VerifyUser.Impl
{
    /// <summary>
    /// The user verification service.
    /// </summary>
    public class UserVerificationService : IUserVerificationService
    {
        /// <summary>
        /// The email confirmation call back url.
        /// </summary>
        const string EmailConfirmationCallBackUrl = "EmailConfirmationCallBackUrl";

        /// <summary>
        /// The login provider.
        /// </summary>
        const string LoginProvider = "Unixfor";

        /// <summary>
        /// The email confirmation link id.
        /// </summary>
        const int EmailConfirmationLinkId = 0;

        /// <summary>
        /// The password reset link id.
        /// </summary>
        const int PasswordResetLinkId = 1;

        private readonly IConfiguration _config;
        private readonly UserManager<UserAuthEntity> _userManager;
        private readonly IEventSender _sender;
        private readonly ILogger<AuthService> _logger;
        private readonly IRepository<UserEntity> _userRepository;
        private readonly CFDbContext _context;
        private readonly string _corelationId;
        private readonly int _verificationTokenExpirationInHours;
        private readonly bool _verificationTokenCanBeUsedOnlyOnce;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserVerificationService"/> class.
        /// </summary>
        /// <param name="config">The config.</param>
        /// <param name="userManager">The user manager.</param>
        /// <param name="context">The context.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="httpContext">The http context.</param>
        /// <param name="logger">The logger.</param>
        public UserVerificationService(IConfiguration config,
            UserManager<UserAuthEntity> userManager,
            CFDbContext context,
            IEventSender sender,
            IHttpContextAccessor httpContext,
            ILogger<AuthService> logger)
        {
            _config = config;
            _sender = sender;
            _logger = logger;
            _userManager = userManager;
            _userRepository = new GenericRepository<UserEntity>(context);
            _context = context;
            _corelationId = httpContext.HttpContext.GetCorelationId();
            _verificationTokenExpirationInHours = _config.GetValue<int>("VerificationTokenExpirationInHours");
            _verificationTokenCanBeUsedOnlyOnce = _config.GetValue<bool>("VerificationTokenCanBeUsedOnlyOnce");
        }

        /// <summary>
        /// Confirms the email.
        /// </summary>
        /// <param name="identityUser">The identity user.</param>
        /// <returns>A Task.</returns>
        public async Task SendEmailConfirmation(UserAuthEntity identityUser)
        {
            try
            {
                var token = Guid.NewGuid().ToString();

                //var originalToken = await _userManager.GenerateEmailConfirmationTokenAsync(identityUser);

                var result = await _userManager.SetAuthenticationTokenAsync(identityUser, LoginProvider, GetTokenName(EmailConfirmationLinkId), token);

                if (!result.Succeeded) throw new Exception("Cannot save email confirmation token");

                var callbackUrl = GenerateCallbackUrl(EmailConfirmationLinkId, identityUser.Id, identityUser.Email, token);

                var model = new MailMessageModel(_corelationId);

                model.To.Add(identityUser.Email);
                model.Subject = "Confirm your account";
                model.Body = "Please confirm your account by clicking on the following link: <a href=\""
                                                   + callbackUrl
                                                   + "\">Confirm Email</a>";

                var msg = new MQEvent<MailMessageModel>(CommunicationConstants.SendEmailQueue, model);

                _sender.SendEvent(msg);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to send email to {UserEmail} UserId: {UserId}", identityUser.Email, identityUser.Id);
            }
        }

        /// <summary>
        /// Generates the callback url.
        /// </summary>
        /// <param name="flag">The flag.</param>
        /// <param name="userId">The user id.</param>
        /// <param name="email">The email address.</param>
        /// <param name="token">The token.</param>
        /// <returns>A string.</returns>
        private string GenerateCallbackUrl(int flag, string userId, string email, string token)
        {
            _logger.LogInformation("Token Sent: {flag}, {userId}, {email}, {token}", flag, userId, email, token);

            var model = new VerifyEmailModel
            { 
                Flag = flag, 
                UserId = userId, 
                Email = email, 
                Token = token,
                TTL = DateTime.UtcNow.AddHours(_verificationTokenExpirationInHours) 
            };

            model.Token = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(model)));

            return $"{_config[EmailConfirmationCallBackUrl]}?token={model.Token}";
        }

        /// <summary>
        /// Resets the password.
        /// </summary>
        /// <param name="identityUser">The identity user.</param>
        /// <returns>A Task.</returns>
        private async Task SendPasswordResetLink(UserAuthEntity identityUser)
        {
            try
            {
                var token = Guid.NewGuid().ToString();

                //var originalToken = await _userManager.GeneratePasswordResetTokenAsync(identityUser);

                var result = await _userManager.SetAuthenticationTokenAsync(identityUser, LoginProvider, GetTokenName(PasswordResetLinkId), token);

                if (!result.Succeeded) throw new Exception("Cannot save password reset token.");

                var callbackUrl = GenerateCallbackUrl(PasswordResetLinkId, identityUser.Id, identityUser.Email, token);

                var model = new MailMessageModel(_corelationId);

                model.To.Add(identityUser.Email);
                model.Subject = "Reset your password";
                model.Body = "Please reset your password by clicking on the following link: <a href=\""
                                                   + callbackUrl
                                                   + "\">Reset Password</a>";

                var msg = new MQEvent<MailMessageModel>(CommunicationConstants.SendEmailQueue, model);

                _sender.SendEvent(msg);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to send email to {UserEmail} UserId: {UserId}", identityUser.Id, identityUser.Email);
            }
        }

        /// <summary>
        /// check whether base64 string is valid or not
        /// </summary>
        /// <param name="base64"></param>
        /// <returns>bool value</returns>
        public bool IsValidBase64String(string base64)
        {
            var buffer = new Span<byte>(new byte[base64.Length]);
            return Convert.TryFromBase64String(base64, buffer, out _);
        }

        /// <summary>
        /// Verifies the email.
        /// </summary>
        /// <param name="model">The verify email model.</param>
        /// <returns>An UserRegistrationResult.</returns>
        public async Task<UserLoginResultModel> VerifyEmail(VerifyEmailModel model)
        {
            var result = new UserLoginResultModel()
            {
                IdentityResult = IdentityResult.Failed(),
                Message = MsgKeys.InvalidToken
            };

            if (!IsValidBase64String(model.Token)) return result;

            var decodedToken = Encoding.UTF8.GetString(Convert.FromBase64String(model.Token));

            model = JsonConvert.DeserializeObject<VerifyEmailModel>(decodedToken);

            _logger.LogInformation("Token received: {flag}, {userId}, {token}, {email}", model.Flag, model.UserId, model.Token, model.Email);

            // Return failure if token is expired
            if (model.TTL.Subtract(DateTime.UtcNow).Seconds < 0) return result;

            using (var transaction = _userRepository.GetTransaction())
            {
                try
                {
                    var authUser = await _userManager.FindByIdAsync(model.UserId);
                    if (authUser == null) return result;

                    // Verify email
                    if (string.Compare(model.Email, authUser.Email, true) != 0) return result;

                    // Get token name
                    var tokenName = GetTokenName(model.Flag);

                    // Get token saved in database
                    var token = await _userManager.GetAuthenticationTokenAsync(authUser, LoginProvider, tokenName);

                    // Verify token
                    if (string.Compare(model.Token, token, true) != 0) return result;

                    if (model.Flag == EmailConfirmationLinkId)
                    {
                        if (authUser.EmailConfirmed)
                        {
                            result.IdentityResult = IdentityResult.Success;
                            result.Message = MsgKeys.EmailConfirmationLinkSuccess;
                        }
                        else
                        {
                            token = await _userManager.GenerateEmailConfirmationTokenAsync(authUser);
                            result.IdentityResult = await _userManager.ConfirmEmailAsync(authUser, token);
                        }
                    }
                    else
                    {
                        token = await _userManager.GeneratePasswordResetTokenAsync(authUser);
                        result.IdentityResult = await _userManager.ResetPasswordAsync(authUser, token, PasswordGenerator.GenerateRandomPassword());
                    }

                    // Return user if successfull
                    if (result.IdentityResult.Succeeded)
                    {
                        if (_verificationTokenCanBeUsedOnlyOnce)
                            await _userManager.RemoveAuthenticationTokenAsync(authUser, LoginProvider, tokenName);

                        result.User = await _userRepository.GetById(authUser.UserId);
                        transaction.Commit();
                    }
                    else
                    {
                        transaction.Rollback();
                    }
                }
                catch (Exception e)
                {
                    result.Error = e;
                    transaction.Rollback();

                    _logger.LogError(e, "Unable to verify email {email} of UserId: {UserId}", model.Email, model.UserId);
                }
            }
            return result;
        }

        /// <summary>
        /// Resends the email confirmation.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>True if email sent successfully, else returns false.</returns>
        public async Task<bool> ResendEmailConfirmation(int userId)
        {
            try
            {
                var identityUser = await _context.UserAuth.FirstOrDefaultAsync(_ => _.UserId == userId);
                if (identityUser != null)
                {
                    await SendEmailConfirmation(identityUser);
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Resend Email confirmation failure");
            }
            return false;
        }

        /// <summary>
        /// Sends the forgot password link to user's email address.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <returns>Empty string if email sent successfully, else returns error message.</returns>
        public async Task<string> SendPasswordResetLink(string email)
        {
            try
            {
                var identityUser = await _context.UserAuth.FirstOrDefaultAsync(_ => _.Email == email);
                if (identityUser != null)
                {
                    if (identityUser.EmailConfirmed)
                    {
                        await SendPasswordResetLink(identityUser);
                        return string.Empty;
                    }
                    else
                        return MsgKeys.EmailNotVerified;
                }
                return MsgKeys.EmailNotFound;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);

                return MsgKeys.UnknownFailure;
            }
        }

        /// <summary>
        /// Gets the token name.
        /// </summary>
        /// <param name="tokenId">The token id.</param>
        /// <returns>A string.</returns>
        private string GetTokenName(int tokenId)
        {
            return tokenId == EmailConfirmationLinkId ? "EmailConfirmationToken" : "PasswordResetToken";
        }
    }
}
