using CF.Auth.Api.Models;
using CF.Shared.Models.Privileges;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services
{
    /// <summary>
    /// Interface for authentication service
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Validates the user.
        /// </summary>
        /// <param name="loginModel">The login Model.</param>
        /// <returns>User login result containing appropriate message if login failed.</returns>
        Task<UserLoginResultModel> ValidateUser(LoginModel loginModel);

        /// <summary>
        /// Registers the user.
        /// </summary>
        /// <param name="registrationModel">The registration Model.</param>
        /// <returns>A thread task to return the MS identity result.</returns>
        Task<UserRegistrationResultModel> RegisterUser(UserReadModel registrationModel);

        /// <summary>
        /// Updates the user.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        Task<UserRegistrationResultModel> UpdateUser(UserReadModel model);

        /// <summary>
        /// Updates the user credentials.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        Task<UserRegistrationResultModel> UpdateUserCredentials(UserCredentialsModel model);
    }
}
