using CF.Communication.Api.Services.Email;
using CF.Communication.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Communication.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Send([FromServices] IMailMsgSender mailSender, [FromServices] IConfiguration configuration)
        {
            var mailMessage = new MailMessageModel(string.Empty)
            {
                To = new List<string> { configuration["TestEmailAddress"] },
                Subject = "Server Time is: " + DateTime.Now.ToShortTimeString(),
                Body = "Current Date & Time on server is: " + DateTime.Now.ToString(),
            };

            try
            {
                await mailSender.SendEmailAsync(mailMessage);

                return Ok("Email sent Successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
