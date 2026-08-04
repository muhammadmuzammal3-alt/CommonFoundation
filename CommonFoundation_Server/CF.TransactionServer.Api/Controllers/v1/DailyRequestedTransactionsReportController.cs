using CF.Shared.Mvc.Controllers;
using CF.TransactionServer.Api.Models;
using CF.TransactionServer.Api.Services.DailyRequestedTransactionsReport;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Controllers.v1
{
    /// <summary>
    /// The Daily Requested Transactions Report controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class DailyRequestedTransactionsReportController : PilotBaseController
    {
        private readonly IDailyRequestedTransactionsReportService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="CardPaymentTransactionsReportController"/> class.
        /// </summary>
        /// <param name="service">The service.</param>
        public DailyRequestedTransactionsReportController(IDailyRequestedTransactionsReportService service) => _service = service;

        /// <summary>
        /// Get Transactions Report Data.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        [HttpPost]
        public async Task<IActionResult> Get(DailyRequestedTransactionsModel model)
        {
            try
            {
                var result = await _service.Filter(model);

                if (result.Count == 1)
                    result = new();

                return Ok(new { Items = result });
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

        /// <summary>
        /// GetOrderStatus
        /// </summary>
        /// <returns>A Task.</returns>
        [HttpGet("OrderStatuses")]
        public IActionResult GetOrderStatus()
        {
            try
            {
                return Ok(new { OrderStatuses = _service.GetOrderStatus() });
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
