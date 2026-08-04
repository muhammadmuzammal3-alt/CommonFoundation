using CF.TransactionServer.Api.Models;
using CF.TransactionServer.Api.Services.Transactions;
using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Controllers.v1
{
    /// <summary>
    /// The User Types Controller.
    /// </summary>
    [Route("api/v1/[Controller]")]
    [ApiController]
    public class TransactionsController : PilotBaseController
    {
        private readonly ITransactionsService _transactionsService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionsController"/> class.
        /// </summary>
        /// <param name="transactionsService">The transactions service.</param>
        public TransactionsController(ITransactionsService transactionsService) => _transactionsService = transactionsService;

        /// <summary>
        /// Gets the transaction details.
        /// </summary>
        /// <returns>A Task.</returns>
        [HttpGet]
        public IActionResult Get([FromQuery] QueryStringParams? queryStringParams)
        {
            PagedResult<TransactionModel> result;
            try
            {
                result = _transactionsService.Get(queryStringParams);
            }
            catch (ArgumentException e)
            {
                return BadRequest(new
                {
                    Errors = e,
                    e.Message
                });
            }

            return Ok(result);
        }

        /// <summary>
        /// Gets the all.
        /// </summary>
        /// <returns>A Task.</returns>
        [HttpGet("all")]
        public IActionResult GetAll()
        {
            return GetTransactions(new TransactionSearchModel());
        }

        /// <summary>
        /// Gets the result without pagination.
        /// </summary>
        /// <param name="model">The transaction search model.</param>
        /// <returns>A Task.</returns>
        [HttpPost]
        public IActionResult GetTransactions([FromBody] TransactionSearchModel model)
        {
            IActionResult result;

            try
            {
                result = Ok(new { Items = _transactionsService.GetTransactions(model) });
            }
            catch (Exception e)
            {
                // Show Error message
                return BadRequest(new
                {
                    Errors = e,
                    e.Message
                });
            }

            return result;
        }

        /// <summary>
        /// Reposts the transactions.
        /// </summary>
        /// <param name="listOfIDs">The list of ids. (which is alse list of serial numbers)</param>
        /// <returns>An IActionResult.</returns>
        [HttpPut(nameof(RePost))]
        public async Task<IActionResult> RePost([FromBody] List<decimal> listOfIDs)
        {
            IActionResult result = BadRequest(MsgKeys.InvalidInputParameters);

            if (!ModelState.IsValid || listOfIDs == null || listOfIDs.Count == 0) return result;

            try
            {
                bool rePostStatus = await _transactionsService.RePost(listOfIDs);

                if (rePostStatus)
                    result = Ok(MsgKeys.UpdatedSuccessfully);
            }
            catch (Exception e)
            {
                // Show Error message
                return BadRequest(new
                {
                    Errors = e,
                    e.Message
                });
            }

            return result;
        }

        /// <summary>
        /// Reposts the transactions.
        /// </summary>
        /// <param name="listOfIDs">The list of ids. (which is alse list of serial numbers)</param>
        /// <returns>An IActionResult.</returns>
        [HttpPut(nameof(ManuallyClose))]
        public async Task<IActionResult> ManuallyClose([FromBody] List<decimal> listOfIDs)
        {
            IActionResult result = BadRequest(MsgKeys.InvalidInputParameters);

            if (!ModelState.IsValid || listOfIDs == null || listOfIDs.Count == 0) return result;

            try
            {
                bool rePostStatus = await _transactionsService.ManuallyClose(listOfIDs);

                if (rePostStatus)
                    result = Ok(MsgKeys.UpdatedSuccessfully);
            }
            catch (Exception e)
            {
                // Show Error message
                return BadRequest(new
                {
                    Errors = e,
                    e.Message
                });
            }

            return result;
        }
    }
}
