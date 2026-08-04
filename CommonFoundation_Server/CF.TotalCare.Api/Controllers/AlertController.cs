using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.Alert;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers
{
    /// <summary>
    /// This class contains all endpoints of Alerts.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AlertController : PilotBaseController
    {
        private readonly IAlertService _service;

        public AlertController(IAlertService service)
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

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var model = _service.GetById(id);

            if (model == null) return NotFound();

            return Ok(model);
        }

        [HttpGet("Hello")]
        public IActionResult GetHello()
        {
            return Ok(new { hello = "Hello"});
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AlertAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            var result = await _service.Create(model);

            if (result == null) return BadRequest(MsgKeys.DuplicateValueExist);

            return Ok(result);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, AlertUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                model = await _service.Update(model);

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


        [HttpDelete("{id}")]
        public ActionResult DeleteById(long id)
        {
            var result = _service.DeleteById(id);

            if (result.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else if (result.Equals(MsgKeys.InvalidInputParameters))
                return BadRequest();
            else
                return Ok(MsgKeys.DeletedSuccessfully);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var result = await _service.DeleteAllAsync(queryStringParams);

            if (result is null)
                return BadRequest(MsgKeys.ChildEntityExists);

            return Ok(result, MsgKeys.DeletedSuccessfully);
        }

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

        [HttpGet("Reminder/{id}")]
        public IActionResult GetReminder(int id)
        {
            var model = _service.GetReminderById(id);

            if (model == null) return NotFound();

            return Ok(model);
        }

        [HttpPost("Reminder")]
        public async Task<IActionResult> PostReminder([FromBody] AlertReminderAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            var result = await _service.CreateReminder(model);

            if (result == null) return BadRequest(MsgKeys.InvalidInputParameters);

            return Ok(result);
        }

        [HttpPut("Reminder/{id}")]
        public async Task<IActionResult> PutReminder(int id, AlertReminderUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                model = await _service.UpdateReminder(model);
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

        [HttpDelete("DeleteReminder/{id}")]
        public ActionResult DeleteReminderById(long id)
        {
            var result = _service.DeleteReminderById(id);

            if (result.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else if (result.Equals(MsgKeys.InvalidInputParameters))
                return BadRequest();
            else
                return Ok(MsgKeys.DeletedSuccessfully);
        }

        [HttpDelete("DeleteAllReminder")]
        public IActionResult DeleteAllReminder([FromQuery] QueryStringParams? queryStringParams)
        {
            var result = _service.DeleteAllReminder(queryStringParams.FilterExpression);

            if (result is null)
                return BadRequest(MsgKeys.ChildEntityExists);

            return Ok(result, MsgKeys.DeletedSuccessfully);
        }

        [HttpPost("Reminder/BulkDelete")]
        public async Task<IActionResult> BulkDeleteReminder(CustomBulkDeleteModel model)
        {
            if (!ModelState.IsValid || model == null || !model.HasData())
                return BadRequest(MsgKeys.InvalidInputParameters);

            var result = await _service.BulkDeleteReminder(model);

            if (result != null)
                return Ok(result, MsgKeys.DeletedSuccessfully);

            return BadRequest(MsgKeys.InvalidInputParameters);
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpPost]
        [Route("allEmailTemplatesByOrganizationIds")]
        public IActionResult GetAllEmailTemplateByOrganizationIds(CustomBulkDeleteModel organizationIds)
        {
            var items = _service.GetAllEmailTemplateByOrganizationIds(organizationIds);
            return Ok(new { Items = items });
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpPost]
        [Route("allSMSTemplatesByOrganizationIds")]
        public IActionResult GetAllSMSTemplateByOrganizationIds(CustomBulkDeleteModel organizationIds)
        {
            var items = _service.GetAllSMSTemplateByOrganizationIds(organizationIds);
            return Ok(new { Items = items });
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpPost]
        [Route("allViberTemplatesByOrganizationIds")]
        public IActionResult GetAllViberTemplateByOrganizationIds(CustomBulkDeleteModel organizationIds)
        {
            var items = _service.GetAllViberTemplateByOrganizationIds(organizationIds);
            return Ok(new { Items = items });
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpPost]
        [Route("allTemplatesByOrganizationIds")]
        public IActionResult GetAllTemplateByOrganizationIds(CustomBulkDeleteModel organizationIds)
        {
            var items = _service.GetAllTemplatesByOrganizationIds(organizationIds);
            return Ok(new { Items = items });
        }
    }
}
