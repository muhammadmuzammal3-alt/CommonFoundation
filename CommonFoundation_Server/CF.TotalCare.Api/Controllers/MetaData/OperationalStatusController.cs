using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.Impl;
using CF.Shared.Mvc.Controllers;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers.v1
{
    /// <summary>
    /// The OperationalStatusController.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class OperationalStatusController : PilotBaseController
    {
        private readonly ICustomRepository<OperationalStatusEntity> _repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkingSchedulesController"/> class.
        /// </summary>
        public OperationalStatusController(TotalCareContext context)
        {
            _repository = new CustomRepository<OperationalStatusEntity>(context);
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetActive()
        {
            var result = await _repository.Query().ToListAsync();
            if (!result.Any())
                return NotFound();
            return Ok(new { Items = result });
        }
    }
}
