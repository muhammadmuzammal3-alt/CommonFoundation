using CF.Shared.Mvc.Controllers;
using CF.TransactionServer.Api.Models;
using CF.TransactionServer.Api.Services.CardPaymentTransactionsReport.Impl;
using CF.TransactionServer.Api.Services.DailyDispensedPiecesPerDenominationReport;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Controllers.v1
{
    /// <summary>
    /// The Daily Dispensed Pieces Per Denomination Report controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class DailyDispensedPiecesPerDenominationReportController : PilotBaseController
    {
        private readonly IDailyDispensedPiecesPerDenominationReportService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="DailyDispensedPiecesPerDenominationReportController"/> class.
        /// </summary>
        /// <param name="service">The service.</param>
        public DailyDispensedPiecesPerDenominationReportController(IDailyDispensedPiecesPerDenominationReportService service) => _service = service;

        /// <summary>
        /// Get Transactions Report Data.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        [HttpPost]
        public async Task<IActionResult> Get(DailyDispensedModel model)
        {
            try
            {
                var result = await _service.Filter(model);

                var temp = result[0];

                if (result.Count == 1)
                    result = new();

                return Ok(new { Items = result,
                                DynamicColumns = temp.DenominationItems.Select(x => new { ColumnName = x.Key.ToString().Replace('_', '.'), ColumnAssessor = x.Key })
                });
            }
            catch (Exception e)
            {
                return BadRequest(new
                {
                    Errors = e,
                    e.Message
                });
            }
        }
    }
}
