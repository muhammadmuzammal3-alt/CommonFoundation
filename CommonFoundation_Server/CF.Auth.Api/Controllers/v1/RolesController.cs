using CF.Auth.Api.Services;
using CF.Auth.Api.Services.RoleScreens;
using CF.Domain.Core.Entities;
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
    /// The roles controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class RolesController : PilotBaseController
    {
        private readonly IRolesService _service;
        private readonly IRoleScreensService _roleScreensService;

        /// <summary>
        /// Initializes a new instance of the <see cref="RolesController"/> class.
        /// </summary>
        public RolesController(IRolesService service, IRoleScreensService roleScreensService)
        {
            _roleScreensService = roleScreensService;
            _service = service;
        }

        /// <summary>
        /// Gets the list of roles, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of RoleModel.</returns>
        [HttpGet]
        public ActionResult<IEnumerable<RolePaginationModel>> GetAll([FromQuery] QueryStringParams? queryStringParams)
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
        /// Get all active roles.
        /// </summary>
        /// <returns>A list of roles model.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetActive()
        {
            var list = await _service.GetActive();
            return Ok(new { Items = list });
        }

        /// <summary>
        /// Gets the role by its id.
        /// </summary>
        /// <param name="id">The id of the required role.</param>
        /// <returns>A role model.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<RoleEntity>> GetRole(int id)
        {
            var role = await _service.GetRole(id);

            if (role == null)
            {
                return NotFound();
            }

            return Ok(role);
        }

        /// <summary>
        /// Updates the role.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="roleModel"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public IActionResult PutRole(int id, RoleModel roleModel)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || roleModel == null || id != roleModel.Id)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            //Updatting role model and allowed application ids.
            var role = _service.PutRole(id, roleModel);

            //Updating in role screen mapping table.
            _roleScreensService.BulkInsert(id, roleModel.Privileges, roleModel.AllowedApplicationIds);

            return Ok(role);
        }

        /// <summary>
        /// Creates the role.
        /// </summary>
        /// <param name="roleModel">The roleModel object.</param>
        /// <returns>An object of role model with newly created id.</returns>
        [HttpPost]
        public ActionResult<RoleEntity> PostRole(RoleBaseModel roleModel)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || roleModel == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            //Adding role model and allowed application ids.
            var role = _service.PostRole(roleModel);

            //Adding in role screen mapping table.
            _roleScreensService.BulkInsert(role.Id, roleModel.Privileges, roleModel.AllowedApplicationIds);

            return Ok(role);
        }

        /// <summary>
        /// Deletes the role.
        /// </summary>
        /// <param name="id">The id of the role that needs to be deleted.</param>
        /// <returns>A success or failure message.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var result = await _service.DeleteRole(id);
            if (result.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else if (result.ToString().Equals(MsgKeys.DeletedSuccessfully))
                return Ok(MsgKeys.DeletedSuccessfully);
            else
                return BadRequest(MsgKeys.ChildEntityExists);
        }

        /// <summary>
        /// Delete multiple roles by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the roles.</param>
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
        /// Delete all roles with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params containing filter expression.</param>
        /// <returns>A delete response containing list of ids of roles deleted.</returns>
        [HttpDelete]
        public async Task<IActionResult> DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var result = await _service.DeleteAll(queryStringParams);
            if (result is null)
                return BadRequest(MsgKeys.ChildEntityExists);
            return Ok(result, MsgKeys.DeletedSuccessfully);
        }
    }
}
