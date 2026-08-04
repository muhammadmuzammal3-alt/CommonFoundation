using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.DataProcessorProvider;
using Newtonsoft.Json;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.DataProcessor.Impl
{
    /// <summary>
    /// The process terminal monitoring data.
    /// </summary>
    public class ProcessTerminalMonitoringData : IDataProcessor
    {
        private readonly IDataProcessorProviderService _dataProcessorProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessTerminalMonitoringData"/> class.
        /// </summary>
        /// <param name="dataProcessorProvider">The data processor provider.</param>
        public ProcessTerminalMonitoringData(IDataProcessorProviderService dataProcessorProvider)
        {
            _dataProcessorProvider = dataProcessorProvider;
        }

        /// <summary>
        /// Processes the terminal monitoring messages.
        /// </summary>
        /// <param name="clientInfo">The client info.</param>
        /// <param name="data">The data.</param>
        /// <param name="token">The cancellation token.</param>
        public async Task Process(WSClientInfo clientInfo, object data, CancellationToken token)
        {
            var dataString = JsonConvert.SerializeObject(data);
            var model = JsonConvert.DeserializeObject<KioskIncidentModel>(dataString);

            if (model != null)
            {
                var dataProcessor = await _dataProcessorProvider.GetDataProcessorAsync(model.MessageCode);
                dataProcessor?.Process(clientInfo, model, token);
            }
        }
    }
}
