using CF.TotalCare.Api.Helpers;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.DataReceiver
{
    /// <summary>
    /// Data Receiver Service Interface.
    /// </summary>
    public interface IDataReceiverService
    {
        /// <summary>
        /// Receives the messages async.
        /// </summary>
        /// <param name="client">The web socket client.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        Task ReceiveAsync(WSClientInfo client, CancellationToken token);
    }
}