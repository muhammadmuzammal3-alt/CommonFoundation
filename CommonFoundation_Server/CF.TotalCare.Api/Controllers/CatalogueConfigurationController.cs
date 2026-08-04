using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.CatalogueConfiguration;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Controllers
{
    /// <summary>
    /// This class contains all endpoints related to messages catalogue table.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CatalogueConfigurationController : PilotBaseController
    {

        private readonly ICatalogueConfigurationService _service;

        /// <summary>
        /// Constructor to instanciate catalogue configuration service.
        /// </summary>
        /// <param name="service"></param>
        public CatalogueConfigurationController(ICatalogueConfigurationService service)
        {
            _service = service;
        }

        /// <summary>
        /// Endpoint to add Catalogue configuration with the given model. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>added model or bad request if model is invalid</returns>
        [HttpPost]
        public ActionResult<CatalogueConfigurationAddModel> Post([FromBody] CatalogueConfigurationAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = _service.Post(model);
            return Ok(result);
        }

        /// <summary>
        /// Endpoint to update Catalogue configuration with the given model and Id of that model. 
        /// </summary>
        /// <param name="id, model"></param>
        /// <returns>updated model or bad request if model or Id is invalid</returns>
        [HttpPut("{id}")]
        public ActionResult<CatalogueConfigurationUpdateModel> Put(int id, CatalogueConfigurationUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }
            var updated = _service.Put(model);
            return Ok(updated);
        }

        /// <summary>
        /// Endpoint to delete Catalogue configuration record with the given Id. 
        /// </summary>
        /// <param name="id"></param>
        /// <returns>success message or not found</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteById(long id)
        {
            var result = await _service.DeleteById(id);
            if (result.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else 
                return Ok(MsgKeys.DeletedSuccessfully);
        }

        /// <summary>
        /// Endpoint to delete all Catalogue configuration records, on the basis of filter expression in query string parameters. 
        /// </summary>
        /// <param name="queryStringParams"></param>
        /// <returns>success message or bad request if child exist</returns>
        [HttpDelete]
        public  IActionResult DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var result = _service.DeleteAll(queryStringParams.FilterExpression);
            if (result is null)
                return BadRequest(MsgKeys.ChildEntityExists);
            return Ok(result, MsgKeys.DeletedSuccessfully);
        }

        /// <summary>
        /// Endpoint to delete bulk of Catalogue configuration records. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>success message or invalid inputs</returns>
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

        /// <summary>
        /// Gets the list of Catalogue Configuration, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of CatalogueConfigurationModel.</returns>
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
        /// Gets the list of Catalogue Configuration.
        /// </summary>
        /// <returns>A list of active Catalogue Configuration.</returns>
        [HttpGet("all")]
        public IActionResult GetActive()
        {
            try
            {
                var result = _service.GetActive();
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
