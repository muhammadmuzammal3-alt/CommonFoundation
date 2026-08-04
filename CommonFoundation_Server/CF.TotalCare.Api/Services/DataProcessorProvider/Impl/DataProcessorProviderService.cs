using CF.TotalCare.Api.Constants;
using CF.TotalCare.Api.Services.DataProcessor;
using CF.TotalCare.Api.Services.DataProcessor.Impl;
using CF.TotalCare.Api.Services.Heartbeat;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.DataProcessorProvider.Impl
{
    /// <summary>
    /// The data processor provider service.
    /// </summary>
    public class DataProcessorProviderService : IDataProcessorProviderService
    {
        private readonly ILogger<DataProcessorProviderService> _logger;
        private readonly IHeartbeatService _heartbeatService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataProcessorProviderService"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="heartbeatService">The heartbeat service.</param>
        public DataProcessorProviderService(ILogger<DataProcessorProviderService> logger,
                                            IHeartbeatService heartbeatService)
        {
            _logger = logger;
            _heartbeatService = heartbeatService;
        }

        /// <summary>
        /// Gets the data processor.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>A Task.</returns>
        public async Task<IDataProcessor> GetDataProcessorAsync(string key)
        {
            await Task.CompletedTask;

            return key switch
            {
                MessageConstants.TerminalMonitoringMessage => new ProcessTerminalMonitoringData(this),
                MessageConstants.HeartbeatResponse => new ProcessHeartbeatResponse(_logger),
                MessageCodeConstants.ApplicationLoadingMessageCode => new ProcessApplicationLoadingIncident(_logger, _heartbeatService),
                _ => null,
            };
        }
    }
}
