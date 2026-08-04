using CF.Shared.Mvc.Controllers;
using CF.Shared.Services.WorkingSchedules;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers.v1
{
    /// <summary>
    /// The Working Schedules Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class WorkingSchedulesController : PilotBaseController
    {
        private readonly IWorkingSchedulesService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkingSchedulesController"/> class.
        /// </summary>
        /// <param name="service">The Working Schedule Service</param>
        public WorkingSchedulesController(IWorkingSchedulesService service)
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
            if (!result.Any())
                return NotFound();
            return Ok(new { Items = result });
        }
    }
}
