using CF.Shared.Models;
using CF.Shared.Models.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Shared.Services.ServicePoints
{
    /// <summary>
    /// The service points service interface.
    /// </summary>
    public interface IServicePointsService
    {
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        Task<ServicePointModel> Create(ServicePointModel model);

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
        Task<List<ServicePointModel>> GetAllActive();

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        Task<ServicePointModel> GetById(int id);


        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        Task<List<SPActivationHistoryModel>> GetActivationHistoryById(int id);

        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        PagedResult<ServicePointModel> GetPagedResult(QueryStringParams queryStringParams);


        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        ServicePointModel Update(ServicePointUpdateModel model);

        /// <summary>
        /// AddServicePointGroups.
        /// </summary>
        /// <param name="servicePointId"></param>
        /// <param name="servicePointGroupIds"></param>      
        void AddServicePointGroups(int servicePointId, int[] servicePointGroupIds);

        /// <summary>
        /// GetServicePoints.
        /// </summary>
        /// <param name="servicePointId"></param>
        /// <returns>A Task.</returns>
        Task<List<ServicePointGroupModel>> GetServicePoints(int servicePointId);

        /// <summary>
        /// Bulks the update with expression.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="filterExpression">The filter expression.</param>
        /// <returns>A Task.</returns>
        Task<string> BulkUpdate(SPsBulkUpdateBase model, string filterExpression);

        /// <summary>
        /// Bulks the update from model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        Task<string> BulkUpdate(SPsBulkUpdate model);

        Task<List<AllContactsModel>> GetContacts(int servicePointId);
    }
}