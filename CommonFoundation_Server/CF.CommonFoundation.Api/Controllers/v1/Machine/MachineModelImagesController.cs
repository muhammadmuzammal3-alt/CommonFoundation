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
    /// The Machine Model Images Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class MachineModelImagesController : PilotBaseController
    {
        private readonly IMachineModelImagesService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineModelImagesController"/> class.
        /// </summary>
        public MachineModelImagesController(IMachineModelImagesService service) => _service = service;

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
        /// Gets all the machine model images of machine model id.
        /// </summary>
        /// <param name="machineModelId">The machine model id.</param>
        /// <returns>A Task of the actionresult of the array of machine model image models.</returns>
        [HttpGet("all/{machineModelId}")]
        public async Task<IActionResult> GetAll(int machineModelId)
        {
            var model = await _service.GetAll(machineModelId);
            if (model == null) return NotFound();
            return Ok(new { Items = model });
        }

        /// <summary>
        /// Posts the Machine Model Image.
        /// </summary>
        /// <param name="machineModelId">machine model id for which the image is being posted</param>
        /// <param name="model">The model object containing image file inserted from form request.</param>
        /// <returns>An ActionResult of MachineModelImageModel.</returns>
        [HttpPost("{machineModelId}")]
        public async Task<IActionResult> Post(int machineModelId, [FromForm] FileModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            var machineModelImage = new MachineModelImageModel();
            try
            {
                machineModelImage = await _service.Create(machineModelId, model);
                if (machineModelImage == null)
                {
                    return BadRequest(MsgKeys.SomethingWentWrong);
                }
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
            return Ok(machineModelImage);
        }

        /// <summary>
        /// Updates the machine model image.
        /// </summary>
        /// <param name="id">The id of the machine model image entity.</param>
        /// <param name="model">The model object containing image file inserted from form request.</param>
        /// <returns>A Task.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromForm] FileModel model)
        {
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var machineModelImage = new MachineModelImageModel();
            try
            {
                machineModelImage = await _service.Update(id, model);
                if (machineModelImage == null)
                {
                    return BadRequest(MsgKeys.SomethingWentWrong);
                }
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
            return Ok(machineModelImage);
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
    }
}
