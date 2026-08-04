using CF.Shared.Mvc.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Reflection;

namespace CF.Shared.Mvc.Controllers
{
    /// <summary>
    /// The service info controller.
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ServiceInfoController : ControllerBase
    {
        static readonly Assembly _entryAssembly = Assembly.GetEntryAssembly();
        static readonly string _version = FileVersionInfo.GetVersionInfo(_entryAssembly.Location).FileVersion;
        private readonly ServiceInformation _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceInfoController"/> class.
        /// </summary>
        /// <param name="options">The options.</param>
        public ServiceInfoController(IOptions<ServiceInformation> options)
        {
            _options = options.Value;
            _options.Version = _version;
        }

        /// <summary>
        /// Gets the info.
        /// </summary>
        /// <returns>An IActionResult.</returns>
        [HttpGet]
        public IActionResult GetInfo()
        {
            return Ok(_options);
        }
    }
}
