using Microsoft.AspNetCore.Mvc;

namespace CF.Shared.Mvc.Controllers.v1
{
    /// <summary>
    /// The monitoring controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class MonitoringController : ControllerBase
    {
        /// <summary>
        /// Pings endpoint.
        /// </summary>
        /// <returns>An IActionResult.</returns>
        [HttpGet(nameof(Ping))]
        public IActionResult Ping()
        {
            return NoContent();
        }

        /// <summary>
        /// Throw exception
        /// </summary>
        /// <returns></returns>
        /// <exception cref="System.Exception"></exception>
        [HttpGet(nameof(Throw))]
        public IActionResult Throw()
        {
            throw new System.Exception("This is a test exception");
        }
    }
}
