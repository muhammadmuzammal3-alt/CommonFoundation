using CF.Auth.Api.Services;
using CF.Auth.Api.Services.UserDetail;
using CF.Shared.Mvc.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using CF.Auth.Api.Models;

namespace CF.Auth.Api.Controllers.v1
{
    /// <summary>
    /// The authentication controller.
    /// This controller is responsible for getting User details.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UserDetailController : PilotBaseController
    {
        private readonly IUserDetailService _service;
        private readonly PasswordAuthentication _options;

        /// <summary>
        /// Constructs user details service
        /// </summary>
        /// <param name="service"></param>
        /// <param name="options"></param>
        public UserDetailController(IUserDetailService service, IOptions<PasswordAuthentication> options)
        {
            _service = service;
            _options = options.Value;

        }

        /// <summary>
        /// GetUserDetail
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetUserDetail()
        {
            var response = await _service.GetUserDetailAsync();

            return Ok(new { Items = response });
        }

        /// <summary>
        /// GetTranslations
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        [Route("Translations")]
        public async Task<IActionResult> GetTranslations()
        {
            var response = await _service.GetTranslationsAsync();

            return Ok(new { Items = response});
        }
    }
}
