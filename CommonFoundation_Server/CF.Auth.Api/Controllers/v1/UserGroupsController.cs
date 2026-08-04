using CF.Auth.Api.Services;
using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.User.Api.Controllers.v1
{
    /// <summary>
    /// The user groups controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UserGroupsController : PilotBaseController
    {
        private readonly IUserGroupsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserGroupsController"/> class.
        /// </summary>
        public UserGroupsController(IUserGroupsService service) => _service = service;

        /// <summary>
        /// Gets all user groups w.r.t to criteria provided in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string parameters object.</param>
        /// <returns>The result containing list of user groups.</returns>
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
        /// Get all active user groups.
        /// </summary>
        /// <returns>The list of acitve user groups.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetActive()
        {
            var response = await _service.GetActive();
            return Ok(new { Items = response });
        }

        /// <summary>
        /// Gets the specific user group by its id.
        /// </summary>
        /// <param name="id">The id of the required user group.</param>
        /// <returns>The User group model.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Response>> Get(int id)
        {
            var result = await _service.Get(id);
            if (result is null) return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// Creates new user group.
        /// </summary>
        /// <param name="model">The user group model.</param>
        /// <returns>The user group model containing id of the newly created user group.</returns>
        [HttpPost]
        public async Task<IActionResult> Post(UserGroupModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                var result = await _service.Post(model);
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
        /// Updates the user group.
        /// </summary>
        /// <param name="id">The id of the user group that needs to be updated.</param>
        /// <param name="model">The user group model object that contains properties of user group required to be updated.</param>
        /// <returns>Updated user group model.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, UserGroupModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            try
            {
                var result = await _service.Put(id, model);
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

        /// <summary>
        /// Deletes the specified user group.
        /// </summary>
        /// <param name="id">The id of the user group that needs to be deleted.</param>
        /// <returns>A success or failure.</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult<Response>> Delete(int id)
        {
            var result = await _service.Delete(id);

            if (result.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else if (result.ToString().Equals(MsgKeys.ChildEntityExists))
                return BadRequest(result);
            else
                return Ok(result);
        }

        /// <summary>
        /// Delete multiple user groups by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the user groups.</param>
        /// <returns>Success or failure code with respective message.</returns>
        [HttpPost("BulkDelete")]
        public async Task<IActionResult> BulkDelete(BulkDeleteModel model)
        {
            if (!ModelState.IsValid || model == null || !model.HasData())
                return Ok(MsgKeys.InvalidInputParameters);

            var result = await _service.BulkDelete(model);
            if (result is null)
                return BadRequest(MsgKeys.ChildEntityExists);

            return Ok(result, MsgKeys.DeletedSuccessfully);
        }

        /// <summary>
        /// Delete all user groups with respect to filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params object.</param>
        /// <returns>Delete response.</returns>
        [HttpDelete]
        public async Task<IActionResult> DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var result = await _service.DeleteAll(queryStringParams);
            if (result is null)
                return BadRequest(MsgKeys.ChildEntityExists);

            return Ok(result, MsgKeys.DeletedSuccessfully);
        }

        /// <summary>
        /// Gets all users by user group id.
        /// </summary>
        /// <param name="userGroupId">The user group id.</param>
        /// <returns>List of users.</returns>
        [HttpGet("Users/{userGroupId}")]
        public async Task<IActionResult> GetUsers(int userGroupId)
        {
            var response = await _service.GetUsers(userGroupId);
            return Ok(new { Items = response });
        }

        /// <summary>
        /// Gets the service point groups associated with specified user group.
        /// </summary>
        /// <param name="userGroupId">The user group id.</param>
        /// <returns>List of service point groups.</returns>
        [HttpGet("ServicePointGroups/{userGroupId}")]
        public async Task<IActionResult> GetServicePointGroups(int userGroupId)
        {
            var resposne = await _service.GetServicePointGroups(userGroupId);
            return Ok(new { Items = resposne });
        }
    }
}
