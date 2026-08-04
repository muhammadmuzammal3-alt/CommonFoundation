using CF.Shared.Mvc.Controllers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.ServicePointAvailability;
using Microsoft.AspNetCore.Mvc;
using System;

namespace CF.TotalCare.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ServicePointAvailabilityController : PilotBaseController
    {
        private readonly IServicePointAvailabilityService _service;

        /// <summary>
        /// Instantiate Services And Rules service.
        /// </summary>
        /// <param name="servicesService"></param>
        public ServicePointAvailabilityController(IServicePointAvailabilityService service)
        {
            _service = service;
        }

        /// <summary>
        /// Gets the list of Services, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of ServicesModel.</returns>
        [HttpPost]
        public IActionResult GetAll(ServiceUptimeRequestModel model)
        {
            try
            {
                var result = _service.GetAll(model);
                return Ok(new { Items = result });
            }
            catch (ArgumentException e)
            {
                return BadRequest(new
                {
                    Errors = e,
                    e.Message
                });
            }
        }

    }
}
