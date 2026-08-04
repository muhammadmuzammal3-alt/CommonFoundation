using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Hubs.Dashboard.Impl
{
    /// <summary>
    /// The hub service.
    /// </summary>
    public class DashboardHubService : IHostedService
    {
#pragma warning disable CA2211 // Non-constant fields should not be visible
        public static IHubContext<DashboardHub> HubContext;
#pragma warning restore CA2211 // Non-constant fields should not be visible

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardHubService"/> class.
        /// </summary>
        /// <param name="hubContext">The hub context.</param>
        public DashboardHubService(IHubContext<DashboardHub> hubContext)
        {
            HubContext = hubContext;
        }

        /// <summary>
        /// Starts async.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A Task.</returns>
        public Task StartAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// Stops async.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A Task.</returns>
        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
