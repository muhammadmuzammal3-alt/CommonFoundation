using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.ServicePointGroups;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Controllers.v1
{
    /// <summary>
    /// The service point groups controller.
    /// </summary>
    [Route("api/v1/[Controller]")]
    [ApiController]
    public class ServicePointGroupsController : PilotBaseController
    {
        private readonly IServicePointGroupsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServicePointGroupsController"/> class.
        /// </summary>
        public ServicePointGroupsController(IServicePointGroupsService service) => _service = service;

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            PagedResult<ServicePointGroupModel> result;
            try
            {
                result = _service.GetPagedResult(queryStringParams);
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
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetActive()
        {
            var items = await _service.GetAllActive();
            return Ok(new { Items = items });
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var model = await _service.GetById(id);
            if (model == null) return NotFound();
            return Ok(model);
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult of machine family Model.</returns>
        [HttpPost]
        public async Task<IActionResult> Post(ServicePointGroupModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                model = await _service.Create(model);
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

            return Ok(model);
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, ServicePointGroupModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
                return BadRequest(MsgKeys.InvalidInputParameters);
            try
            {
                model = await _service.Update(model);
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

            return Ok(model);
        }

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (await _service.Delete(id))
                return Ok(MsgKeys.DeletedSuccessfully);

            return BadRequest(MsgKeys.ChildEntityExists);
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

            var deleteResponse = await _service.Delete(model);
            if (deleteResponse != null)
                return Ok(deleteResponse, MsgKeys.DeletedSuccessfully);

            return BadRequest(MsgKeys.ChildEntityExists);
        }

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete]
        public IActionResult DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var deleteResponse = _service.Delete(queryStringParams.FilterExpression);
            if (deleteResponse != null)
                return Ok(deleteResponse, MsgKeys.DeletedSuccessfully);

            return BadRequest(MsgKeys.ChildEntityExists);
        }

        /// <summary>
        /// Gets the service points.
        /// </summary>
        /// <param name="servicePointGroupId">The service point group id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("ServicePoints/{servicePointGroupId}")]
        public async Task<IActionResult> GetServicePoints(int servicePointGroupId)
        {
            var items = await _service.GetServicePoints(servicePointGroupId);
            return Ok(new { Items = items });
        }

        /// <summary>
        /// Gets the user groups.
        /// </summary>
        /// <param name="servicePointGroupId">The service point group id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("UserGroups/{servicePointGroupId}")]
        public async Task<IActionResult> GetUserGroups(int servicePointGroupId)
        {
            var items = await _service.GetUserGroups(servicePointGroupId);
            return Ok(new { Items = items });
        }

        /// <summary>
        /// Gets the locations information against service points assicated with service point group.
        /// </summary>
        /// <param name="servicePointGroupId">The service point group id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("Locations/{servicePointGroupId}")]
        public async Task<IActionResult> GetLocations(int servicePointGroupId)
        {
            var items = await _service.GetLocations(servicePointGroupId);
            return Ok(new { Items = items });
        }

        /// <summary>
        /// Gets the service points.
        /// </summary>
        /// <param name="ServicePointGroupId">The service point group id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("Contacts/{ServicePointGroupId}")]
        public async Task<IActionResult> GetContacts(int ServicePointGroupId)
        {
            var items = await _service.GetContacts(ServicePointGroupId);
            return Ok(new { Items = items });
        }
    }
}
