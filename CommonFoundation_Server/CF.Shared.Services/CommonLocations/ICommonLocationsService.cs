using CF.Shared.Models;
using CF.Shared.Models.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Shared.Services.CommonLocations
{
    /// <summary>
    /// Interface for Common Location Service
    /// </summary>
    public interface ICommonLocationsService
    {
        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>Location Model</returns>
        public PagedResult<LocationModel> GetAll(QueryStringParams? queryStringParams);

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>List of active location services.</returns>
        public Task<object> GetActive();

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null, if not found</returns>
        public Task<LocationModel> Get(int id);

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        /// <returns>Null, if the model state is invalid</returns>
        public Task<LocationModel> Post(LocationModel model);

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null, if model state is not valid.</returns>
        public Task<LocationModel> Put(int id, LocationModel model);

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        public Task<string> Delete(int id);

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Delete Response.</returns>
        /// <returns>Null, if model state is not valid.</returns>
        [HttpPost("BulkDelete")]
        public Task<DeleteResponse> BulkDelete(BulkDeleteModel model);

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>Delete Response.</returns>
        /// <returns>Null, if model state is not valid.</returns>
        [HttpDelete]
        public DeleteResponse DeleteAll([FromQuery] QueryStringParams? queryStringParams);

        Task<List<AllContactsModel>> GetContacts(int locationId);
    }
}
