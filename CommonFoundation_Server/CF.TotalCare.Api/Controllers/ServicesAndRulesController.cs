using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.ServicesAndRules;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ServicesAndRulesController : PilotBaseController
    {
        private readonly IServicesAndRulesService _servicesService;

        /// <summary>
        /// Instantiate Services And Rules service.
        /// </summary>
        /// <param name="servicesService"></param>
        public ServicesAndRulesController(IServicesAndRulesService servicesService)
        {
            _servicesService = servicesService;
        }

        /// <summary>
        /// Gets the list of Services, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of ServicesModel.</returns>
        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                var result = _servicesService.GetAll(queryStringParams);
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
        /// Endpoint to get all active Services records, on the basis of filter expression in query string parameters. 
        /// </summary>
        /// <param name="queryStringParams"></param>
        /// <returns>A list of all active Services</returns>
        [HttpGet("all")]
        public IActionResult GetActive([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                var result = _servicesService.GetActive(queryStringParams.FilterExpression);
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

        /// <summary>
        /// Endpoint to get all active Services records, on the basis of filter expression in query string parameters. 
        /// </summary>
        /// <param name="queryStringParams"></param>
        /// <returns>A list of all active Services</returns>
        [HttpGet("allServices")]
        public IActionResult GetServices()
        {
            try
            {
                var result = _servicesService.GetServices();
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

        /// <summary>
        /// Add Service with the model.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Service add model that just added.</returns>
        [HttpPost]
        public IActionResult Post([FromBody] ServicesAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }
            var result = _servicesService.Post(model);
            if (result == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }
            return Ok(result);
        }

        /// <summary>
        /// Update Service with the model.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>Service update model that just updated</returns>
        [HttpPut("{id}")]
        public ActionResult<ServicesUpdateModel> Put(int id, ServicesUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }
            var updated = _servicesService.Put(model);
            return Ok(updated);
        }

        /// <summary>
        /// Get all rules by service Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("Rules/{id}")]
        public IActionResult GetRules(int id)
        {
            var model = _servicesService.GetRulesById(id);

            if (model == null) return NotFound();

            return Ok(new { Items = model });
        }

        /// <summary>
        /// Get SP by service id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("ServicePoints/{id}")]
        public IActionResult GetServicePoints(int id)
        {
            var model = _servicesService.GetServicePointsById(id);

            if (model == null) return NotFound();

            return Ok(new { Items = model });
        }

        /// <summary>
        /// Get Services by SP Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("Services/{id}")]
        public IActionResult GetServics(int id)
        {
            var model = _servicesService.GetServicsBySPId(id);

            if (model == null) return NotFound();

            return Ok(new { Items = model });
        }

        /// <summary>
        /// Get SPG by service id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("ServicePointGroups/{id}")]
        public IActionResult GetServicePointGroups(int id)
        {
            var model = _servicesService.GetServicePointGroupsById(id);

            if (model == null) return NotFound();

            return Ok(new { Items = model });
        }

        /// <summary>
        /// Delete Service by Id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>success or not found or bad request</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteById(long id)
        {
            var result = await _servicesService.DeleteById(id);
            if (result.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else if (result.Equals(MsgKeys.InvalidInputParameters))
                return BadRequest();
            else
                return Ok(MsgKeys.DeletedSuccessfully);
        }

        /// <summary>
        ///  Endpoint to delete all Services records, on the basis of filter expression in query string parameters. 
        /// </summary>
        /// <param name="queryStringParams"></param>
        /// <returns>success message or bad request if child exist</returns>
        [HttpDelete]
        public IActionResult DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var result = _servicesService.DeleteAll(queryStringParams.FilterExpression);

            if (result is null)
                return BadRequest(MsgKeys.ChildEntityExists);

            return Ok(result, MsgKeys.DeletedSuccessfully);
        }

        /// <summary>
        /// Endpoint to delete bulk of Services records. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Success message or Invalid inputs</returns>
        [HttpPost("BulkDelete")]
        public async Task<IActionResult> BulkDelete(CustomBulkDeleteModel model)
        {
            if (!ModelState.IsValid || model == null || !model.HasData())
                return BadRequest(MsgKeys.InvalidInputParameters);

            var result = await _servicesService.BulkDelete(model);

            if (result != null)
                return Ok(result, MsgKeys.DeletedSuccessfully);

            return BadRequest(MsgKeys.InvalidInputParameters);
        }

    }
}
