using CF.Shared.Mvc.Controllers;
using CF.TransactionServer.Api.Models;
using CF.TransactionServer.Api.Services.TransactionsReport;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Controllers.v1
{
    /// <summary>
    /// The Transactions report controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class TransactionsReportController : PilotBaseController
    {
        private readonly ITransactionsReportService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionsReportController"/> class.
        /// </summary>
        /// <param name="service">The service.</param>
        public TransactionsReportController(ITransactionsReportService service) => _service = service;

        /// <summary>
        /// Get Transactions Report Data.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        [HttpPost]
        public async Task<IActionResult> Get(TransactionsReportModel model)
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
        /// Get Transactions Report Data.
        /// </summary>
        /// <returns>A Task.</returns>
        [HttpGet("SPCodes")]
        public async Task<IActionResult> GetSPCode()
        {
            try
            {
                return Ok(new { SPCodes = await _service.GetSPCodes()  });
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
        /// Get Transactions Report Data.
        /// </summary>
        /// <returns>A Task.</returns>
        [HttpGet("LocationCodes")]
        public async Task<IActionResult> GetLocCode()
        {
            try
            {
                return Ok(new { LocationCodes = await _service.GetLocCodes() });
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
        /// Get Transactions Report Data.
        /// </summary>
        /// <returns>A Task.</returns>
        [HttpGet("PrepaidTrasactions")]
        public async Task<IActionResult> GetPrepaidTrasaction()
        {
            try
            {
                return Ok(new { PrepaidTrasactions = await _service.GetPrepaidTrasaction() });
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
        /// Get Transactions Report Data.
        /// </summary>
        /// <returns>A Task.</returns>
        [HttpGet("PaymentTrasactions")]
        public async Task<IActionResult> GetPaymentTrasaction()
        {
            try
            {
                return Ok(new { PaymentTrasactions = await _service.GetPaymentTrasaction() });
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
        /// Get Transactions Report Data.
        /// </summary>
        /// <returns>A Task.</returns>
        [HttpGet("CashTrasactions")]
        public async Task<IActionResult> GetCashTrasaction()
        {
            try
            {
                return Ok(new { CashTrasactions = await _service.GetCashTrasaction() });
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
        /// Get Transactions Report Data.
        /// </summary>
        /// <returns>A Task.</returns>
        [HttpGet("CardTrasactions")]
        public async Task<IActionResult> GetCardTrasaction()
        {
            try
            {
                return Ok(new { CardTrasactions = await _service.GetCardTrasaction() });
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
