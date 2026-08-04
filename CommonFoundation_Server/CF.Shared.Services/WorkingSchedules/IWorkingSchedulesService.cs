using CF.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Shared.Services.WorkingSchedules
{
    /// <summary>
    /// The Working Schedule Service
    /// </summary>
    public interface IWorkingSchedulesService
    {
        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>Paged Result of Working Schedule</returns>
        public PagedResult<WorkingScheduleModel> GetAll(QueryStringParams? queryStringParams);

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An list of working Schedule models</returns>
        public Task<IEnumerable<WorkingScheduleModel>> GetActive();

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An working schedule model</returns>
        /// <returns>null, if the model not found</returns>
        public Task<WorkingScheduleModel> Get(int id);

        /// <summary>
        /// Check if record with same name exists.
        /// </summary>
        /// <param name="model">The working schedule model.</param>
        /// <returns>true, returns error message, else returns empty string.</returns>
        public string Exists(WorkingScheduleModel model);

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>Working Schedule</returns>
        public Task<WorkingScheduleModel> Post(WorkingScheduleModel model);

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        Task<WorkingScheduleModel> Put(int id, WorkingScheduleModel model);

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        public Task<string> Delete(int id);

        /// <summary>
        /// Gets the working schedules of a specific organization.
        /// </summary>
        /// <param name="organizationId">The id of the organization.</param>
        /// <returns>An object containing list of working schedules.</returns>
        public IEnumerable<WorkingScheduleModel> GetByOrganizationId(int organizationId);

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        public Task<DeleteResponse> BulkDelete(BulkDeleteModel model);

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        public DeleteResponse DeleteAll([FromQuery] QueryStringParams? queryStringParams);
    }
}
