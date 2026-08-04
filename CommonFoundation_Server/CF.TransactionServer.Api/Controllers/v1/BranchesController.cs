using CF.Shared.Mvc.Controllers;
using CF.TransactionServer.Api.Services.Branches;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Controllers.v1
{
    /// <summary>
    /// The branches controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class BranchesController : PilotBaseController
    {
        private readonly IBranchesService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="BranchesController"/> class.
        /// </summary>
        /// <param name="service">The service.</param>
        public BranchesController(IBranchesService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get Branches list.
        /// </summary>
        /// <returns>A Task.</returns>
        [HttpGet]
        public async Task<IActionResult> Branches()
        {
            try
            {
                return Ok(new { Items = await _service.GetBranchesAsync() });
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
