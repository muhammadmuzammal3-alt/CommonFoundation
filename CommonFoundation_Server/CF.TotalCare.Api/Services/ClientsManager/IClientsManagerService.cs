using System.Net.WebSockets;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.ClientsManager
{
    /// <summary>
    /// The clients manager service interface.
    /// </summary>
    public interface IClientsManagerService
    {
        /// <summary>
        /// Manages the websocket connection async.
        /// </summary>
        /// <param name="webSocket">The web socket.</param>
        /// <param name="socketFinishedTcs">The socket finished task completion source.</param>
        /// <returns>A Task.</returns>
        Task ManageAsync(WebSocket webSocket, TaskCompletionSource<object> socketFinishedTcs);
    }
}