using CF.Auth.Api.Models;
using CF.Auth.Api.Services.ColPrivileges;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.Auth.Api.Controllers.v1
{
    /// <summary>
    /// The column privileges controller.
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ColPrivilegesController : PilotBaseController
    {
        private readonly IColPrivilegesService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="ColPrivilegesController"/> class.
        /// </summary>
        public ColPrivilegesController(IColPrivilegesService service)
        {
            _service = service;
        }

        /// <summary>
        /// Updates the column privileges.
        /// </summary>
        /// <returns>An IActionResult.</returns>
        [HttpPost]
        public IActionResult Post(WriteColPrivilegesModel model)
        {
            // Check if model state is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                var result = _service.Post(model);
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
        /// Gets the column privileges by role id and screen id.
        /// </summary>
        /// <param name="roleId">The role id.</param>
        /// <param name="screenId">The screen id.</param>
        /// <returns>A list of column privileges.</returns>
        [HttpGet("{roleId}/{screenId}")]
        public async Task<IActionResult> GetByRoleAndScreenId(int roleId, int screenId)
        {
            var items = await _service.GetByRoleAndScreenId(roleId, screenId);
            return Ok(new { Items = items });
        }
    }
}
