using CF.TransactionServer.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Services.TransactionsReport
{
    /// <summary>
    /// ITransactionsReportService
    /// </summary>
    public interface ITransactionsReportService
    {
        /// <summary>
        /// Filter
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<List<TransactionsReportRowModel>> Filter(TransactionsReportModel model);

        /// <summary>
        /// GetSPCodes
        /// </summary>
        /// <returns></returns>
        Task<object> GetSPCodes();

        /// <summary>
        /// GetLocCodes
        /// </summary>
        /// <returns></returns>
        Task<object> GetLocCodes();

        /// <summary>
        /// GetPrepaidTrasaction
        /// </summary>
        /// <returns></returns>
        Task<List<int>> GetPrepaidTrasaction();

        /// <summary>
        /// GetPaymentTrasaction
        /// </summary>
        /// <returns></returns>
        Task<List<int>> GetPaymentTrasaction();

        /// <summary>
        /// GetCashTrasaction
        /// </summary>
        /// <returns></returns>
        Task<List<int>> GetCashTrasaction();

        /// <summary>
        /// GetCardTrasaction
        /// </summary>
        /// <returns></returns>
        Task<List<int>> GetCardTrasaction();
    }
}
