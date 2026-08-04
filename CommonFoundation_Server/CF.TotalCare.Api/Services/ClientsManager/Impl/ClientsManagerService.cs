using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Services.ClientsStore;
using CF.TotalCare.Api.Services.DataReceiver;
using Microsoft.Extensions.Logging;
using System;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.ClientsManager.Impl
{
    /// <summary>
    /// The clients manager service.
    /// </summary>
    public class ClientsManagerService : IClientsManagerService
    {
        private readonly ILogger _logger;
        private readonly IClientsStoreService _clientsStore;
        private readonly IDataReceiverService _dataReceiver;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientsManagerService"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="clientsStore">The clients store.</param>
        /// <param name="dataReceiver">The data receiver.</param>
        public ClientsManagerService(ILogger<ClientsManagerService> logger,
                                        IClientsStoreService clientsStore,
                                        IDataReceiverService dataReceiver)
        {
            _logger = logger;
            _clientsStore = clientsStore;
            _dataReceiver = dataReceiver;
        }

        /// <summary>
        /// Manages the websocket client to start processing.
        /// </summary>
        /// <param name="webSocket">The web socket.</param>
        /// <param name="socketFinishedTcs">The socket finished tcs.</param>
        /// <returns>A Task.</returns>
        public async Task ManageAsync(WebSocket webSocket, TaskCompletionSource<object> socketFinishedTcs)
        {
            var source = new CancellationTokenSource();

            try
            {
                // Wrap up web socket in client info object
                var client = new WSClientInfo(webSocket, source);

                try
                {
                    // Add client info object to client store
                    await _clientsStore.AddAsync(client, CancellationToken.None);

                    // Start listening to websocket for incoming data
                    await _dataReceiver.ReceiveAsync(client, source.Token);
                }
                catch (WebSocketException wse)
                {
                    _logger.LogError(wse, "ClientId:{ClientId}, ErrorMsg:{Message}", client.ClientId, wse.ToString());
                }
                catch
                {
                    throw;
                }
                finally
                {
                    // Remove client info object from client store
                    await _clientsStore.RemoveAsync(client, CancellationToken.None);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
            finally
            {
                // Signal threads to stop
                source.Cancel();

                // Signal middleware that socket is no more required
                socketFinishedTcs.TrySetResult(true);
            }
        }
    }
}
