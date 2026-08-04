using CF.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Shared.Services.HolidayProfiles
{
    /// <summary>
    /// Interface for Holiday Profiles Service
    /// </summary>
    public interface IHolidayProfilesService
    {
        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>PagedResult of Holiday Profile Model</returns>
        public PagedResult<HolidayProfileModel> GetAll(QueryStringParams? queryStringParams);

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An list of all active holiday profile models.</returns>
        public Task<List<HolidayProfileModel>> GetActive();

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null, if not found.</returns>
        public Task<HolidayProfileModel> Get(int id);

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An HolidayProfileModel.</returns>
        public Task<HolidayProfileModel> Post(HolidayProfileModel model);

        /// <summary>
        /// Check if record with same name exists.
        /// </summary>
        /// <param name="model">The holiday profile model.</param>
        /// <returns>true, returns error message, else returns empty string.</returns>
        public string Exists(HolidayProfileModel model);

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>String reponse.</returns>
        public Task<HolidayProfileModel> Put(int id, HolidayProfileModel model);

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        public Task<string> Delete(int id);

        /// <summary>
        /// Gets the holiday profiles of a specific organization.
        /// </summary>
        /// <param name="organizationId">The id of the organization.</param>
        /// <returns>An object containing list of holiday profiles.</returns>
        public IEnumerable<HolidayProfileModel> GetByOrganizationId(int organizationId);

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        /// <returns>Null if the model state is invalid</returns>
        public Task<DeleteResponse> BulkDelete(BulkDeleteModel model);

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        public DeleteResponse DeleteAll([FromQuery] QueryStringParams? queryStringParams);
    }
}
