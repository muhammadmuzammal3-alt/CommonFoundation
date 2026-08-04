using CF.Auth.Api.Services.RoleScreens;
using CF.Auth.Api.Services.Screens;
using CF.Shared.Models;
using CF.Shared.Models.Privileges;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.User.Api.Controllers.v1
{
    /// <summary>
    /// The RoleScreens Controller.
    /// This controller is responsible for providing list of screens and their related screen elements by user role.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class RoleScreensController : PilotBaseController
    {
        private readonly IRoleScreensService _service;
        private readonly IScreensService _screensService;


        /// <summary>
        /// Initializes a new instance of the <see cref="RoleScreensController"/> class.
        /// </summary>
        public RoleScreensController(IRoleScreensService service, IScreensService screensService)
        {
            _screensService = screensService;
            _service = service;
        }

        /// <summary>
        /// Gets list of role screens in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string parameters.</param>
        /// <returns>List of role screen Models.</returns>
        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                var result = _service.GetAll(queryStringParams);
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
        /// All active role screens.
        /// </summary>
        /// <returns>A list of role screens.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetActive()
        {
            var list = await _service.GetActive();
            return Ok(new { Items = list });

        }

        /// <summary>
        /// Get List of RoleScreenModel by specific role id.
        /// </summary>
        /// <param name="roleId">User's Role Id on the basis of which RoleScreenModels are required.</param>
        /// <returns>A list of RoleScreenModel by specific role id.</returns>
        [HttpGet]
        [Route("{roleId}")]
        public async Task<IActionResult> GetScreensByRoleId(int roleId)
        {
            var list = await _service.GetScreensByRoleId(roleId);

            return Ok(new { Items = list });
        }

        /// <summary>
        /// Get List of RoleScreenElementModel by specific role id.
        /// </summary>
        /// <param name="roleId">User's Role Id on the basis of which RoleScreenElementModels are required.</param>
        /// <returns>List of role screen elements.</returns>
        [HttpGet]
        [Route("Elements/{roleId}")]
        public async Task<ActionResult<IEnumerable<RoleScreenElementModel>>> GetElementsByRoleId(int roleId)
        {
            var list = await _service.GetElementsByRoleId(roleId);
            return Ok(new { Items = list });
        }

        /// <summary>
        /// Get List of RoleScreenElementModel by specific role id and screen id.
        /// </summary>
        /// <param name="roleId">User's Role Id on the basis of which RoleScreenElementModels are required.</param>
        /// <param name="screenId">Screen Id on the basis of which RoleScreenElementModels are required.</param>
        /// <returns>List of role screen element Models.</returns>
        [HttpGet]
        [Route("Elements/{roleId}/{screenId}")]
        public async Task<ActionResult> GetElementsByRoleAndScreenId(int roleId, int screenId)
        {
            var list = await _service.GetElementsByRoleAndScreenId(roleId, screenId);
            return Ok(new { Items = list });
        }

        /// <summary>
        /// Adds New RoleScreen.
        /// </summary>
        /// <param name="model">Role screen model.</param>
        /// <returns>If Successfull returns the RoleScreenModel object.</returns>
        [HttpPost]
        public async Task<IActionResult> PostRoleScreen(RoleScreenModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            return Ok(await _service.PostRoleScreen(model));
        }

        /// <summary>
        /// Adds New RoleScreenElement
        /// </summary>
        /// <param name="model">Fields wrapped in RoleScreenElementModel which are to be inserted.</param>
        /// <returns>If Successful returns the RoleScreenElementModel object</returns>
        [HttpPost]
        [Route("Elements")]
        public async Task<IActionResult> PostRoleScreenElement(RoleScreenElementModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            try
            {
                var result = await _service.PostRoleScreenElement(model);
                if (result.Equals(MsgKeys.InvalidInputParameters))
                    return BadRequest(MsgKeys.InvalidInputParameters);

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
        /// Adds New RoleScreenElement privileges information for the role after deleting old ones.
        /// </summary>
        /// <param name="roleId">Role id of the role for which privileges are being updated.</param>
        /// <param name="screenId">Screen id of the elements for which privileges are being updated.</param>
        /// <param name="models">Fields wrapped in RoleScreenElementModel List which are to be inserted.</param>
        /// <returns>If Successfull returns success message.</returns>
        [HttpPost]
        [Route("Elements/BulkInsert/{roleId}/{screenId}")]
        public async Task<IActionResult> BulkInsertElements(int roleId, int screenId, List<RoleScreenElementModel> models)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || models == null || models.Exists(d => d.RoleId != roleId))
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            try
            {
                var result = await _service.BulkInsertElements(roleId, screenId, models);
                if (result.Equals(MsgKeys.InvalidInputParameters))
                    return BadRequest(MsgKeys.InvalidInputParameters);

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
