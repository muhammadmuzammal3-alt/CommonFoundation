using CF.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Common
{
    /// <summary>
    /// Interface for Address service
    /// </summary>
    public interface IAddressesService
    {
        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        Task<PagedResult<AddressModel>> GetAll([FromQuery] QueryStringParams? queryStringParams);
        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An list of all active addresses.</returns>
        Task<IEnumerable<AddressModel>> GetActive();

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A address Model.</returns>
        Task<AddressModel> Get(int id);
        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        /// <returns>An null if input parameters are not valid.</returns>
        AddressModel Post(AddressModel model);
        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null if input parameters are invalid.</returns>
        Task<AddressModel> Put(int id, AddressModel model);

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        Task<String> Delete(int id);

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        String BulkDelete(BulkDeleteModel model);
        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        String DeleteAll([FromQuery] QueryStringParams? queryStringParams);
    }
}
