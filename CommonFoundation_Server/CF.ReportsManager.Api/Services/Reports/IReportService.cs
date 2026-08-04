using CF.Domain.Core.Entities;
using CF.ReportsManager.Api.Controllers.v1.Common;
using CF.ReportsManager.Api.Models;
using CF.Shared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.ReportsManager.Api.Services.Reports
{
    /// <summary>
    /// Interface for Report Service
    /// </summary>
    public interface IReportService
    {
        /// <summary>
        /// Get the List of data sources.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        /// <returns>List of data sources.</returns>
        List<DataSourceModel> GetDataSources();

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An list of all active ReportTypes.</returns>
        Task<IEnumerable<ReportTypesModel>> GetReportTypes();

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <param name="file"></param>
        /// <returns>An ActionResult.</returns>
        /// <returns>An null if input parameters are not valid.</returns>
        ReportsModel Post(ReportsModel model, IFormFile file);

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <param name="file"></param>
        /// <returns>A Task.</returns>
        /// <returns>Null if input parameters are invalid.</returns>
        Task<ReportsModel> Put(int id, ReportsModel model, IFormFile file);

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A AdminReports Model.</returns>
        Task<ReportsModel> Get(int id);

        /// <summary>
        /// Download the Report.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>Download Report.</returns>
        Task<FileContentResult> DownloadReport(AdminReportsController controller, int id);

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        Task<PagedResult<ReportsModel>> GetAll([FromQuery] QueryStringParams? queryStringParams);

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An list of all active AdminReports.</returns>
        Task<IEnumerable<ReportsModel>> GetActive();

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        string Delete(int id);

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        public DeleteResponse BulkDelete(BulkDeleteModel model);

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        DeleteResponse DeleteAll([FromQuery] QueryStringParams? queryStringParams);
    }
}
