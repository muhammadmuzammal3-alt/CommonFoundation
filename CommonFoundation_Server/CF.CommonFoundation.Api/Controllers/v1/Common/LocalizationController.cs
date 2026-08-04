using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Localizations;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Controllers.v1.Common
{
    /// <summary>
    /// The Localizations Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class LocalizationController : PilotBaseController
    {
        private readonly ILocalizationsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="LocalizationController"/> class.
        /// </summary>
        /// <param name="service">The Working Schedule Service</param>
        public LocalizationController(ILocalizationsService service) => _service = service;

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
                PagedResult<LocalizationModel> _paged = _service.GetAll(queryStringParams);
                return Ok(_paged);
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
            if (!result.Any())
                return NotFound();
            return Ok(new { Items = result });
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
        public IActionResult Post(LocalizationModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);
           
            try
            {
                var result = _service.Post(model);

                if (result is null) return BadRequest(MsgKeys.RecordWithSameNameExists);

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
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpPut("{id}")]
        public IActionResult Put(int id, LocalizationModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || model.Id != id)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                model = _service.Put(model);

                if (model is null) return BadRequest(MsgKeys.RecordWithSameNameExists);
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
        public IActionResult Delete(int id)
        {
            var response = _service.Delete(id).ToString();
            if (response.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else
                return Ok(response);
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

            if (result == null) return BadRequest(MsgKeys.ObjectNotExists);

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

            if (result == null) return BadRequest(MsgKeys.ObjectNotExists);

            return Ok(result);
        }
    }
}
