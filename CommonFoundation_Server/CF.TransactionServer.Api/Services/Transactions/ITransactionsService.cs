using CF.TransactionServer.Api.Models;
using CF.Shared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Services.Transactions
{
    /// <summary>
    /// The transactions service.
    /// </summary>
    public interface ITransactionsService
    {
        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        PagedResult<TransactionModel> Get(QueryStringParams queryStringParams);

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A list of TransactionModels.</returns>
        List<TransactionModel> GetTransactions(TransactionSearchModel model);

        /// <summary>
        /// RePost the transaction.
        /// </summary>
        /// <param name="listOfIDs">The list of ids to be reposted.</param>
        /// <returns>A Task.</returns>
        Task<bool> RePost(List<decimal> listOfIDs);

        /// <summary>
        /// Manually close the transaction.
        /// </summary>
        /// <param name="listOfIDs">The list of ids to be reposted.</param>
        /// <returns>A Task.</returns>
        Task<bool> ManuallyClose(List<decimal> listOfIDs);
    }
}