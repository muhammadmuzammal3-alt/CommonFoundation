using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.TransactionServer.Api.Services.Orders;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using TestPlugin.PickUP;

namespace CF.TransactionServer.Api.Controllers.v1
{
    /// <summary>
    /// The products controller.
    /// </summary>
    
    [Route("api/v1/[controller]")]
    [ApiController]
    public class OrdersController : PilotBaseController
    {
        private readonly IOrderServices _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrdersController"/> class.
        /// </summary>
        /// <param name="service">The service.</param>
        public OrdersController(IOrderServices service)
        {
            _service = service;
        }

        /// <summary>
        /// Post the order.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        [HttpPost]
        public async Task<IActionResult> Post(OrderExtModel model)
        {
            if (!ModelState.IsValid) return BadRequest(MsgKeys.InvalidInputParameters);
            try
            {
                var postOrderId = await _service.PostOrderAsync(model);

                return Ok(message: "Order with Id " + postOrderId + " added successfully!");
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
