using CF.Auth.Api.Models;
using CF.Auth.Api.Services.Users;
using CF.Auth.Api.Services.VerifyUser;
using CF.Shared.Models;
using CF.Shared.Models.Privileges;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;

namespace CF.User.Api.Controllers.v1
{
    /// <summary>
    /// The users controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UsersController : PilotBaseController
    {
        private readonly IUsersService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersController"/> class.
        /// </summary>
        /// <param name="service">Users service.</param>
        public UsersController(IUsersService service)
        {
            _service = service;
        }

        /// <summary>
        /// Gets the users with specified pagination and filteration request.
        /// </summary>
        /// <param name="queryStringParams">The pagination and filteration query string params.</param>
        /// <returns>A list of users Model.</returns>
        [HttpGet]
        public ActionResult<Response> GetUser([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                var result = _service.GetUser(queryStringParams);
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
        /// Get all active users (IsActive property equals to true).
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetActive()
        {
            var result = await _service.GetActive();
            return Ok(new { Items = result });
        }

        /// <summary>
        /// Gets the user with user id.
        /// </summary>
        /// <param name="id">The id of the User.</param>
        /// <returns>The user model.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var result = await _service.GetUser(id);

            if (result == null) return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Gets the user types.
        /// </summary>
        /// <returns>The list of user types.</returns>
        [HttpGet]
        [Route("Types")]
        public IActionResult GetTypes()
        {
            return Ok(new { items = _service.GetTypes() });
        }

        /// <summary>
        /// Gets the specific user's roles.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>List of user roles.</returns>
        [HttpGet]
        [Route("Roles/{userId}")]
        public async Task<IActionResult> GetRoles(int userId)
        {
            var list = await _service.GetRoles(userId);
            return Ok(new { items = list });
        }

        /// <summary>
        /// Gets the specific user's groups.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>List of user groups.</returns>
        [HttpGet]
        [Route("Groups/{userId}")]
        public async Task<IActionResult> GetGroups(int userId)
        {
            var list = await _service.GetGroups(userId);
            return Ok(new { items = list });
        }

        /// <summary>
        /// Update user preferences.
        /// </summary>
        /// <returns>A Success Message</returns>
        [HttpPut]
        [Route("Preferences/{userId}")]
        public async Task<ActionResult> PutPreferences(int userId, UserPreferencesModel preferencesModel)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || preferencesModel == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            var result = await _service.PutPreferences(userId, preferencesModel);

            return Ok(new { Items = result });
        }

        /// <summary>
        /// Adds new user including insertion of user in Microsoft Identity framework.
        /// </summary>
        /// <param name="model">The model containing UserName, Email and Password.</param>
        /// <returns>The newly created user.</returns>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UserReadModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(new { Message = MsgKeys.InvalidInputParameters });
            }

            // Registering the user
            var result = await _service.Post(model);

            if (result.Error != null)
            {
                return BadRequest(new { Message = MsgKeys.UserRegistrationFailed, Errors = _service.GetErrorMessageDictionary(result.Error.Message) });
            }

            // If registration failed
            if (!result.IdentityResult.Succeeded)
            {
                var dictionary = new Dictionary<string, string>();

                // Collect all errors in a dictionary
                foreach (IdentityError error in result.IdentityResult.Errors)
                {
                    dictionary[error.Code] = error.Description;
                }

                // Passing the errors dictionary to the json response
                return BadRequest(new { Message = MsgKeys.UserRegistrationFailed, Errors = dictionary });
            }

            // Registration passed
            return Ok(_service.ConvertEntityToModel(result.User));
        }

        /// <summary>
        /// Updates user data.
        /// </summary>
        /// <param name="id">The id of the user to be updated.</param>
        /// <param name="userModel">The UserReadModel containing the values to be updated.</param>
        /// <returns>The updated user model.</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<Response>> Put(int id, UserReadModel userModel)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || userModel == null || id != userModel.Id)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = await _service.Put(id, userModel);
            if (result.Error != null)
            {
                return BadRequest(new { Message = MsgKeys.UserUpdationFailed, Errors = _service.GetErrorMessageDictionary(result.Error.Message) });
            }

            // If update failed
            if (!result.IdentityResult.Succeeded)
            {
                var dictionary = new Dictionary<string, string>();

                // Collect all errors in a dictionary
                foreach (var error in result.IdentityResult.Errors)
                {
                    dictionary[error.Code] = error.Description;
                }

                // Passing the errors dictionary to the json response
                return BadRequest(new { Message = MsgKeys.UserUpdationFailed, Errors = dictionary });
            }

