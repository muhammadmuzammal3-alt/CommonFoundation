using CF.Shared.Mvc.Controllers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.ServiceAvailability;
using Microsoft.AspNetCore.Mvc;
using System;

namespace CF.TotalCare.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ServiceAvailabilityController : PilotBaseController
    {
        private readonly IServiceAvailabilityService _service;

        /// <summary>
        /// Instantiate Services And Rules service.
        /// </summary>
        /// <param name="servicesService"></param>
        public ServiceAvailabilityController(IServiceAvailabilityService service)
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

        /// <summary>
        /// Gets the list of Services, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of ServicesModel.</returns>
        [HttpPost("ServiceUptimePerDay/{id}")]
        public IActionResult GetServiceById(ServicePointUptimeRequestBaseModel model, int id)
        {
            try
            {
                var result = _service.GetServiceById(model, id);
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

        /// <summary>
        /// Gets the list of Services, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of ServicesModel.</returns>
        [HttpPost("ServicePointServiceUptimePerDay/{id}")]
        public IActionResult GetServicePointById(ServicePointUptimeRequestBaseModel model, int id)
        {
            try
            {
                var result = _service.GetServicePointById(model, id);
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
