using CF.ReportsManager.Api.Models;
using CF.ReportsManager.Api.Services.Reports;
using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CF.ReportsManager.Api.Controllers.v1.Common
{
    /// <summary>
    /// The Admin Reports Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AdminReportsController : PilotBaseController
    {
        private readonly IReportService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminReportsController"/> class.
        /// </summary>
        public AdminReportsController(IReportService service) => _service = service;

        /// <summary>
        /// Gets the data sources list.
        /// </summary>
        /// <returns>A Task.</returns>
        [HttpGet]
        [Route("allDataSources")]
        public ActionResult<Response> GetAllDataSources()
        {
            var model = _service.GetDataSources();
            if (model is null) return NotFound();

            return Ok(new { Items = model });
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="reportsModel"></param>
        /// <param name="file"></param>
        /// <returns>An ActionResult.</returns>
        [HttpPost]
        public ActionResult<ReportsModel> Post([FromForm] string reportsModel, IFormFile file)
        {

            var model = Newtonsoft.Json.JsonConvert.DeserializeObject<ReportsModel>(reportsModel);

            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = _service.Post(model, file);
            if (result is null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            return Ok(result);
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="reportsModel"></param>
        /// <param name="id">The id of the entity.</param>
        /// <param name="file"></param>
        /// <returns>A Task.</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<Response>> Put([FromForm] string reportsModel, int id, IFormFile file)
        {
            var model = Newtonsoft.Json.JsonConvert.DeserializeObject<ReportsModel>(reportsModel);

            // Checking if the passed DTO is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                model = await _service.Put(id, model, file);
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

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Response>> Get(int id)
        {
            ReportsModel model = await _service.Get(id);
            if (model is null) return NotFound();

            return Ok(model);
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpGet("DownloadReport/{id}")]
        public async Task<FileContentResult> DownloadReport(int id)
        {
            var result= await _service.DownloadReport(this,id);
            return result;
        }

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        public async Task<ActionResult<Response>> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                var response = await _service.GetAll(queryStringParams);
                return Ok(response);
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
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("reportTypes")]
        public async Task<IActionResult> GetReportTypes()
        {
            var result = await _service.GetReportTypes();
            return Ok(new { Items = result });
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetActive()
        {
            var result = await _service.GetActive();
            return Ok(new { Items = result });
        }

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var response =  _service.Delete(id).ToString();

            if (response.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else if (response.Equals(MsgKeys.ChildEntityExists))
                return BadRequest(MsgKeys.ChildEntityExists);
            else

                return Ok(MsgKeys.DeletedSuccessfully);
        }

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        [HttpPost("BulkDelete")]
        public IActionResult BulkDelete(BulkDeleteModel model)
        {
            if (!ModelState.IsValid || model == null || !model.HasData())
                return BadRequest(MsgKeys.InvalidInputParameters);

            var response = _service.BulkDelete(model);
            if (response == null)
                return BadRequest(MsgKeys.ChildEntityExists);

            return Ok(response);
        }

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete]
        public IActionResult DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var result = _service.DeleteAll(queryStringParams);
            if (result == null)
                return BadRequest(MsgKeys.ChildEntityExists);

            return Ok(result);
        }
    }
}
