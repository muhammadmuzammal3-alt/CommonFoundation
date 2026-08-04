using CF.Auth.Api.Services.UserTypes;
using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.Auth.Api.Controllers.v1
{
    /// <summary>
    /// The User Types Controller.
    /// </summary>
    [Route("api/v1/Types")]
    [ApiController]
    public class UserTypesController : PilotBaseController
    {
        private readonly IUserTypesService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserTypesController"/> class.
        /// </summary>
        public UserTypesController(IUserTypesService service) => _service = service;

        /// <summary>
        /// Get all user types with pagination.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        public ActionResult<Response> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                var result = _service.GetAll(queryStringParams);
                return Ok(result);
            }
            catch (ArgumentException e)
            {
                return BadRequest(new
                {
                    Errors = e,
                    e.Message
                });
            }
        }

        /// <summary>
        /// Get all active user types.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetActive()
        {
            return Ok(new { Items = await _service.GetActive() });
        }

        /// <summary>
        /// Gets the user type.
        /// </summary>
        /// <param name="id">The id of the required user type.</param>
        /// <returns>The user type model.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Response>> Get(int id)
        {
            var result = await _service.Get(id);
            return Ok(result);
        }
    }
}
