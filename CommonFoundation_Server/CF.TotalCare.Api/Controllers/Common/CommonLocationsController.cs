using CF.Shared.Mvc.Controllers;
using CF.Shared.Services.CommonLocations;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers.v1
{
    /// <summary>
    /// The Common Locations Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CommonLocationsController : PilotBaseController
    {
        private readonly ICommonLocationsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonLocationsController"/> class.
        /// </summary>
        public CommonLocationsController(ICommonLocationsService service) => _service = service;

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetActive()
        {
            var result = await _service.GetActive();
            return Ok(result);
        }
    }
}
