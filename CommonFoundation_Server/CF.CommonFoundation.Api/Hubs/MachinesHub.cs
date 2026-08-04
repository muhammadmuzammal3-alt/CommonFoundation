using CF.Shared.Models;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Hubs
{
    /// <summary>
    /// The machines hub.
    /// </summary>
    public class MachinesHub : Hub<IMachinesHub>, IMachinesHub
    {
        /// <summary>
        /// Machine updated.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        public async Task MachineUpdated(MachineModel model)
        {
            await Clients.Others.MachineUpdated(model);
        }
    }
}
