using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.GlobalMessage;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers
{
    /// <summary>
    /// This class contains all endpoints of global messages.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class GlobalMessagesController : PilotBaseController
    {
        private readonly IGlobalMessagesService _service;

        /// <summary>
        /// Instanciate global messages service.
        /// </summary>
        /// <param name="service"></param>
        public GlobalMessagesController(IGlobalMessagesService service)
        {
            _service = service;
        }

        /// <summary>
        /// Gets the list of Global messages, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of GlobalMessagesModel.</returns>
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
        /// Endpoint to get all active Global messages records, on the basis of filter expression in query string parameters. 
        /// </summary>
        /// <param name="queryStringParams"></param>
        /// <returns>A list of all active Global messages</returns>
        [HttpGet("all")]
        public IActionResult GetActive([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                var result = _service.GetActive(queryStringParams.FilterExpression);
                return Ok(new { Items = result });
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
        /// Endpoint to get all active Global messages records, on the basis of filter expression in query string parameters. 
        /// </summary>
        /// <param name="queryStringParams"></param>
        /// <returns>A list of all active Global messages</returns>
        [HttpGet("allWithOutInfo")]
        public IActionResult GetActiveWithOutInfo([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                var result = _service.GetActiveWithOutInfo(queryStringParams.FilterExpression);
                return Ok(new { Items = result });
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
        /// Add global message with the model.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Global message add model that just added.</returns>
        [HttpPost]
        public IActionResult Post([FromBody] GlobalMessagesAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }
            var result = _service.Post(model);
            if (result == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }
            return Ok(result);
        }

        /// <summary>
        /// Update global message with the model.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>Global message update model that just updated</returns>
        [HttpPut("{id}")]
        public ActionResult<GlobalMessagesUpdateModel> Put(int id, GlobalMessagesUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }
            var updated = _service.Put(model);
            return Ok(updated);
        }

        /// <summary>
        /// Delete Global message by Id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>success or not found or bad request</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteById(long id)
        {
            var result = await _service.DeleteById(id);
            if (result.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else if (result.Equals(MsgKeys.InvalidInputParameters))
                return BadRequest();
            else
                return Ok(MsgKeys.DeletedSuccessfully);
        }

        /// <summary>
        ///  Endpoint to delete all Global messages records, on the basis of filter expression in query string parameters. 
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
        /// Endpoint to delete bulk of Global messages records. 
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
        /// Updates message severity and/or colour and/or message type and/or global category,
        /// of multiple global messages.
        /// </summary>
        /// <param name="model">Global messages bulk update model object containing information to be updated.</param>
        /// <returns>Success or failure message.</returns>
        [HttpPut("BulkUpdate")]
        public async Task<IActionResult> BulkUpdate([FromBody] GlobalMessagesBulkUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null 
                                    || (model.SeverityId == null && model.GlobalCategoryId == null
                                    && model.SourceId == null && model.ColourId == null
                                     && model.DowntimeCategorySetupId == null))
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                var result = await _service.BulkUpdate(model);
                if (result) return Ok(MsgKeys.UpdatedSuccessfully);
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
            return BadRequest();
        }
        /// <summary>
        /// Updates message severity and/or colour and/or message type and/or global category,
        /// of multiple global messages.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <param name="model">Global messages bulk update model object containing information to be updated.</param>
        /// <returns>Success or failure message.</returns>
        [HttpPost("BulkUpdate")]
        public async Task<IActionResult> BulkUpdate([FromBody] GlobalMessagesBulkUpdateModelBase model, 
                                                    [FromQuery] QueryStringParams? queryStringParams)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null
                                    || (model.SeverityId == null && model.GlobalCategoryId == null
                                    && model.SourceId == null && model.ColourId == null
                                    && model.DowntimeCategorySetupId == null))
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

        [HttpGet("AllColours")]
        public IActionResult GetAllColours()
        {
            try
            {
                var result = _service.GetAllColours();
                return Ok(new { Items = result });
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
    }
}
