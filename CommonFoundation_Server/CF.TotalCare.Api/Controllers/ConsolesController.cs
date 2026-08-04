using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.Console;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers
{
    /// <summary>
    /// This class contains all endpoints of Consoles.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ConsolesController : PilotBaseController
    {

        private readonly IConsolesService _service;

        public ConsolesController(IConsolesService service)
        {
            _service = service;
        }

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

        [HttpGet("{id}")]
        public  IActionResult Get(int id)
        {
            var model = _service.GetById(id);

            if (model == null) return NotFound();

            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ConsoleAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            var result = await _service.Create(model);

            if (result == null) return BadRequest(MsgKeys.InvalidInputParameters);


            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, ConsoleUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                model = await _service.Update(model);
            }
            catch (Exception ex)
            {
                // Show Error message
                return BadRequest(new
                {
                    Errors = ex,
                    ex.Message
                });
            }

            return Ok(model);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteById(long id)
        {
            var result = await _service.DeleteById(id);

            if (result.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else if (result.Equals(MsgKeys.InvalidInputParameters))
                return BadRequest();
            else
                return Ok(MsgKeys.DeletedSuccessfully);
        }

        [HttpDelete]
        public IActionResult DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var result = _service.DeleteAll(queryStringParams.FilterExpression);

            if (result is null)
                return BadRequest(MsgKeys.ChildEntityExists);

            return Ok(result, MsgKeys.DeletedSuccessfully);
        }

        [HttpPost("BulkDelete")]
        public async Task<IActionResult> BulkDelete(CustomBulkDeleteModel model)
        {
            if (!ModelState.IsValid || model == null || !model.HasData())
                return BadRequest(MsgKeys.InvalidInputParameters);

            var result = await _service.BulkDelete(model);

            if (result != null)
                return Ok(result, MsgKeys.DeletedSuccessfully);

            return BadRequest(MsgKeys.InvalidInputParameters);
        }
    }
}
