using CF.Auth.Api.Services;
using CF.Shared.Models;
using CF.Shared.Models.Privileges;
using CF.Shared.Mvc.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Controllers.v1
{
    /// <summary>
    /// The UserReports Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UserReportsController : PilotBaseController
    {
        private readonly ILogger<UserReportsController> _logger;
        private readonly IPrivilegesService _privilegesService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserReportsController"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="privilegesService">The privileges service.</param>
        public UserReportsController(
            ILogger<UserReportsController> logger,
            IPrivilegesService privilegesService)
        {
            _logger = logger;
            _privilegesService = privilegesService;
        }

        /// <summary>
        /// Gets the entity list.
        /// </summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>list of admin reports Model.</returns>
        [HttpGet("{userId}")]
        public async Task<ActionResult<Response>> Get(int userId)
        {
            try
            {
                var reportsList = await _privilegesService.GetUserPrivilegesReports(userId);
                return Ok((new { Items = reportsList }));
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

    }
}
