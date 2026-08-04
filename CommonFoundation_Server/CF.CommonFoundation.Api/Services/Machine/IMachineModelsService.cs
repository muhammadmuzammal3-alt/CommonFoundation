using CF.CommonFoundation.Api.Models;
using CF.Shared.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services
{
    /// <summary>
    /// The machine models service interface.
    /// </summary>
    public interface IMachineModelsService
    {
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <param name="context"></param>
        /// <returns>A Task.</returns>
        Task<MachineModelModel> Create(MachineModelModel model, HttpContext context);

        /// <summary>
        /// Creates the Peripherals.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="peripheralIds"></param>      
        /// <returns>A Task.</returns>
        Task<List<int>> CreatePeripherals(int id, List<int> peripheralIds);

        /// <summary>
        /// Delete the entities.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        Task<DeleteResponse> Delete(BulkDeleteModel model);

        /// <summary>
        /// Delete the entity.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A Task.</returns>

        Task<bool> Delete(int id);

        /// <summary>
        /// Delete the entity by filter expression.
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns>A DeleteResponse.</returns>
        DeleteResponse Delete(string filterExpression);

        /// <summary>
        /// Get all active entities.
        /// </summary>
        /// <returns>A Task.</returns>
        Task<List<MachineModelModel>> GetAllActive();

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        Task<MachineModelModel> GetById(int id);

        /// <summary>
        /// Gets machine peripherals.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        Task<List<PeripheralModel>> GetMachinePeripherals(int id);

        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        PagedResult<MachineModelModel> GetPagedResult(QueryStringParams queryStringParams);

        /// <summary>
        /// Update the entity.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <param name="context"></param>
        /// <returns>A Task.</returns>
        Task<MachineModelModel> Update(int id, MachineModelModel model, HttpContext context);
    }
}