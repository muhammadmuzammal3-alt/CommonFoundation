using CF.CommonFoundation.Api.Services.Organization;
using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Controllers.v1
{
    /// <summary>
    /// The Locations Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class LocationsController : PilotBaseController
    {
        private readonly ILocationsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="LocationsController"/> class.
        /// </summary>
        /// <param name="service">Location Service</param>
        public LocationsController(ILocationsService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all active.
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
        /// Gets the locations of selected organization with filter query.
        /// </summary>
        /// <param name="organizationId">The organization id.</param>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("{organizationId}")]
        public IActionResult GetLocations(int organizationId, [FromQuery] QueryStringParams? queryStringParams)
        {
            var response = _service.GetLocations(organizationId, queryStringParams);
            if (!response.Any()) return NotFound();
            return Ok(new { Items = response });
        }
    }
}
