using CF.TransactionServer.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Services.CardPaymentTransactionsReport
{
    /// <summary>
    /// ICardPaymentTransactionsReportService
    /// </summary>
    public interface ICardPaymentTransactionsReportService
    {

        /// <summary>
        /// Filter
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<List<CardPaymentTransactionsReportRowModel>> Filter(CardPaymentModel model);

        /// <summary>
        /// GetCards
        /// </summary>
        /// <returns></returns>
        Task<object> GetCards();

        /// <summary>
        /// FirstCharToLowerCase
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        string? FirstCharToLowerCase(string? str);
    }
}
