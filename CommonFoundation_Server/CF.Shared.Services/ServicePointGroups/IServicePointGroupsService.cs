using CF.Shared.Models;
using CF.Shared.Models.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Shared.Services.ServicePointGroups
{
    /// <summary>
    /// The service point group service interface.
    /// </summary>
    public interface IServicePointGroupsService
    {
        /// <summary>
        /// Gets all active.
        /// </summary>
        /// <returns>A list of entities.</returns>
        Task<List<ServicePointGroupModel>> GetAllActive();

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        Task<ServicePointGroupModel> GetById(int id);

        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        PagedResult<ServicePointGroupModel> GetPagedResult(QueryStringParams queryStringParams);

        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        Task<ServicePointGroupModel> Create(ServicePointGroupModel model);

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        Task<ServicePointGroupModel> Update(ServicePointGroupModel model);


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
        /// Gets the service points.
        /// </summary>
        /// <param name="servicePointGroupId">The service point group id.</param>
        /// <returns>A Task.</returns>
        Task<List<ServicePointModel>> GetServicePoints(int servicePointGroupId);


        /// <summary>
        /// Gets the user groups.
        /// </summary>
        /// <param name="servicePointGroupId">The service point group id.</param>
        /// <returns>A Task.</returns>
        Task<List<UserGroupModel>> GetUserGroups(int servicePointGroupId);

        /// <summary>
        /// Gets the locations information against service points assicated with service point group.
        /// </summary>
        /// <param name="servicePointGroupId">The service point group id.</param>
        /// <returns>A Task.</returns>
        Task<object> GetLocations(int servicePointGroupId);

        Task<List<AllContactsModel>> GetContacts(int servicePointGroupId);
    }
}