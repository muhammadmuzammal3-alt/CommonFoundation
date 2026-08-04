using CF.Auth.Api.Models;
using CF.Auth.Api.Services.ScreenElements;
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
    /// The screen elements controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ScreenElementsController : PilotBaseController
    {
        private readonly IScreenElementsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScreenElementsController"/> class.
        /// </summary>
        public ScreenElementsController(IScreenElementsService service)
        {
            _service = service;
        }

        /// <summary>
        /// Gets the screen elements by query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string parameters.</param>
        /// <returns>A list of screen elements.</returns>
        [HttpGet]
        public ActionResult<IEnumerable<ScreensModel>> GetScreenElements([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                var result = _service.GetScreenElements(queryStringParams);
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
        /// Get all active screen elements.
        /// </summary>
        /// <returns>List of active screen elements.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetAllScreenElements()
        {
            var result = await _service.GetAllScreenElements();
            return Ok(new { Items = result });
        }

        /// <summary>
        /// Gets the specified screen element.
        /// </summary>
        /// <param name="id">The id of the required screen element.</param>
        /// <returns>The required screen element model object.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetScreenElement(int id)
        {
            var result = await _service.GetScreenElement(id);

            if (result is null) return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Creates new screen element.
        /// </summary>
        /// <param name="model">The screen element model.</param>
        /// <returns>A newly created screen element object.</returns>
        [HttpPost]
        public ActionResult<ScreenElementModel> PostScreenElement(ScreenElementModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = _service.PostScreenElement(model);
            return Ok(result);
        }

        /// <summary>
        /// Updates the screen element.
        /// </summary>
        /// <param name="id">The id of the screen element to be updated.</param>
        /// <param name="model">The screen element model.</param>
        /// <returns>The object of updated screen element model.</returns>
        [HttpPut("{id}")]
        public ActionResult<ScreenElementModel> PutScreenElement(int id, ScreenElementModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = _service.PutScreenElement(id, model);
            return Ok(result);
        }

        /// <summary>
        /// Creates new screen elements of a particular screen.
        /// </summary>
        /// <param name="screenId">The screen id to which new screen elements will be associated.</param>
        /// <param name="screenElementNames">List of screen element names.</param>
        /// <returns>A success or failure message.</returns>
        [HttpPost]
        [Route("BulkInsert/{screenId}")]
        public ActionResult<Response> PostAll(int screenId, List<string> screenElementNames)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || screenElementNames == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = _service.PostAll(screenId, screenElementNames);
            return Ok(result);
        }
    }
}
