using CF.Auth.Api.Models;
using CF.Shared.Models;
using CF.Shared.Models.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.Screens
{
    /// <summary>
    /// Interface for Screen service
    /// </summary>
    public interface IScreensService
    {
        /// <summary>
        /// Get All Screens.
        /// </summary>
        /// <param name="queryStringParams">Optional QueryStringParams (from request query string) for filtering, ordering and paging of data</param>
        /// <returns>A list of screen model.</returns>
        public PagedResult<ScreensModel> GetScreens([FromQuery] QueryStringParams? queryStringParams);

        /// <summary>
        /// Get All Screens.
        /// </summary>
        /// <returns>List of screens model.</returns>
        Task<IEnumerable<ScreensModel>> GetAllScreens();

        /// <summary>
        /// Get specific screen by its Id.
        /// </summary>
        /// <param name="id">Id of the required screen</param>
        /// <returns>Screens model.</returns>
        public Task<ScreensModel> GetScreen(int id);

        /// <summary>
        /// Get List of Screen Elements by its ScreenId.
        /// </summary>
        /// <param name="screenId">Id of the screen.</param>
        /// <returns>List of screen elements.</returns>
        Task<IEnumerable<ScreenElementModel>> GetElementsByScreenId(int screenId);

        /// <summary>
        /// Creates new screen.
        /// </summary>
        /// <param name="model">The screens model.</param>
        /// <returns>An object of newly created screen model.</returns>
        public ScreensModel PostScreen(ScreensModel model);

        /// <summary>
        /// Updates the screen.
        /// </summary>
        /// <param name="id">id of screen that is being updated.</param>
        /// <param name="model">The screens model.</param>
        /// <returns>An object of updated screen model.</returns>
        public ScreensModel PutScreen(int id, ScreensModel model);

        /// <summary>
        /// Creates multiple screens.
        /// </summary>
        /// <param name="screenNames">The list of screen names that needs to be created.</param>
        /// <returns>A success or failure message.</returns>
        public string PostAll(List<string> screenNames);

        /// <summary>
        /// Temp
        /// </summary>
        /// <returns></returns>
        List<AllPrivilegesModel> GetAllPrivileges();
    }
}
