using CF.TotalCare.Api.Models;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Hubs.Dashboard.Impl
{
    /// <summary>
    /// The dashboard hub.
    /// </summary>
    public class DashboardHub : Hub<IDashboardHub>, IDashboardHub
    {
        /// <summary>
        /// Dashboard updated.
        /// </summary>
        /// <param name="list">The model.</param>
        /// <returns>A Task.</returns>
        public async Task DashboardUpdated(TotalCareDashboardModel model)
        {
            await Clients.All.DashboardUpdated(model);
        }
    }
}
