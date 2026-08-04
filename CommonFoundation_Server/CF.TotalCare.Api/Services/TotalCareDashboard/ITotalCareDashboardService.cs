using CF.TotalCare.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.TotalCareDashboard
{
    /// <summary>
    /// The total care dashboard service.
    /// </summary>
    public interface ITotalCareDashboardService
    {
        /// <summary>
        /// Gets the console by its id.
        /// </summary>
        /// <param name="consoleId">The console id.</param>
        /// <returns>A Task.</returns>
        Task<TotalCareDashboardModel> GetById(long consoleId);

        /// <summary>
        /// Gets all consoles.
        /// </summary>
        /// <returns>A Task.</returns>
        Task<List<TotalCareDashboardModel>> GetAll();

        /// <summary>
        /// Gets the service point detailed info.
        /// </summary>
        /// <param name="servicePointId">The service point id.</param>
        /// <returns>A Task.</returns>
        Task<ConsoleServicePointDetailedModel> GetSPInfo(int servicePointId);

        Task PutPreference(long consoleId, long viewTypeId);

        string PostOrdering(List<long> ConsoleIds);

    }
}