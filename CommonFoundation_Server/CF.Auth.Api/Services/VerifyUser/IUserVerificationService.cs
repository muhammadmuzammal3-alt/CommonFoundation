using CF.Auth.Api.Models;
using CF.Domain.Core.Entities;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.VerifyUser
{
    /// <summary>
    /// The user verification service.
    /// </summary>
    public interface IUserVerificationService
    {
        /// <summary>
        /// Confirms the email.
        /// </summary>
        /// <param name="identityUser">The identity user.</param>
        /// <returns>A Task.</returns>
        Task SendEmailConfirmation(UserAuthEntity identityUser);

        /// <summary>
        /// Resends the email confirmation.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>A Task.</returns>
        Task<bool> ResendEmailConfirmation(int userId);

        /// <summary>
        /// Sends the password reset link.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>A Task.</returns>
        Task<string> SendPasswordResetLink(string email);

        /// <summary>
        /// Verifies the email.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        Task<UserLoginResultModel> VerifyEmail(VerifyEmailModel model);
    }
}