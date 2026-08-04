using CF.Shared.Mvc.Controllers;
using CF.TransactionServer.Api.Services.Products;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Controllers.v1
{
    /// <summary>
    /// The products controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ProductsController : PilotBaseController
    {
        private readonly IProductsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductsController"/> class.
        /// </summary>
        /// <param name="service">The service.</param>
        public ProductsController(IProductsService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get Products list.
        /// </summary>
        /// <returns>A Task.</returns>
        [HttpGet]
        public async Task<IActionResult> Products()
        {
            try
            {
                return Ok(new { Items = await _service.GetProductsAsync() });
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
