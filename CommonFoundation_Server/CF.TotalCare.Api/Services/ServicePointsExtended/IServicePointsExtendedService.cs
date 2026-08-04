using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Services.ServicePoints;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.ServicePointsExtended
{
    /// <summary>
    /// The service points extended service.
    /// </summary>
    public interface IServicePointsExtendedService : IServicePointsService
    {
        /// <summary>
        /// Bulks the update with expression.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="filterExpression">The filter expression.</param>
        /// <returns>A Task.</returns>
        Task<GenericResponse<List<ServicePointModel>>> BulkUpdate(ServicePointsBulkUpdateBase model, string filterExpression);

        /// <summary>
        /// Bulks the update from model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        Task<GenericResponse<List<ServicePointModel>>> BulkUpdate(ServicePointsBulkUpdate model);
    }
}
