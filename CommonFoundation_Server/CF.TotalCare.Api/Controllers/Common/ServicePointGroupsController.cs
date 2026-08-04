using CF.Shared.Mvc.Controllers;
using CF.Shared.Services.ServicePointGroups;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers.v1
{
    /// <summary>
    /// The service point groups controller.
    /// </summary>
    [Route("api/v1/[Controller]")]
    [ApiController]
    public class ServicePointGroupsController : PilotBaseController
    {
        private readonly IServicePointGroupsService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServicePointGroupsController"/> class.
        /// </summary>
        public ServicePointGroupsController(IServicePointGroupsService service) => _service = service;

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetActive()
        {
            var items = await _service.GetAllActive();
            return Ok(new { Items = items });
        }
    }
}
