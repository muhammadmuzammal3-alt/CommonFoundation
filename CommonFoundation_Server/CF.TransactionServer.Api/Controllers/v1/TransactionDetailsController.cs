using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.TransactionServer.Api.Models;
using CF.TransactionServer.Api.Services.DetailedTransaction;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Controllers.v1
{
    /// <summary>
    /// The transaction details controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class TransactionDetailsController : PilotBaseController
    {
        private readonly ITransactionDetailsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionDetailsController"/> class.
        /// </summary>
        /// <param name="service">The service.</param>
        public TransactionDetailsController(ITransactionDetailsService service)
        {
            _service = service;
        }

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        [HttpPost]
        public async Task<IActionResult> GetTransactions(TransactionDetailsSearchModel model)
        {
            if (!ModelState.IsValid) return BadRequest(MsgKeys.InvalidInputParameters);
            try
            {
                return Ok(new { Items = await _service.GetTransactionsAsync(model) });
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
