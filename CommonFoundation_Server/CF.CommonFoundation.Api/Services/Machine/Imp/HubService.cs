using CF.CommonFoundation.Api.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using System.Threading;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services
{
    /// <summary>
    /// The hub service.
    /// </summary>
    public class HubService : IHostedService
    {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
#pragma warning disable CA2211 // Non-constant fields should not be visible
        public static IHubContext<MachinesHub> HubContext;
#pragma warning restore CA2211 // Non-constant fields should not be visible
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member

        /// <summary>
        /// Initializes a new instance of the <see cref="HubService"/> class.
        /// </summary>
        /// <param name="hubContext">The hub context.</param>
        public HubService(IHubContext<MachinesHub> hubContext)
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
            //throw new NotImplementedException();
            return Task.CompletedTask;
        }

        /// <summary>
        /// Stops async.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A Task.</returns>
        public Task StopAsync(CancellationToken cancellationToken)
        {
            //throw new NotImplementedException();
            return Task.CompletedTask;
        }
    }
}
