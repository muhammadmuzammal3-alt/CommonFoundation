using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.TotalCare.Api.Services.AlertHistory;
using Microsoft.AspNetCore.Mvc;
using System;

namespace CF.TotalCare.Api.Controllers
{
    /// <summary>
    /// This class contains all endpoints of Alerts.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AlertHistoryController : PilotBaseController
    {
        private readonly IAlertHistory _service;

        public AlertHistoryController(IAlertHistory service)
        {
            _service = service;
        }

        /// <summary>
        /// Gets the list of Global messages, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of GlobalMessagesModel.</returns>
        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                var result = _service.GetAll(queryStringParams);
                return Ok(result);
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
        /// Endpoint to get all active Global messages records, on the basis of filter expression in query string parameters. 
        /// </summary>
        /// <returns>A list of all active Global messages</returns>
        [HttpGet("status")]
        public IActionResult GetActive()
        {
            try
            {
                var result = _service.GetStatuses();
                return Ok(new { Items = result });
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
