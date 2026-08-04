using AutoMapper;
using CF.Shared.Mvc.Controllers;
using CF.TransactionServer.Api.Models;
using CF.TransactionServer.Api.Services.CardPaymentTransactionsReport;
using CF.TransactionServer.Api.Services.TransactionsReport;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Controllers.v1
{
    /// <summary>
    /// The Transactions report controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CardPaymentTransactionsReportController : PilotBaseController
    {
        private readonly ICardPaymentTransactionsReportService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="CardPaymentTransactionsReportController"/> class.
        /// </summary>
        /// <param name="service">The service.</param>
        public CardPaymentTransactionsReportController(ICardPaymentTransactionsReportService service)=> _service = service;


        /// <summary>
        /// Get Daily card Payment Transactions Report Data.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        [HttpPost]
        public async Task<IActionResult> Get(CardPaymentModel model)
        {
            try
            {
                var dataFromOrders = await _service.Filter(model);

                var temp = dataFromOrders[0];

                if (dataFromOrders.Count == 1)
                    dataFromOrders = new();

                return Ok(new { Items = dataFromOrders,
                                DynamicColumns = temp.CardValue.Select(x => new {ColumnName = x.Key, Assessor = _service.FirstCharToLowerCase(x.Key)}) });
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
        [HttpGet("Cards")]
        public async Task<IActionResult> GetCards()
        {
            try
            {
                return Ok(new { Cards = await _service.GetCards() });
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
