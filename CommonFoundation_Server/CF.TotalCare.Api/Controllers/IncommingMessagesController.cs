using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.AllMessages;
using Microsoft.AspNetCore.Mvc;
using System;

namespace CF.TotalCare.Api.Controllers
{

    [Route("api/v1/[controller]")]
    [ApiController]
    public class IncommingMessagesController : PilotBaseController
    {
        private readonly IInCommingMessagesService _service;

        public IncommingMessagesController(IInCommingMessagesService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get All Incoming Messages
        /// </summary>
        /// <param name="queryStringParams"></param>
        /// <returns>Incoming Messages</returns>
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
        /// Add comment
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("comments")]
        public IActionResult Post([FromBody] MessageCommentAddModel model)
        {
            try
            {
                var result = _service.PostComments(model);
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
        /// Get comment with particular incommingMessage id
        /// </summary>
        /// <param name="incommingMessageId"></param>
        /// <returns>List of comments</returns>
        [HttpGet("comments/{incommingMessageId}")]
        public IActionResult Get(long incommingMessageId)
        {
            var list = _service.GetComments(incommingMessageId);

            if (list == null) return NotFound();

            return Ok(new { items = list });
        }
    }
}
