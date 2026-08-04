using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.DataProcessor.Impl
{
    /// <summary>
    /// To process heartbeat response.
    /// </summary>
    public class ProcessHeartbeatResponse : IDataProcessor
    {
        private readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessHeartbeatResponse"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public ProcessHeartbeatResponse(ILogger logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Processes the heartbeat response.
        /// </summary>
        /// <param name="clientInfo">The client info.</param>
        /// <param name="data">The data.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        public async Task Process(WSClientInfo clientInfo, object data, CancellationToken token)
        {
            var dataString = JsonConvert.SerializeObject(data);
            var model = JsonConvert.DeserializeObject<HeartbeatResponseModel>(dataString);

            if (model != null && model.ClientId != clientInfo.ClientId)
            {
                clientInfo.CancelTasks();

                _logger.LogCritical("Invalid heartbeat response, client id should be {ClientInfoClientId} but was {HeartbeatResponseModelId}", clientInfo.ClientId, model.ClientId);

                // todo: add code here if heartbeat response is not valid 
                throw new Exception($"Invalid heartbeat response, client id should be {clientInfo.ClientId} but was {model.ClientId}");
            }

            await Task.CompletedTask;
        }
    }
}
