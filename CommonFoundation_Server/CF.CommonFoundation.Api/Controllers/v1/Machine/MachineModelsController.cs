using CF.CommonFoundation.Api.Models;
using CF.CommonFoundation.Api.Services;
using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Controllers.v1
{
    /// <summary>
    /// The Machine Models Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class MachineModelsController : PilotBaseController
    {
        private readonly IMachineModelsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineModelsController"/> class.
        /// </summary>
        public MachineModelsController(IMachineModelsService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        public ActionResult<Response> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            PagedResult<MachineModelModel> result = null;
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
        /// <returns>An ActionResult.</returns>
        [HttpPost]
        public async Task<ActionResult<MachineModelModel>> Post([FromForm] MachineModelModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            try
            {
                model = await _service.Create(model, HttpContext);

                //If duplicate code exist then return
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
        [HttpPut("{id}")]
        public async Task<ActionResult<Response>> Put(int id, [FromForm] MachineModelModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            try
            {
                model = await _service.Update(id, model, HttpContext);

                //If duplicate code exist then return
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
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult<Response>> Delete(int id)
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
        /// Associate peripherals with the machine model.
        /// </summary>
        /// <param name="id">The id of the machine model.</param>
        /// <param name="peripheralIds">The id of the peripherals to be added.</param>
        /// <returns>A Task.</returns>
        [HttpPost]
        [Route("Peripherals/{id}")]
        public async Task<ActionResult> PostPeripherals(int id, List<int> peripheralIds)
        {
            var ids = new List<int>();
            try
            {
                ids = await _service.CreatePeripherals(id, peripheralIds);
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

            return Ok(new { Items = ids });
        }

        /// <summary>
        /// Gets the associated peripherals of machine model.
        /// </summary>
        /// <param name="id">The machine model id.</param>
        /// <returns>An action result of response containing machine peripheral Model.</returns>
        [HttpGet("Peripherals/{id}")]
        public async Task<ActionResult<Response>> GetPeripherals(int id)
        {
            var peripherals = await _service.GetMachinePeripherals(id);
            if (peripherals == null) return NotFound();
            return Ok(new { Items = peripherals });
        }
    }
}
