using CF.Monitoring.Api.Runner;
using Microsoft.AspNetCore.Mvc;

namespace CF.Monitoring.Api.Controllers.api.v1
{
    /// <summary>
    /// The status controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class StatusController : ControllerBase
    {
        private readonly MonitorRunner _runner;

        /// <summary>
        /// Initializes a new instance of the <see cref="StatusController"/> class.
        /// </summary>
        /// <param name="runner">The runner.</param>
        public StatusController(MonitorRunner runner)
        {
            _runner = runner;
        }

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <returns>An IActionResult.</returns>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_runner.ServicesStatus);
        }
    }
}
