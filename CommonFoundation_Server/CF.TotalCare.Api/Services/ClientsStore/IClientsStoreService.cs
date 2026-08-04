using CF.TotalCare.Api.Helpers;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.ClientsStore
{
    /// <summary>
    /// Clients Store Service Interface.
    /// </summary>
    public interface IClientsStoreService
    {
        /// <summary>
        /// Adds the client info object to dictionary.
        /// </summary>
        /// <param name="client">The client.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A bool.</returns>
        Task<bool> AddAsync(WSClientInfo client, CancellationToken token);

        /// <summary>
        /// Removes the client info object from dictionary.
        /// </summary>
        /// <param name="client">The client.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        Task<bool> RemoveAsync(WSClientInfo client, CancellationToken token);
    }
}