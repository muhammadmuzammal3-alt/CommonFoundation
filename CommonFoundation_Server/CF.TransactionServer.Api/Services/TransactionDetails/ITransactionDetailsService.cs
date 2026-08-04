using CF.TransactionServer.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Services.DetailedTransaction
{
    /// <summary>
    /// The transaction details service.
    /// </summary>
    public interface ITransactionDetailsService
    {
        /// <summary>
        /// Gets the transactions async.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        Task<List<TransactionDetailsModel>> GetTransactionsAsync(TransactionDetailsSearchModel model);
    }
}