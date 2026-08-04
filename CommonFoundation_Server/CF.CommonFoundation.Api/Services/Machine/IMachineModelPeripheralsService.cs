using CF.CommonFoundation.Api.Models;
using CF.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services
{
    /// <summary>
    /// The machine model peripherals service interface.
    /// </summary>
    public interface IMachineModelPeripheralsService
    {
        /// <summary>
        /// Gets all active.
        /// </summary>
        /// <returns>A list of entities.</returns>
        Task<List<MachineModelPeripheralModel>> GetAllActive();

        /// <summary>
        /// Gets the peripherals.
        /// </summary>
        /// <param name="machineModelId"></param>
        /// <param name="queryStringParams"></param>
        /// <returns>A ActionResult.</returns>
        Task<List<PeripheralModel>> GetPeripherals(int machineModelId, [FromQuery] QueryStringParams? queryStringParams);

        /// <summary>
        /// Gets the peripheral excluding existing active machine model peripherals.
        /// </summary>
        /// <param name="machineModelId"></param>
        /// <param name="queryStringParams"></param>
        /// <returns>A ActionResult.</returns>
        Task<List<PeripheralModel>> GetExcluding(int machineModelId, [FromQuery] QueryStringParams? queryStringParams);

        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        Task<BulkInsertMachineModelPeripheralModel> Create(BulkInsertMachineModelPeripheralModel model);

        /// <summary>
        /// Deletes multiple entities by its ids.
        /// </summary>
        /// <param name="model">The model.</param>
        Task<bool> Delete(BulkDeleteModel model);

        /// <summary>
        /// Deletes the entity by its id.
        /// </summary>
        /// <param name="id">The id.</param>
        Task<bool> Delete(int id);

        /// <summary>
        /// Deletes the entities by filter expression.
        /// </summary>
        /// <param name="filterExpression">The filter expression.</param>
        Task<bool> Delete(string filterExpression);

    }
}