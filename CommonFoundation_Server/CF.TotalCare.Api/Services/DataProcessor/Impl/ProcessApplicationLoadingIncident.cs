using CF.TotalCare.Api.Constants;
using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.Heartbeat;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.DataProcessor.Impl
{
    /// <summary>
    /// To process application loading incident.
    /// </summary>
    public class ProcessApplicationLoadingIncident : IDataProcessor
    {
        private readonly ILogger _logger;
        private readonly IHeartbeatService _heartbeat;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessApplicationLoadingIncident"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public ProcessApplicationLoadingIncident(ILogger logger, IHeartbeatService heartbeat)
        {
            _logger = logger;
            _heartbeat = heartbeat;
        }

        /// <summary>
        /// Processes the application loading incident.
        /// </summary>
        /// <param name="clientInfo">The client info.</param>
        /// <param name="token">The cancellation token.</param>
        /// <param name="data">The data.</param>
        public async Task Process(WSClientInfo clientInfo, object data, CancellationToken token)
        {
            if (data is KioskIncidentModel model)
            {
                // log incident
                _logger.LogInformation("Loading incident received from client id: {ClientId}", model.ClientId);

                // Set client id
                clientInfo.ClientId = model.ClientId;

                // Build message
                var msg = MsgBuilder.BuildResponseMessage(MessageConstants.TerminalMonitoringMessageResp,
                                                            model.MessageId,
                                                            model.ClientId,
                                                            MessageProcessingStatusConstants.OK);

                // Send response message back to client
                await clientInfo.SendTextAsync(msg, token);

                // log response
                _logger.LogInformation("Loading incident response sent to client id: {ClientId}", model.ClientId);

                // Begin heartbeat service in separate when loading incident received
                _ = Task.Run(() => _heartbeat.SendAsync(clientInfo, token), token);

                // log response
                _logger.LogInformation("Heartbeat started for client id: {ClientId}", model.ClientId);
            }
        }
    }
}
