using CF.Audit.Api.Models;
using CF.Core.Entities;
using CF.Domain.Core.Entities;
using CF.Shared.Models;
using System.Collections.Generic;

namespace CF.Audit.Api.Services
{
    /// <summary>
    /// The Audit service interface.
    /// </summary>
    public interface IAuditService
    {
        /// <summary>
        /// Create Audit Log.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>An ExportLogModel object.</returns>
        ExportLogModel Create(ExportLogModel model);

        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        PagedResult<AuditEntity> GetPagedResult(QueryStringParams queryStringParams);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        void AddTableAndUser(AuditEntity entity);

        /// <summary>
        /// Get all tables
        /// </summary>
        /// <returns></returns>
        List<AuditTableEntity> GetTables();

        /// <summary>
        /// Get all users
        /// </summary>
        /// <returns></returns>
        List<AuditUserEntity> GetUsers();
    }
}