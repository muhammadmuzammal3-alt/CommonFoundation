using CF.CommonFoundation.Api.Models;
using CF.Shared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services
{
    /// <summary>
    /// The configurations service interface.
    /// </summary>
    public interface IConfigurationsService
    {
        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>A delete response object.</returns>
        Task<DeleteResponse> BulkDelete(BulkDeleteModel model);

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A boolean indicating success or failure.</returns>
        Task<bool> Delete(int id);

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A delete response object.</returns>
        DeleteResponse DeleteAll(QueryStringParams queryStringParams);

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>MachineConfigurationModel object.</returns>
        Task<MachineConfigurationModel> Get(int id);

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>A list of MachineConfigurationModel.</returns>
        Task<IEnumerable<MachineConfigurationModel>> GetActive();

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An PagedResult.</returns>
        PagedResult<MachineConfigurationModel> GetAll(QueryStringParams queryStringParams);

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>MachineConfigurationModel object.</returns>
        Task<MachineConfigurationModel> Post(MachineConfigurationModel model);

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>MachineConfigurationModel object.</returns>
        Task<MachineConfigurationModel> Put(int id, MachineConfigurationModel model);

        /// <summary>
        /// Gets the machine configuration peripherals.
        /// </summary>
        /// <param name="id">The machine configuration id.</param>
        /// <returns>A Task.</returns>
        Task<IEnumerable<PeripheralModel>> GetPeripherals(int id);

        /// <summary>
        /// Gets the file url.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns>A file url string.</returns>
        string GetFileUrl(string path);

        /// <summary>
        /// Gets the machine configuration image paths.
        /// </summary>
        /// <param name="id">The machine configuration id.</param>
        /// <returns>A Task.</returns>
        Task<IEnumerable<string>> GetImagePaths(int id);

        /// <summary>
        /// Gets all image urls.
        /// </summary>
        /// <param name="id">The machine configuration id.</param>
        /// <returns>A Task.</returns>
        Task<List<MachineConfigurationImageModel>> GetAllImages(int id);
    }
}