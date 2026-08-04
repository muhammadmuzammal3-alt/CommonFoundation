using CF.TotalCare.Api.Helpers;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.Heartbeat
{
    /// <summary>
    /// Heart beat service Interface.
    /// </summary>
    public interface IHeartbeatService
    {
        /// <summary>
        /// Sends the data to client.
        /// </summary>
        /// <param name="clientInfo">The client info.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        Task SendAsync(WSClientInfo clientInfo, CancellationToken token);
    }
}