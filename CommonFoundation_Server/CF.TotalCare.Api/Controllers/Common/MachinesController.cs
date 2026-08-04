using CF.Shared.Mvc.Controllers;
using CF.Shared.Services.Machines;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers.v1
{
    /// <summary>
    /// The Machines Controller.
    /// </summary>

    [Route("api/v1/[controller]")]
    [ApiController]
    public class MachinesController : PilotBaseController
    {
        private readonly IMachinesService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachinesController"/> class.
        /// </summary>
        public MachinesController(IMachinesService service) => _service = service;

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

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var model = await _service.GetById(id);
            if (model == null) return NotFound();
            return Ok(model);
        }
    }
}
