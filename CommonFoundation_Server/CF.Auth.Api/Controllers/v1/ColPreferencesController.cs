using CF.Auth.Api.Services.ColPreference;
using CF.Shared.Models.Privileges;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.Auth.Api.Controllers.v1
{
    /// <summary>
    /// The column preferences controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ColPreferencesController : PilotBaseController
    {
        private readonly IColPreferenceService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="ColPreferencesController"/> class.
        /// </summary>
        /// <param name="service">The col preferences service</param>       
        public ColPreferencesController(IColPreferenceService service)
        {
            _service = service;
        }

        /// <summary>
        /// Post visibility of columns.
        /// </summary>
        /// <param name="userId">The id of the user for which column visibility is being set.</param>
        /// <param name="model">The screen column model containing list of column names.</param>
        /// <returns>A success or failure message.</returns>
        [HttpPost("visible/{userId}")]
        public IActionResult PostVisibility(int userId, ColumnsModel model)
        {
            if (!ModelState.IsValid || model == null || userId != model.UserId)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                var result = _service.PostVisibility(userId, model);

                if (result == MsgKeys.InvalidInputParameters)
                    return BadRequest(result);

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
        /// Post ordering of screen columns.
        /// </summary>
        /// <param name="userId">The id of the user for which column visibility is being set.</param>
        /// <param name="model">The screen column model.</param>
        /// <returns>A success or failure message.</returns>
        [HttpPost("order/{userId}")]
        public IActionResult PostOrdering(int userId, ColumnsModel model)
        {
            if (!ModelState.IsValid || model == null || userId != model.UserId)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                var result = _service.PostOrdering(model);

                if (result == MsgKeys.InvalidInputParameters)
                    return BadRequest(result);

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
        /// Gets all screen columns of the specified user, in the order, in which they were set by the user.
        /// </summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>List of columns in user defined order.</returns>
        [HttpGet("visible/{userId}")]
        public IActionResult GetVisible(int userId)
        {
            try
            {
                var result = _service.GetVisible(userId);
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
        /// Gets all screen columns of the specified user of the specified screen, in the order, in which they were set by the user.
        /// </summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="screenId">The id of the screen.</param>
        /// <returns>List of columns in user defined order.</returns>
        [HttpGet("visible/{userId}/{screenId}")]
        public IActionResult GetVisible(int userId, int screenId)
        {
            try
            {
                var result = _service.GetVisible(userId, screenId);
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
