using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Machines;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Controllers.v1
{
    /// <summary>
    /// The Machines Controller.
    /// </summary>

    [Route("api/v1/[controller]")]
    [ApiController]
    public class MachinesController : PilotBaseController
    {
        private readonly IMachinesService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachinesController"/> class.
        /// </summary>
        public MachinesController(IMachinesService service) => _service = service;

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            PagedResult<MachineModel> result;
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
        /// <returns>An ActionResult of machine Model.</returns>
        [HttpPost]
        public async Task<IActionResult> Post(MachineModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                model = await _service.Create(model);

                //If duplicate S/N exist then return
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
        /// Posts the entities with bulk Serial Numbers.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult of machine Model.</returns>
        [HttpPost("BulkAdd")]
        public async Task<IActionResult> PostBulk(MachineAddBulkSNModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                var result = await _service.CreateBulk(model);

                //If duplicate S/N exist then return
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
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, MachineModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
                return BadRequest(MsgKeys.InvalidInputParameters);

            model = await _service.Update(model);

            //If duplicate S/N exist then return
            if (model == null) return BadRequest(MsgKeys.ChildEntityExists);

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
        /// Update policy of user groups in bulk on the basis of selected machine ids.
        /// </summary>
        /// <param name="model">Bulk update model object containing information to be updated.</param>
        /// <returns>A Task.</returns>
        [HttpPut("BulkUpdate")]
        public async Task<IActionResult> BulkUpdate([FromBody] MachineBulkUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                await _service.BulkUpdate(model);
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
            return Ok(MsgKeys.UpdatedSuccessfully);
        }

        /// <summary>
        /// Update policy of user groups in bulk on the basis of query string parameters.
        /// </summary>
        /// <param name="model">Bulk update model object containing information to be updated.</param>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A Task.</returns>
        [HttpPost("BulkUpdate")]
        public async Task<IActionResult> BulkUpdate([FromBody] MachineBulkUpdateBaseModel model, [FromQuery] QueryStringParams? queryStringParams)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                await _service.BulkUpdate(model, queryStringParams.FilterExpression);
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
            return Ok(MsgKeys.UpdatedSuccessfully);
        }

        /// <summary>
        /// Gets the machine images.
        /// </summary>
        /// <param name="id">The machine id.</param>
        /// <returns>Machine images.</returns>
        [HttpGet("Images/{id}")]
        public async Task<IActionResult> GetImages(int id)
        {
            var imagePaths = await _service.GetImagePaths(id);
            return Ok(new { Items = imagePaths });
        }

        /// <summary>
        /// Gets all the images.
        /// </summary>
        /// <param name="id">The machine id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("Images/all/{id}")]
        public async Task<IActionResult> GetAllImages(int id)
        {
            var images = await _service.GetAllImages(id);
            return Ok(new { Items = images });
        }
    }
}
