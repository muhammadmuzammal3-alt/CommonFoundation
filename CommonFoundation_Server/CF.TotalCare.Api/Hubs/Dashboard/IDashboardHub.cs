using CF.TotalCare.Api.Models;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Hubs.Dashboard
{
    /// <summary>
    /// The dashboard hub.
    /// </summary>
    public interface IDashboardHub
    {
        /// <summary>
        /// Totalcare Dashboard updated.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        Task DashboardUpdated(TotalCareDashboardModel model);
    }
}
