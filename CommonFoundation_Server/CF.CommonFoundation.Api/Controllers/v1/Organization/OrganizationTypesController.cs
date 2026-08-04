using CF.CommonFoundation.Api.Services.Organization;
using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Controllers.v1
{
    /// <summary>
    /// The Organization Types Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class OrganizationTypesController : PilotBaseController
    {
        private readonly IOrganizationTypesService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationTypesController"/> class.
        /// </summary>
        /// <param name="service"></param>     
        public OrganizationTypesController(IOrganizationTypesService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all with pagination.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        public ActionResult<Response> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                PagedResult<OrganizationTypeModel> pagedResult = _service.GetAll(queryStringParams);
                return Ok(pagedResult);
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
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetActive()
        {
            var result = await _service.GetActive();
            return Ok(new { Items = result });
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Response>> Get(int id)
        {
            var model = await _service.Get(id);
            if (model is null)
                return NotFound();
            else
                return Ok(model);
        }
    }
}
