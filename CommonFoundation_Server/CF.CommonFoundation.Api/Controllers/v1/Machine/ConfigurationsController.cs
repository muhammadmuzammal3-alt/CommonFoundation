using CF.CommonFoundation.Api.Models;
using CF.CommonFoundation.Api.Services;
using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Controllers.v1
{
    /// <summary>
    /// The Machine Configurations Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ConfigurationsController : PilotBaseController
    {
        private readonly IConfigurationsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationsController"/> class.
        /// </summary>
        public ConfigurationsController(IConfigurationsService service) => _service = service;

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
                return Ok(_service.GetAll(queryStringParams));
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
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetActive()
        {
            return Ok(new { Items = await _service.GetActive() });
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

            if (model == null) return NotFound();

            return Ok(model);
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpPost]
        public async Task<IActionResult> Post(MachineConfigurationModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                return Ok(await _service.Post(model));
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
        /// Gets the peripherals associated with configuration.
        /// </summary>
        /// <param name="id">The configuration id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("Peripherals/{id}")]
        public async Task<IActionResult> GetPeripherals(int id)
        {
            var peripherals = await _service.GetPeripherals(id);
            return Ok(new { Items = peripherals });
        }

        /// <summary>
        /// Gets the machine configuration image paths.
        /// </summary>
        /// <param name="id">The machine configuration id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("Images/{id}")]
        public async Task<IActionResult> GetImages(int id)
        {
            var imagePaths = await _service.GetImagePaths(id);
            return Ok(new { Items = imagePaths });
        }

        /// <summary>
        /// Gets all the images.
        /// </summary>
        /// <param name="id">The machine configuration id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("Images/all/{id}")]
        public async Task<IActionResult> GetAllImages(int id)
        {
            var images = await _service.GetAllImages(id);
            return Ok(new { Items = images });
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, MachineConfigurationModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                return Ok(await _service.Put(id, model));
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
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult<Response>> Delete(int id)
        {
            var result = await _service.Delete(id);
            return result ? Ok(MsgKeys.DeletedSuccessfully) : BadRequest(MsgKeys.ChildEntityExists);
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

            var response = await _service.BulkDelete(model);
            return response != null ? Ok(response, MsgKeys.DeletedSuccessfully) : BadRequest(MsgKeys.ChildEntityExists);
        }

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete]
        public IActionResult DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var response = _service.DeleteAll(queryStringParams);
            return response != null ? Ok(response, MsgKeys.DeletedSuccessfully) : BadRequest(MsgKeys.ChildEntityExists);
        }
    }
}
