using CF.TransactionServer.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Services.Products
{
    /// <summary>
    /// The products service.
    /// </summary>
    public interface IProductsService
    {
        /// <summary>
        /// Gets the products async.
        /// </summary>
        /// <returns>A Task.</returns>
        Task<List<ProductModel>> GetProductsAsync();
    }
}