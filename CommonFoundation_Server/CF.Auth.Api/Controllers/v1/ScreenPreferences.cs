using CF.Auth.Api.Services;
using CF.Shared.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CF.Auth.Api.Controllers.v1
{
    /// <summary>
    /// The column preferences controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ScreenPreferencesController : PilotBaseController
    {
        private readonly IScreenPreferencesService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScreenPreferencesController"/> class.
        /// </summary>
        public ScreenPreferencesController(IScreenPreferencesService service) => _service = service;

        /// <summary>
        /// Adds the screen preferences.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="screenId">The screen id.</param>
        /// <returns>A Task.</returns>
        [HttpPut("{userId}/{screenId}")]
        public async Task<IActionResult> AddScreenPreferences(int userId, int screenId)
        {
            var response = await _service.AddScreenPreferences(userId, screenId);
            return Ok(response);
        }

        /// <summary>
        /// Gets all the preferences.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>A Task of action result.</returns>
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetAllPreferences(int userId)
        {
            var response = await _service.GetAllPreferences(userId);
            return Ok(new { Items = response });
        }

        /// <summary>
        /// Adds the screen preferences.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="screenId">The screen id.</param>
        /// <returns>A Task.</returns>
        [HttpDelete("{userId}/{screenId}")]
        public async Task<IActionResult> RemoveScreenPreferences(int userId, int screenId)
        {
            var response = await _service.RemoveScreenPreferences(userId, screenId);
            return Ok(response);
        }

        /// <summary>
        /// Adds the screen page size preferences.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="screenId">The screen id.</param>
        /// <param name="pageSize"></param>
        /// <returns>A Task.</returns>
        [HttpPut("{userId}/{screenId}/{pageSize}")]
        public async Task<IActionResult> AddScreenPageSizePreferences(int userId, int screenId, int pageSize)
        {
            var response = await _service.AddScreenPageSizePreferences(userId, screenId, pageSize);
            return Ok(response);
        }
    }
}
