using CF.Domain.Core.Entities;
using CF.Shared.Models;
using CF.Shared.Models.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Shared.Services.Machines
{
    /// <summary>
    /// The machines service interface.
    /// </summary>
    public interface IMachinesService
    {
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        Task<MachineModel> Create(MachineModel model);

        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        Task<MachineAddBulkSNModel> CreateBulk(MachineAddBulkSNModel model);

        /// <summary>
        /// Deletes multiple entities by its ids.
        /// </summary>
        /// <param name="model">The model.</param>
        Task<DeleteResponse> Delete(BulkDeleteModel model);

        /// <summary>
        /// Deletes the entity by its id.
        /// </summary>
        /// <param name="id">The id.</param>
        Task<bool> Delete(int id);

        /// <summary>
        /// Deletes the entities by filter expression.
        /// </summary>
        /// <param name="filterExpression">The filter expression.</param>
        DeleteResponse Delete(string filterExpression);

        /// <summary>
        /// Gets all active.
        /// </summary>
        /// <returns>A list of entities.</returns>
        Task<List<MachineModel>> GetAllActive();

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        Task<MachineModel> GetById(int id);

        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        PagedResult<MachineModel> GetPagedResult(QueryStringParams queryStringParams);

        /// <summary>
        /// Converts entity to its Model.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <returns>The Model.</returns>
        MachineModel ToModel(MachineEntity entity);

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        Task<MachineModel> Update(MachineModel model);

        /// <summary>
        /// Update multiple machines.
        /// </summary>
        /// <param name="model">The bulk update model.</param>
        /// <returns>A Task.</returns>
        Task BulkUpdate(MachineBulkUpdateModel model);

        /// <summary>
        /// Update multiple machines.
        /// </summary>
        /// <param name="model">The bulk update model.</param>
        /// <param name="filterExpression">The filter expression.</param>
        /// <returns>A Task.</returns>
        Task BulkUpdate(MachineBulkUpdateBaseModel model, string filterExpression);

        /// <summary>
        /// Gets the machine image paths.
        /// </summary>
        /// <param name="id">The machine id.</param>
        /// <returns>Machine image paths.</returns>
        Task<IEnumerable<string>> GetImagePaths(int id);

        /// <summary>
        /// Gets all the image urls.
        /// </summary>
        /// <param name="id">The machine id.</param>
        /// <returns>A Task.</returns>
        Task<List<MachineImageModel>> GetAllImages(int id);
    }
}