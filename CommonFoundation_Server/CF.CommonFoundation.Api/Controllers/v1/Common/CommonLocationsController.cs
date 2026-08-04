using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.CommonLocations;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Controllers.v1
{
    /// <summary>
    /// The Common Locations Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CommonLocationsController : PilotBaseController
    {
        private readonly ICommonLocationsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonLocationsController"/> class.
        /// </summary>
        public CommonLocationsController(ICommonLocationsService service) => _service = service;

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
                var result = _service.GetAll(queryStringParams);
                return Ok(result);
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
            return Ok(result);

        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var model = await _service.Get(id);
            if (model is null)
                return NotFound();
            else
                return Ok(model);
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpPost]
        public async Task<IActionResult> Post(LocationModel model)
        {
            try
            {
                // Checking if the passed Model is valid
                if (!ModelState.IsValid || model == null)
                    return BadRequest(MsgKeys.InvalidInputParameters);
               
                return Ok(await _service.Post(model));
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
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, LocationModel model)
        {
            try
            {
                // Checking if the passed Model is valid
                if (!ModelState.IsValid || model == null)
                    return BadRequest(MsgKeys.InvalidInputParameters);

                return Ok(await _service.Put(id, model));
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
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            String response = _service.Delete(id).ToString();
            if (response.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else if (response.Equals(MsgKeys.ChildEntityExists))
                return BadRequest(MsgKeys.ChildEntityExists);
            else
                return Ok(MsgKeys.DeletedSuccessfully);
        }

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        [HttpPost("BulkDelete")]
        public async Task<IActionResult> BulkDelete(BulkDeleteModel model)
        {
            if (!ModelState.IsValid || model == null || !model.HasData())
                return BadRequest(MsgKeys.InvalidInputParameters);
            var result = await _service.BulkDelete(model);
            if(result == null)
               return BadRequest(MsgKeys.ChildEntityExists);

            return Ok(result);

        }

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete]
        public IActionResult DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var result = _service.DeleteAll(queryStringParams);
            if (result == null)
                return BadRequest(MsgKeys.ChildEntityExists);

            return Ok(result);
        }

        /// <summary>
        /// Gets the service points.
        /// </summary>
        /// <param name="LocationId">The service point group id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("Contacts/{LocationId}")]
        public async Task<IActionResult> GetContacts(int LocationId)
        {
            var items = await _service.GetContacts(LocationId);
            return Ok(new { Items = items });
        }
    }
}
