using CF.CommonFoundation.Api.Models;
using CF.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services
{
    /// <summary>
    /// The machine model images service interface.
    /// </summary>
    public interface IMachineModelImagesService
    {
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="machineModelId"></param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        Task<MachineModelImageModel> Create(int machineModelId, [FromForm] FileModel model);


        /// <summary>
        /// Gets all the machine model images of machine model id.
        /// </summary>
        /// <param name="machineModelId">The id of the entity.</param> 
        /// <returns>A Task.</returns>
        Task<List<MachineModelImageModel>> GetAll(int machineModelId);

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        Task<MachineModelImageModel> GetById(int id);


        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="machineModelId"></param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        Task<MachineModelImageModel> Update(int machineModelId, [FromForm] FileModel model);


        /// <summary>
        /// Deletes the entity by its id.
        /// </summary>
        /// <param name="id">The id.</param>
        Task<bool> Delete(int id);


    }
}