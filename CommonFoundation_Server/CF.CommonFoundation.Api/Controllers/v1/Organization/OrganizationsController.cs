using CF.CommonFoundation.Api.Services.Organization;
using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Controllers.v1
{
    /// <summary>
    /// The Organizations Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class OrganizationsController : PilotBaseController
    {
        private readonly IOrganizationsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationsController"/> class.
        /// </summary>
        /// <param name="service">Organization Service.</param>
        public OrganizationsController(IOrganizationsService service)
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
            try
            {
                PagedResult<OrganizationModel> pagedResult = _service.GetAll(queryStringParams);
                return Ok(pagedResult);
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
        /// Get all allDateFormates.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("allDateFormates")]
        public async Task<IActionResult> GetDateFormates()
        {
            var result = await _service.GetDateFormates();
            if (!result.Any())
                return NotFound();
            return Ok(new { Items = result });
        }

        /// <summary>
        /// Get all ThousandSeparators.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("ThousandSeparators")]
        public async Task<IActionResult> GetThousandSeparator()
        {
            var result = await _service.GetThousandSeparator();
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
        public async Task<ActionResult<Response>> Get(int id)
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
        /// <param name="file"></param>
        /// <returns>An ActionResult.</returns>
        [HttpPost()]
        public async Task<IActionResult> Post([FromForm] string model, IFormFile file)
        {
            var OrganizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<OrganizationModel>(model);

            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);
            try
            {
                var result = await _service.Post(OrganizationModel, file);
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
        /// <param name="file"></param>
        /// <returns>An action result of response object.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Put([FromForm] string model, int id, IFormFile file)
        {
            try
            {
                var OrganizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<OrganizationModel>(model);

                // Checking if the passed Model is valid
                if (!ModelState.IsValid || model == null)
                {
                    return BadRequest(MsgKeys.InvalidInputParameters);
                }
                var result = await _service.Put(id, OrganizationModel, file);
                if (result is null)
                    return NotFound();
                else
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
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete("{id}")]
        public ActionResult<Response> Delete(int id)
        {
            var response = _service.Delete(id).ToString();
            if (response.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else if (response.Equals(MsgKeys.DeletedSuccessfully))
                return Ok(response);
            else
                return BadRequest(response);
        }

        /// <summary>
        /// Get all organization types.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("Types")]
        public ActionResult<IEnumerable<OrganizationTypeModel>> GetTypes()
        {
            var result = _service.GetTypes();
            if (!result.Any())
                return NotFound();
            return Ok(new { Items = result });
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
            if (result != null)
                return Ok(result, MsgKeys.DeletedSuccessfully);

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
            var result = _service.DeleteAll(queryStringParams);
            return Ok(result);
        }

        /// <summary>
        /// Gets the service points.
        /// </summary>
        /// <param name="OrganizationId">The service point group id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("Contacts/{OrganizationId}")]
        public async Task<IActionResult> GetContacts(int OrganizationId)
        {
            var items = await _service.GetContacts(OrganizationId);
            return Ok(new { Items = items });
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpPost("EmailAlert")]
        public async Task<IActionResult> PostEmailAlert(EmailAlertAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || model.OrganizationId == 0)
                return BadRequest(MsgKeys.InvalidInputParameters);
            try
            {
                var result = await _service.PostEmailAlert(model);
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
        /// <returns>An action result of response object.</returns>
        [HttpPut("EmailAlert/{id}")]
        public async Task<IActionResult> PutEmailAlert(EmailAlertUpdateModel model, int id)
        {
            try
            {
                // Checking if the passed Model is valid
                if (!ModelState.IsValid || model == null || id != model.Id)
                {
                    return BadRequest(MsgKeys.InvalidInputParameters);
                }
                var result = await _service.PutEmailAlert(model);
                if (result is null)
                    return NotFound();
                else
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
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpPost("SMSAlert")]
        public async Task<IActionResult> PostSMSAlert(SMSAlertAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || model.OrganizationId == 0)
                return BadRequest(MsgKeys.InvalidInputParameters);
            try
            {
                var result = await _service.PostSMSAlert(model);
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
        /// <returns>An action result of response object.</returns>
        [HttpPut("SMSAlert/{id}")]
        public async Task<IActionResult> PutSMSAlert(SMSAlertUpdateModel model, int id)
        {
            try
            {
                // Checking if the passed Model is valid
                if (!ModelState.IsValid || model == null || id != model.Id)
                {
                    return BadRequest(MsgKeys.InvalidInputParameters);
                }
                var result = await _service.PutSMSAlert(model);
                if (result is null)
                    return NotFound();
                else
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
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpPost("ViberAlert")]
        public async Task<IActionResult> PostViberAlert(ViberAlertAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || model.OrganizationId == 0)
                return BadRequest(MsgKeys.InvalidInputParameters);
            try
            {
                var result = await _service.PostViberAlert(model);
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
        /// <returns>An action result of response object.</returns>
        [HttpPut("ViberAlert/{id}")]
        public async Task<IActionResult> PutViberAlert(ViberAlertUpdateModel model, int id)
        {
            try
            {
                // Checking if the passed Model is valid
                if (!ModelState.IsValid || model == null || id != model.Id)
                {
                    return BadRequest(MsgKeys.InvalidInputParameters);
                }
                var result = await _service.PutViberAlert(model);
                if (result is null)
                    return NotFound();
                else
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
    }
}