            // Update passed
            return Ok(_service.ConvertEntityToModel(result.User));
        }

        /// <summary>
        /// Deletes a specific user.
        /// </summary>
        /// <param name="id">The id of the user to delete.</param>
        /// <returns>Success or failure message.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);

            if (result == MsgKeys.DeletedSuccessfully) return Ok(result);

            if (string.IsNullOrWhiteSpace(result)) return NotFound();

            return BadRequest(result);
        }

        /// <summary>
        /// Updates user type and/or organization and/or user group, of multiple users.
        /// </summary>
        /// <param name="model">User bulk update model object containing information to be updated.</param>
        /// <returns>Success or failure message.</returns>
        [HttpPut("BulkUpdate")]
        public async Task<IActionResult> BulkUpdate([FromBody] UserBulkUpdateModel model)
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
        /// Updates user type and/or organization and/or user group, of multiple users on the basis of filter expression provided in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <param name="model">Bulk update model object containing information to be updated.</param>
        /// <returns>A success or failure message.</returns>
        [HttpPost("BulkUpdate")]
        public async Task<IActionResult> BulkUpdate([FromBody] UserBulkUpdateModelBase model, [FromQuery] QueryStringParams? queryStringParams)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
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

        /// <summary>
        /// Updates the user password.
        /// User password's hash is stored in identity user table.
        /// </summary>
        /// <param name="id">User id (int) of user that links identity user to system user.</param>
        /// <param name="model">The model containing username and password. (Current implementation does not updates username) </param>
        /// <returns>A success or failure message.</returns>
        [HttpPut]
        [Route("UserCredentials/{id}")]
        public async Task<IActionResult> PutUserCredentials(int id, UserCredentialsModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = await _service.PutUserCredentials(model); 
            if (result.Error != null)
            {
                return BadRequest(new { Message = MsgKeys.UserUpdationFailed, Errors = _service.GetErrorMessageDictionary(result.Error.Message) });
            }

            // If update failed
            if (result.IdentityResult.Succeeded) return Ok(MsgKeys.UpdatedSuccessfully);

            var dictionary = new Dictionary<string, string>();

            // Collect all errors in a dictionary
            foreach (var error in result.IdentityResult.Errors)
            {
                dictionary[error.Code] = error.Description;
            }

            // Passing the errors dictionary to the json response
            return BadRequest(new { Message = MsgKeys.UserUpdationFailed, Errors = dictionary });
        }

        /// <summary>
        /// Sends email confirmation link to user's email address.
        /// </summary>
        /// <param name="id">The id of the user, whose email address needs to be confirmed.</param>
        /// <param name="verifyUser">The user verification service</param>
        /// <returns>A success or failure message.</returns>
        [HttpGet]
        [Route("ResendEmailConfirmation/{id}")]
        public async Task<IActionResult> ResendEmailConfirmation(int id, [FromServices] IUserVerificationService verifyUser)
        {
            var result = await verifyUser.ResendEmailConfirmation(id);

            if (result) return Ok(MsgKeys.EmailConfirmationLinkSuccess);

            return BadRequest(MsgKeys.EmailConfirmationLinkFailure);
        }

        /// <summary>
        /// Delete multiple users by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the users.</param>
        /// <returns>Success or failure code with respective message.</returns>
        [HttpPost("BulkDelete")]
        public async Task<IActionResult> BulkDelete(BulkDeleteModel model)
        {
            if (!ModelState.IsValid || model == null || !model.HasData())
                return BadRequest(MsgKeys.InvalidInputParameters);

            var result = await _service.BulkDelete(model);

            if (result != null) return Ok(result, MsgKeys.DeletedSuccessfully);

            return BadRequest(MsgKeys.ChildEntityExists);
        }

        /// <summary>
        /// Deletes all users with respect to filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete]
        public IActionResult DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var result = _service.DeleteAll(queryStringParams.FilterExpression);

            if (result != null) return Ok(result, MsgKeys.DeletedSuccessfully);

            return BadRequest(MsgKeys.ChildEntityExists);
        }

        //[HttpPost(nameof(Test))]
        //public IActionResult Test([FromBody] dynamic client)
        //{
        //    return OkDynamic(Dyn2Dict(client));
        //}

        //private Dictionary<string, object> Dyn2Dict(dynamic dynObj)
        //{
        //    var dictionary = new Dictionary<string, object>();
        //    foreach (PropertyDescriptor propertyDescriptor in TypeDescriptor.GetProperties(dynObj))
        //    {
        //        object obj = propertyDescriptor.GetValue(dynObj);
        //        dictionary.Add(propertyDescriptor.Name, obj);
        //    }
        //    return dictionary;
        //}
    }
}