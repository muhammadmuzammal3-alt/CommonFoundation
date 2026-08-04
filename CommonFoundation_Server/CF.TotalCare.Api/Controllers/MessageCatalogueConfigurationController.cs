using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.MessageCatalogueConfiguration;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers
{
    /// <summary>
    /// This class contains all endpoints of message catalogue configuration.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class MessageCatalogueConfigurationController : PilotBaseController
    {
        private readonly IMessageCatalogueConfigurationService _service;
        
        /// <summary>
        /// Instantiate message catalogue configuration service.
        /// </summary>
        /// <param name="service"></param>
        public MessageCatalogueConfigurationController(IMessageCatalogueConfigurationService service)
        {
            _service = service;
        }

        /// <summary>
        /// Gets the list of messages catalogue configuration,
        /// on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of MessageCatalogueMappingModel.</returns>
        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                var result = _service.GetAll(queryStringParams);
                return Ok(result);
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
        /// Add new message catalogue configuration.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>MessageCatalogueConfigurationMappingAddModel that just added.</returns>
        [HttpPost]
        public async Task<ActionResult<MessageCatalogueConfigurationMappingAddModel>> Post([FromBody] MessageCatalogueConfigurationMappingAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = await _service.Post(model);
            return Ok(result);
        }

        /// <summary>
        /// Update existing message catalogue configuration and id should match model's Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>MessageCatalogueConfigurationMappingUpdateModel</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<MessageCatalogueConfigurationMappingUpdateModel>> Put(int id, MessageCatalogueConfigurationMappingUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }
            var updated = await _service.Put(model);
            return Ok(updated);
        }

        /// <summary>
        /// Delete message catalogue configuration.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>success or fail message.</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteById(long id)
        {
            var result = await _service.DeleteById(id);
            if (result.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else
                return Ok(MsgKeys.DeletedSuccessfully);
        }

        /// <summary>
        ///  Endpoint to delete all Global messages records, 
        ///  on the basis of filter expression in query string parameters. 
        /// </summary>
        /// <param name="queryStringParams"></param>
        /// <returns>success message or bad request if child exist</returns>
        [HttpDelete]
        public IActionResult DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var result = _service.DeleteAll(queryStringParams.FilterExpression);
            if (result is null)
                return BadRequest(MsgKeys.ChildEntityExists);
            return Ok(result, MsgKeys.DeletedSuccessfully);
        }

        /// <summary>
        /// Endpoint to delete bulk of message catalogue configuration records. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Success message or Invalid inputs</returns>
        [HttpPost("BulkDelete")]
        public async Task<IActionResult> BulkDelete(CustomBulkDeleteModel model)
        {
            if (!ModelState.IsValid || model == null || !model.HasData())
                return BadRequest(MsgKeys.InvalidInputParameters);

            var result = await _service.BulkDelete(model);

            if (result != null)
                return Ok(result, MsgKeys.DeletedSuccessfully);

            return BadRequest(MsgKeys.InvalidInputParameters);
        }

        /// <summary>
        /// Gets all active message catalogue configuration.
        /// </summary>
        /// <returns>List of all active message catalogue configuration.</returns>
        [HttpGet("all")]
        public IActionResult GetActive()
        {
            return Ok(new { Items = _service.GetActive() });
        }

        /// <summary>
        /// Get Closing msgs.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>A Task.</returns>
        [HttpGet(nameof(ClosingMsgs) + "/{id}")]
        public async Task<IActionResult> ClosingMsgs(long id)
        {
            return Ok(new { Items = await _service.GetClosingMsgs(id) });
        }

        /// <summary>
        /// Get Closing msgs.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>A Task.</returns>
        [HttpGet(nameof(AllMsgs))]
        public async Task<IActionResult> AllMsgs()
        {
            return Ok(new { Items = await _service.GetMsgs() });
        }

        /// <summary>
        /// Get Closing msgs.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>A Task.</returns>
        [HttpGet(nameof(AllowDuplicateMsgs))]
        public  IActionResult AllowDuplicateMsgs()
        {
            return Ok(new { Items =  _service.GetAllowDuplicateMsg() });
        }
    }
}
