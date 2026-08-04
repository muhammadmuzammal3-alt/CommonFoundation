using CF.Shared.Mvc.Controllers;
using CF.Shared.Services.HolidayProfiles;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers.v1
{
    /// <summary>
    /// The Holiday Profiles Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class HolidayProfilesController : PilotBaseController
    {
        private readonly IHolidayProfilesService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="HolidayProfilesController"/> class.
        /// </summary>
        /// <param name="service">Holiday profiles service</param>
        public HolidayProfilesController(IHolidayProfilesService service)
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
    }
}
