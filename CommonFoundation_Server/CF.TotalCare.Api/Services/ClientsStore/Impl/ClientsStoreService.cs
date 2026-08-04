using CF.TotalCare.Api.Helpers;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.ClientsStore.Impl
{
    /// <summary>
    /// The clients store service.
    /// </summary>
    public class ClientsStoreService : IClientsStoreService
    {
        private readonly ConcurrentDictionary<string, WSClientInfo> _clients = new();
        private readonly ILogger<ClientsStoreService> _logging;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientsStoreService"/> class.
        /// </summary>
        /// <param name="logging">The logging.</param>
        public ClientsStoreService(ILogger<ClientsStoreService> logging)
        {
            _logging = logging;
        }

        /// <summary>
        /// Adds the client info object to dictionary.
        /// </summary>
        /// <param name="client">The client.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A bool.</returns>
        public async Task<bool> AddAsync(WSClientInfo client, CancellationToken token)
        {
            return await Task.Run(() =>
            {
                var result = _clients.TryAdd(client.Key, client);

                if (result)
                {
                    _logging.LogInformation("Websocket connection added! Key: {ClientKey}", client.Key);
                    _logging.LogInformation("No. of active websocket connections: {ClientsCount}", _clients.Count);
                }

                return result;
            }, token);
        }

        /// <summary>
        /// Removes the client info object from dictionary.
        /// </summary>
        /// <param name="client">The client.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        public async Task<bool> RemoveAsync(WSClientInfo client, CancellationToken token)
        {
            return await Task.Run(() =>
            {
                var result = _clients.TryRemove(client.Key, out client);

                if (result)
                {
                    _logging.LogInformation("Websocket connection removed! Key: {ClientKey}", client.Key);
                    _logging.LogInformation("No. of active websocket connections: {ClientsCount}", _clients.Count);
                }

                return result;
            }, token);
        }
    }
}
