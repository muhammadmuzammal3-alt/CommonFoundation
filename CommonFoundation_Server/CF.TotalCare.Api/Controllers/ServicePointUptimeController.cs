using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.ServicePointUptime;
using Microsoft.AspNetCore.Mvc;
using System;

namespace CF.TotalCare.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ServicePointUptimeController : PilotBaseController
    {
        private readonly IServicePointUptimeService _service;

        /// <summary>
        /// Instantiate Services And Rules service.
        /// </summary>
        /// <param name="servicesService"></param>
        public ServicePointUptimeController(IServicePointUptimeService service)
        {
            _service = service;
        }

        /// <summary>
        /// Gets the list of Services, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of ServicesModel.</returns>
        [HttpPost]
        public IActionResult GetAll(ServicePointUptimeRequestModel model)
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
        [HttpPost("UptimePerDay/{id}")]
        public IActionResult GetById(ServicePointUptimeRequestBaseModel model, int id)
        {
            try
            {
                var result = _service.GetById(model, id);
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
        [HttpPost("Messages/{id}")]
        public IActionResult GetMessagesById(ServicePointUptimeRequestBaseModel model, int id)
        {
            try
            {
                var result = _service.GetMessagesById(model, id);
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
