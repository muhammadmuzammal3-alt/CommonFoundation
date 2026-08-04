using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.ServicePoints;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Controllers.v1
{
    /// <summary>
    /// The service points controller.
    /// </summary>
    [Route("api/v1/[Controller]")]
    [ApiController]
    public class ServicePointsController : PilotBaseController
    {
        private readonly IServicePointsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServicePointsController"/> class.
        /// </summary>
        public ServicePointsController(IServicePointsService service) => _service = service;

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            PagedResult<ServicePointModel> result;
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
        /// Gets Activation History of any Service Point.
        /// </summary>
        /// <param name="servicePointId">The id of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpGet("ActivationHistory/{servicePointId}")]
        public async Task<IActionResult> GetActivationHistory(int servicePointId)
        {
            var modelList = new List<SPActivationHistoryModel>();
            try
            {
                modelList = await _service.GetActivationHistoryById(servicePointId);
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

            return Ok(new { Items = modelList });
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult of machine family Model.</returns>
        [HttpPost]
        public async Task<IActionResult> Post(ServicePointModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                model = await _service.Create(model);

                if (model == null) return BadRequest(MsgKeys.DuplicateValueExist);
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

                return Ok(result);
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
        /// Gets the service point groups.
        /// </summary>
        /// <param name="servicePointId">The service point id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("ServicePointGroups/{servicePointId}")]
        public async Task<IActionResult> GetServicePoints(int servicePointId)
        {
            var modelList = new List<ServicePointGroupModel>();
            try
            {
                modelList = await _service.GetServicePoints(servicePointId);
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

            return Ok(new { Items = modelList });
        }

        /// <summary>
        /// Bulks the update.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        [HttpPut(nameof(BulkUpdate))]
        public async Task<IActionResult> BulkUpdate([FromBody] SPsBulkUpdate model)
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
                                                    [FromBody] SPsBulkUpdate model)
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
        /// Gets the service points.
        /// </summary>
        /// <param name="ServicePointId">The service point group id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("Contacts/{ServicePointId}")]
        public async Task<IActionResult> GetContacts(int ServicePointId)
        {
            var items = await _service.GetContacts(ServicePointId);
            return Ok(new { Items = items });
        }
    }
}
