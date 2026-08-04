using CF.TotalCare.Api.Helpers;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.DataProcessor
{
    /// <summary>
    /// The data processor service.
    /// </summary>
    public interface IDataProcessorService
    {
        /// <summary>
        /// Processes the data async.
        /// </summary>
        /// <param name="clientInfo">The client info.</param>
        /// <param name="ms">The ms.</param>
        /// <param name="textData">If true, text data.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        Task ProcessDataAsync(WSClientInfo clientInfo, MemoryStream ms, bool textData, CancellationToken token);
    }
}