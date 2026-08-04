using CF.TransactionServer.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Services.DailyRequestedTransactionsReport
{
    /// <summary>
    /// Daily Requested Transactions Report Service Interface
    /// </summary>
    public interface IDailyRequestedTransactionsReportService
    {
        /// <summary>
        /// Filter
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<List<DailyRequestedTransactionsReportRowModel>> Filter(DailyRequestedTransactionsModel model);

        /// <summary>
        /// GetOrderStatus
        /// </summary>
        /// <returns></returns>
        object GetOrderStatus();
    }
}
