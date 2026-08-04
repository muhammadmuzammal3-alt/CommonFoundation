using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.TotalCare.Api.Services.ServicePointsExtended;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers.v1
{
    /// <summary>
    /// The service points controller.
    /// </summary>
    [DisableCors]
    [Route("api/v1/[Controller]")]
    [ApiController]
    public class ServicePointsController : PilotBaseController
    {
        private readonly IServicePointsExtendedService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServicePointsController"/> class.
        /// </summary>
        public ServicePointsController(IServicePointsExtendedService service) => _service = service;

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                return Ok(_service.GetPagedResult(queryStringParams));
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
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet("all")]
        public async Task<IActionResult> GetActive()
        {
            return Ok(new { Items = await _service.GetAllActive() });
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            return Ok(await _service.GetById(id));
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpPost("{id}")]
        public IActionResult Put(int id, ServicePointUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                
                var result = _service.Update(model);

                if (result == null) return BadRequest(MsgKeys.DuplicateValueExist);

                return Ok(model);
            }
            catch (Exception ex)
            {
                // Show Error message
                return BadRequest(new
                {
                    Errors = ex,
                    ex.Message
                });
            }

        }

        /// <summary>
        /// Bulks the update.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        [HttpPut(nameof(BulkUpdate))]
        public async Task<IActionResult> BulkUpdate([FromBody] ServicePointsBulkUpdate model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                return Ok(await _service.BulkUpdate(model));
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
        }

        /// <summary>
        /// Bulks the update.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        [HttpPost(nameof(BulkUpdate))]
        public async Task<IActionResult> BulkUpdate([FromQuery] QueryStringParams? queryStringParams,
                                                    [FromBody] ServicePointsBulkUpdate model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                var result = await _service.BulkUpdate(model, queryStringParams.FilterExpression);
                return Ok(result);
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
        }

        /// <summary>
        /// Gets the service point groups.
        /// </summary>
        /// <param name="servicePointId">The service point id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("ServicePointGroups/{servicePointId}")]
        public async Task<IActionResult> GetServicePoints(int servicePointId)
        {
            try
            {
                return Ok(new { Items = await _service.GetServicePoints(servicePointId) });
            }
            catch (Exception ex)
            {
                // Show Error message
                return BadRequest(new
                {
                    Errors = ex,
                    ex.Message
                });
            }
        }
    }
}
