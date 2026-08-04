using System;
using System.Threading.Tasks;
using TestPlugin.PickUP;

namespace CF.TransactionServer.Api.Services.Orders
{
    /// <summary>
    /// The orders service.
    /// </summary>
    public interface IOrderServices
    {
        /// <summary>
        /// service to place order the order.
        /// </summary>
        /// <param name="model">The OrderExtModel model.</param>
        /// <returns>A Task(Guid Id).</returns>
        Task<Guid> PostOrderAsync(OrderExtModel model);
    }
}
