using CF.TotalCare.Api.Helpers;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.Heartbeat.Impl
{
    /// <summary>
    /// The data sender service.
    /// </summary>
    public class HeartbeatService : IHeartbeatService
    {
        /// <summary>
        /// Gets the heartbeat interval in seconds.
        /// </summary>
        private int HeartbeatIntervalInSeconds { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="HeartbeatService"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        public HeartbeatService(IConfiguration configuration)
        {
            HeartbeatIntervalInSeconds = configuration.GetValue<int>(nameof(HeartbeatIntervalInSeconds));
        }

        /// <summary>
        /// Sends the data to client.
        /// </summary>
        /// <param name="clientInfo">The client info.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        public async Task SendAsync(WSClientInfo clientInfo, CancellationToken token)
        {
            while (clientInfo.IsOpen())
            {
                if (clientInfo.LastCommunicationActivity.AddSeconds(HeartbeatIntervalInSeconds) < DateTime.Now)
                {
                    await clientInfo.SendTextAsync(MsgBuilder.BuildHeartbeatRequest(), token);
                }
                await Task.Delay(100, token);
            }
        }
    }
}
