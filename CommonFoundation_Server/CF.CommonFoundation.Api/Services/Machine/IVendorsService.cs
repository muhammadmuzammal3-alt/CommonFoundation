using CF.Shared.Models;
using CF.Shared.Models.Models.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Machine
{
    /// <summary>
    /// Interface Vendors Service
    /// </summary>
    public interface IVendorsService
    {

        /// <summary>
        /// GetPagedResult
        /// </summary>
        /// <param name="queryStringParams"></param>
        /// <returns></returns>
        Shared.Models.PagedResult<IdCodeIntNameModelBase> GetPagedResult(QueryStringParams queryStringParams);

        /// <summary>
        /// GetAllActive
        /// </summary>
        /// <returns></returns>
        Task<List<IdCodeIntNameModelBase>> GetAllActive();

        /// <summary>
        /// GetById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<IdCodeIntNameModelBase> GetById(int id);

        /// <summary>
        /// Create
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<IdCodeIntNameModelBase> Create(IdCodeIntNameModelBase model);

        /// <summary>
        /// Update
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<IdCodeIntNameModelBase> Update(IdCodeIntNameModelBase model);

        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> Delete(int id);

        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<DeleteResponse> Delete(BulkDeleteModel model);

        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns></returns>
        DeleteResponse Delete(string filterExpression);

    }
}
