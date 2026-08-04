using CF.TransactionServer.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Services.DailyDispensedPiecesPerDenominationReport
{
    /// <summary>
    /// Daily Dispensed Pieces Per Denomination Report Service Interface
    /// </summary>
    public interface IDailyDispensedPiecesPerDenominationReportService
    {
        /// <summary>
        /// Filter
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<List<DailyDispensedPiecesPerDenominationReportRowModel>> Filter(DailyDispensedModel model);

    }
}
