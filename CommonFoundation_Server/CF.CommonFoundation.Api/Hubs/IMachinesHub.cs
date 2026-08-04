using CF.Shared.Models;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Hubs
{
    /// <summary>
    /// The machines hub.
    /// </summary>
    public interface IMachinesHub
    {
        /// <summary>
        /// Machines the updated.
        /// </summary>
        /// <param name="model">The machine model.</param>
        /// <returns>A Task.</returns>
        Task MachineUpdated(MachineModel model);
    }
}
