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
    /// The Machine Model Peripherals Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class MachineModelPeripheralsController : PilotBaseController
    {
        private readonly IMachineModelPeripheralsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineModelPeripheralsController"/> class.
        /// </summary>
        public MachineModelPeripheralsController(IMachineModelPeripheralsService service) => _service = service;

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
        /// Gets the associated peripherals of machine model.
        /// </summary>
        /// <param name="machineModelId">The machine model id.</param>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An action result of response containing machine peripheral Model.</returns>
        [HttpGet("{machineModelId}")]
        public async Task<ActionResult<Response>> Get(int machineModelId, [FromQuery] QueryStringParams? queryStringParams)
        {
            var model = await _service.GetPeripherals(machineModelId, queryStringParams);
            if (model == null) return NotFound();
            return Ok(new { Items = model });
        }

        /// <summary>
        /// Gets the peripheral excluding existing active machine model peripherals.
        /// </summary>
        /// <param name="machineModelId">The machine id.</param>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An action result of list of Models.</returns>
        [HttpGet("exclude/{machineModelId}")]
        public async Task<ActionResult<Response>> GetExcluding(int machineModelId, [FromQuery] QueryStringParams? queryStringParams)
        {
            var model = await _service.GetExcluding(machineModelId, queryStringParams);
            if (model == null) return NotFound();
            return Ok(new { Items = model });
        }

        /// <summary>
        /// Posts the machine model peripherals.
        /// </summary>
        /// <param name="model">The model of machine model peripheral bulk insert.</param>
        /// <returns>An ActionResult of success response.</returns>
        [HttpPost]
        public async Task<IActionResult> Post(BulkInsertMachineModelPeripheralModel model)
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
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (await _service.Delete(id))
                return Ok(MsgKeys.DeletedSuccessfully);

            return NotFound();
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
            if (deleteResponse)
                return Ok(deleteResponse, MsgKeys.DeletedSuccessfully);

            return BadRequest(MsgKeys.SomethingWentWrong);
        }

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete]
        public async Task<IActionResult> DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var deleteResponse = await _service.Delete(queryStringParams.FilterExpression);
            if (deleteResponse)
                return Ok(deleteResponse, MsgKeys.DeletedSuccessfully);

            return BadRequest(MsgKeys.SomethingWentWrong);
        }
    }
}
