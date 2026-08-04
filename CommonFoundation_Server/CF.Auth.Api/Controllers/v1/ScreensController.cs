using CF.Auth.Api.Models;
using CF.Auth.Api.Services.Screens;
using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.User.Api.Controllers.v1
{
    /// <summary>
    /// The Screens Controller.
    /// This controller is responsible for providing list of screens and their related screen elements.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ScreensController : PilotBaseController
    {
        private readonly IScreensService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScreensController"/> class.
        /// </summary>
        public ScreensController(IScreensService service) => _service = service;

        /// <summary>
        /// Get All Screens.
        /// </summary>
        /// <param name="queryStringParams">Optional QueryStringParams (from request query string) for filtering, ordering and paging of data</param>
        /// <returns>A list of screen model.</returns>
        [HttpGet]
        public ActionResult<IEnumerable<ScreensModel>> GetScreens([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                var result = _service.GetScreens(queryStringParams);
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
        /// Get All Screens.
        /// </summary>
        /// <returns>List of screens model.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetAllScreens()
        {
            var response = await _service.GetAllScreens();
            return Ok(new { Items = response });
        }

        /// <summary>
        /// Get All Screens.
        /// </summary>
        /// <returns>List of screens model.</returns>
        [HttpGet]
        [Route("allPrivileges")]
        public IActionResult GetAllPrivileges()
        {
            var result = _service.GetAllPrivileges();

            return Ok(new {Items = result});
        }

        /// <summary>
        /// Get specific screen by its Id.
        /// </summary>
        /// <param name="id">Id of the required screen</param>
        /// <returns>Screens model.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<ScreensModel>> GetScreen(int id)
        {
            var result = await _service.GetScreen(id);

            if (result is null) return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Get List of Screen Elements by its ScreenId.
        /// </summary>
        /// <param name="screenId">Id of the screen.</param>
        /// <returns>List of screen elements.</returns>
        [HttpGet]
        [Route("Elements/{screenId}")]
        public async Task<IActionResult> GetElementsByScreenId(int screenId)
        {
            var response = await _service.GetElementsByScreenId(screenId);
            return Ok(new { Items = response });
        }

        /// <summary>
        /// Creates new screen.
        /// </summary>
        /// <param name="model">The screens model.</param>
        /// <returns>An object of newly created screen model.</returns>
        [HttpPost]
        public ActionResult<ScreensModel> PostScreen(ScreensModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }
            var result = _service.PostScreen(model);
            return Ok(result);
        }

        /// <summary>
        /// Updates the screen.
        /// </summary>
        /// <param name="id">id of screen that is being updated.</param>
        /// <param name="model">The screens model.</param>
        /// <returns>An object of updated screen model.</returns>
        [HttpPut("{id}")]
        public ActionResult<ScreensModel> PutScreen(int id, ScreensModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }
            var result = _service.PutScreen(id, model);
            return Ok(result);
        }

        /// <summary>
        /// Creates multiple screens.
        /// </summary>
        /// <param name="screenNames">The list of screen names that needs to be created.</param>
        /// <returns>A success or failure message.</returns>
        [HttpPost]
        [Route("BulkInsert")]
        public ActionResult<Response> PostAll(List<string> screenNames)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || screenNames == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }
            var result = _service.PostAll(screenNames);
            return Ok(result);
        }
    }
}
