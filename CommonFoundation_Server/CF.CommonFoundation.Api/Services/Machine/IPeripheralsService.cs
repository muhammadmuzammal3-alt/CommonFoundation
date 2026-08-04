using CF.Shared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services
{

    /// <summary>
    /// The Peripherals Service interface.
    /// </summary>

    public interface IPeripheralsService
    {
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        Task<PeripheralModel> Create(PeripheralModel model);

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
        Task<List<PeripheralModel>> GetAllActive();

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        Task<PeripheralModel> GetById(int id);

        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        PagedResult<PeripheralModel> GetPagedResult(QueryStringParams queryStringParams);


        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        Task<PeripheralModel> Update(PeripheralModel model);

    }
}