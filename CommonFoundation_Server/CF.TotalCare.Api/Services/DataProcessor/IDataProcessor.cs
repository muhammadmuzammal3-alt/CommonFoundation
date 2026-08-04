using CF.TotalCare.Api.Helpers;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.DataProcessor
{
    /// <summary>
    /// The process data.
    /// </summary>
    public interface IDataProcessor
    {
        /// <summary>
        /// Processes the data.
        /// </summary>
        /// <param name="clientInfo">The client info.</param>
        /// <param name="data">The data.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        Task Process(WSClientInfo clientInfo, object data, CancellationToken token);
    }
}
