using CF.Shared.Models;
using CF.Shared.Models.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Shared.Services.Localizations
{
    public interface ILocalizationsService
    {
        /// <summary>
        /// Adds new key in localization data
        /// </summary>
        /// <param name="key">The key required to be added</param>
        /// <param name="value">The value required to be added</param>
        /// <param name="screenId">The screen id</param>
        /// <returns>Task</returns>
        public void UpsertKey(string key, string value, int screenId);

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>PagedResult of Localization Model</returns>
        PagedResult<LocalizationModel> GetAll([FromQuery] QueryStringParams? queryStringParams);

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An list of all active Localization models.</returns>
        Task<List<LocalizationModel>> GetActive();

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null, if not found.</returns>
        Task<LocalizationModel> Get(int id);

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An LocalizationModel.</returns>
        LocalizationModel Post(LocalizationModel model);

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>String reponse.</returns>
        LocalizationModel Put(LocalizationModel model);

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        string Delete(int id);

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        DeleteResponse DeleteAll([FromQuery] QueryStringParams? queryStringParams);

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        /// <returns>Null if the model state is invalid</returns>
        Task<DeleteResponse> BulkDelete(BulkDeleteModel model);

        /// <summary>
        /// Get key
        /// </summary>
        /// <param name="screenId"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string CreateUniqueKey(string key, int screenId) => $"{key}_{screenId}";
    }
}
