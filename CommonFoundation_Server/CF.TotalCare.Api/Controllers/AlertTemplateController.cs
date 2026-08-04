using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.AlertsTemplate;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers
{
    /// <summary>
    /// This class contains all endpoints of Consoles.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AlertTemplateController : PilotBaseController
    {
        private readonly IAlertTemplateService _service;

        public AlertTemplateController(IAlertTemplateService service)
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
        /// <returns>A list of all active Global messages</returns>
        [HttpGet("all")]
        public IActionResult GetActive()
        {
            try
            {
                var result = _service.GetActive();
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
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult of machine Model.</returns>
        [HttpPost]
        public async Task<IActionResult> Post(AlertTemplateAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);
            AlertTemplateAddModel returnModel;
            try
            {
                returnModel = await _service.Create(model);

                //Duplicates on contact must not be allowed.
                if (returnModel == null) return BadRequest(MsgKeys.DuplicateValueExist);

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

            return Ok(returnModel);
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, AlertTemplateUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
                return BadRequest(MsgKeys.InvalidInputParameters);
            AlertTemplateUpdateModel returnModel;

            returnModel = await _service.Update(model);

            //If duplicate S/N exist then return
            if (returnModel == null) return BadRequest(MsgKeys.DuplicateValueExist);

            return Ok(returnModel);
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("allCommunicationChannelDynamicFields")]
        public async Task<IActionResult> GetCommunicationChannelDynamicFields()
        {
            var items = await _service.GetCommunicationChannelDynamicFields();
            return Ok(new { Items = items });
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("allCommunicationChannels")]
        public async Task<IActionResult> GetCommunicationChannels()
        {
            var items = await _service.GetCommunicationChannels();
            return Ok(new { Items = items });
        }

        /// <summary>
        /// Delete Global message by Id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>success or not found or bad request</returns>
        [HttpDelete("{id}")]
        public ActionResult DeleteById(long id)
        {
            var response = _service.DeleteById(id).ToString();
            if (response.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else if (response.Equals(MsgKeys.DeletedSuccessfully))
                return Ok(response);
            else
                return BadRequest(response);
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

            return BadRequest(MsgKeys.DefaultOrAssociatedTemplateNotDeleted);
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

            if (result != null)
                return Ok(result, MsgKeys.DeletedSuccessfully);

            return BadRequest(MsgKeys.DefaultOrAssociatedTemplateNotDeleted);
        }
    }
}
