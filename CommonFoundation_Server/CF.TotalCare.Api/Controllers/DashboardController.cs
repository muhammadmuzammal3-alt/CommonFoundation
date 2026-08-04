using CF.Shared.Models.Models.Base;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.TotalCareDashboard;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers
{
    /// <summary>
    /// The dashboard controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class DashboardController : PilotBaseController
    {
        private readonly ITotalCareDashboardService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardController"/> class.
        /// </summary>
        /// <param name="service">The service.</param>
        public DashboardController(ITotalCareDashboardService service) => _service = service;

        /// <summary>
        /// Gets the all.
        /// </summary>
        /// <returns>An IActionResult.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(new { Items = await _service.GetAll() });

        /// <summary>
        /// Gets the service point detailed information.
        /// </summary>
        /// <param name="servicePointId">The service point id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("{servicePointId}")]
        public async Task<IActionResult> GetSPInfo(int servicePointId) => Ok(await _service.GetSPInfo(servicePointId));

        /// <summary>
        /// Gets the service point detailed information.
        /// </summary>
        /// <param name="servicePointId">The service point id.</param>
        /// <returns>A Task.</returns>
        [HttpGet("console/{consoleId}")]
        public async Task<IActionResult> GetById(int consoleId)
        {
            var model = await _service.GetById(consoleId);
            if (model == null) return NotFound();
            return Ok(model);
        }

        /// <summary>
        /// Puts the preference.
        /// </summary>
        /// <param name="consoleId">The console id.</param>
        /// <param name="viewTypeId">The view type id.</param>
        /// <returns>An IActionResult.</returns>
        [HttpPut("Preference/{consoleId}/{viewTypeId}")]
        public async Task<IActionResult> PutPreference(long consoleId, long viewTypeId)
        {
            await _service.PutPreference(consoleId, viewTypeId);

            return Ok(MsgKeys.UpdatedSuccessfully);
        }

        /// <summary>
        /// Posts the ordering.
        /// </summary>
        /// <param name="consoleIds">The console ids.</param>
        /// <returns>An IActionResult.</returns>
        [HttpPost("Order")]
        public IActionResult PostOrdering(SequenceModel model)
        {
            try
            {
                var result = _service.PostOrdering(model.Ids);

                if (result == MsgKeys.InvalidInputParameters)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception e)
            {
                // Show Error message
                return BadRequest(new
                {
                    Errors = e,
                    e.Message
                });
            }
        }
    }
}
