using CF.Auth.Api.Models;
using CF.Shared.Models.Privileges;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services
{
    /// <summary>
    /// Interface for Screen Preferences service
    /// </summary>
    public interface IScreenPreferencesService
    {
        /// <summary>
        /// Adds the screen preferences.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="screenId">The screen id.</param>
        /// <returns>A Task.</returns>
        Task<UserScreenPreferenceModel> AddScreenPreferences(int userId, int screenId);
        /// <summary>
        /// Gets all the preferences.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>A Task of action result.</returns>
        Task<IEnumerable<int>> GetAllPreferences(int userId);
        /// <summary>
        /// Adds the screen preferences.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="screenId">The screen id.</param>
        /// <returns>A Task.</returns>
        Task<String> RemoveScreenPreferences(int userId, int screenId);

        /// <summary>
        /// Adds Screen PageSize Preferences
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="screenId"></param>
        /// <param name="pageSize"></param>
        Task<PageSizePreferenceModel> AddScreenPageSizePreferences(int userId, int screenId, int pageSize);
    }
}
