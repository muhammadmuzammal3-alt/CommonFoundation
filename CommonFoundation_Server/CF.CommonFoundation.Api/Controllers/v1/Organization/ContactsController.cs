using CF.CommonFoundation.Api.Models.MetaData;
using CF.CommonFoundation.Api.Services.Organization;
using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Controllers.v1.Organization
{
    /// <summary>
    /// The Contacts Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ContactsController : PilotBaseController
    {
        private readonly IContactsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationsController"/> class.
        /// </summary>
        /// <param name="service">Organization Service.</param>
        public ContactsController(IContactsService service)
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
        [HttpGet]
        [Route("all")]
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
        public async Task<IActionResult> Post(ContactAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);
            AllContactsModel returnModel;
            try
            {
                returnModel = await _service.Create(model);

                //Duplicates on contact must not be allowed.
                if (returnModel == null) return BadRequest(MsgKeys.DuplicateValueExist);
                if (returnModel?.Domains != null)
                {
                    string combinedString = string.Join(",", returnModel.Domains);
                    return BadRequest(combinedString);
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

            return Ok(returnModel);
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, ContactUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
                return BadRequest(MsgKeys.InvalidInputParameters);
            AllContactsModel returnModel;

            returnModel = await _service.Update(model);

            //If duplicate S/N exist then return
            if (returnModel == null) return BadRequest(MsgKeys.DuplicateValueExist);

            if (returnModel?.Domains != null)
            {
                string combinedString = string.Join(",", returnModel.Domains);
                return BadRequest(combinedString);
            }

            return Ok(returnModel);
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("allContactTypes")]
        public async Task<IActionResult> GetContactTypes()
        {
            var items = await _service.GetAllContactTypes();
            return Ok(new { Items = items });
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

            return BadRequest(MsgKeys.ChildEntityExists);
        }

        /// <summary>
        /// Updates message severity and/or colour and/or message type and/or global category,
        /// of multiple global messages.
        /// </summary>
        /// <param name="model">Global messages bulk update model object containing information to be updated.</param>
        /// <returns>Success or failure message.</returns>
        [HttpPut("BulkUpdate")]
        public async Task<IActionResult> BulkUpdate([FromBody] ContactBulkUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)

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
        /// Delete Global message by Id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>success or not found or bad request</returns>
        [HttpDelete("{id}")]
        public ActionResult DeleteById(long id)
        {
            var result = _service.DeleteById(id);
            if (result.Equals(MsgKeys.ChildEntityExists))
                return BadRequest(MsgKeys.ChildEntityExists);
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

            if (result != null)
                return Ok(result, MsgKeys.DeletedSuccessfully);

            return BadRequest(MsgKeys.ChildEntityExists);
        }

        /// <summary>
        /// Gets the service point groups.
        /// </summary>
        /// <param name="contactId">The service point id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("ServicePoints/{ContactId}")]
        public async Task<IActionResult> GetServicePoints(int contactId)
        {
            var modelList = new List<ServicePointModel>();
            try
            {
                modelList = await _service.GetServicePoints(contactId);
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

            return Ok(new { Items = modelList });
        }

        /// <summary>
        /// Gets the service point groups.
        /// </summary>
        /// <param name="contactId">The service point id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("Locations/{ContactId}")]
        public async Task<IActionResult> GetLocations(int contactId)
        {
            var modelList = new List<LocationModel>();
            try
            {
                modelList = await _service.GetLocations(contactId);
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

            return Ok(new { Items = modelList });
        }

        /// <summary>
        /// Gets the service point groups.
        /// </summary>
        /// <param name="contactId">The service point id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("ServicePointGroups/{ContactId}")]
        public async Task<IActionResult> GetServicePointGroups(int contactId)
        {
            var modelList = new List<ServicePointGroupModel>();
            try
            {
                modelList = await _service.GetServicePointGroups(contactId);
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

            return Ok(new { Items = modelList });
        }

        /// <summary>
        /// Gets the Contact.
        /// </summary>
        /// <param name="id">The Contact Id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("Contact/{id}")]
        public IActionResult Get(int id)
        {
            AllContactsModel modelList = new();
            try
            {
                modelList = _service.GetContactById(id);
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

            return Ok(new { Items = modelList });
        }

        /// <summary>
        /// Hard Delete By Id.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        [HttpPost(nameof(HardDeleteById))]
        public async Task<IActionResult> HardDeleteById([FromBody] HardDeleteContactByIdModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                var result = await _service.HardDeleteContactById(model);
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
    }
}
