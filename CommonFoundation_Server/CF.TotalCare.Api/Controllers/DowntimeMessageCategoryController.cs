using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.DowntimeMessageCategory;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class DowntimeMessageCategoryController : PilotBaseController
    {
        private readonly IDowntimeMessageCategoryService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="DowntimeMessageCategoryController"/> class.
        /// </summary>
        public DowntimeMessageCategoryController(IDowntimeMessageCategoryService service) => _service = service;

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="DowntimeMessageModel"></param>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpPut("ListSetup/{id}")]
        public async Task<ActionResult<Response>> PutListSetup(DowntimeMessageCategoryUpdateModel model, int id)
        {
            // Checking if the passed DTO is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
                return BadRequest(MsgKeys.InvalidInputParameters);

            var result = new DowntimeMessageCategoryUpdateModel();
            try
            {
                result = await _service.PutListSetup(id, model);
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
            return Ok(result);
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("all")]
        public IActionResult GetActive()
        {
            var result =  _service.GetActive();
            return Ok(new { Items = result });
        }

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        [HttpPost("DowntimeCategoryList/BulkDelete")]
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
        [HttpDelete("DowntimeCategoryList/DeleteAll")]
        public IActionResult DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var result = _service.DeleteAll(queryStringParams);
            if (result == null)
                return BadRequest(MsgKeys.ChildEntityExists);

            return Ok(result);
        }

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete("DowntimeCategoryList/{id}")]
        public IActionResult Delete(int id)
        {
            var response = _service.Delete(id).ToString();

            if (response.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else if (response.Equals(MsgKeys.ChildEntityExists))
                return BadRequest(MsgKeys.ChildEntityExists);
            else

                return Ok(MsgKeys.DeletedSuccessfully);
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpGet("CategoryTreeWithMessages/{id}")]
        public IActionResult Get(int id)
        {
            var result = _service.Get(id);
            if (result is null) return NotFound();

            return Ok(new { Items = result });
        }

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        public ActionResult<Response> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            try
            {
                var response = _service.GetAll(queryStringParams);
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
        /// Updates the entity.
        /// </summary>
        /// <param name="DowntimeCategorySetupModel"></param>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpPut("MessageSetupUpdate")]
        public IActionResult PutMessageSetup(DowntimeCategoryGlobalMessagesModel model)
        {
            // Checking if the passed DTO is valid
            if (!ModelState.IsValid || model == null )
                return BadRequest(MsgKeys.InvalidInputParameters);

            try
            {
                var result = _service.PutMessageSetup(model);


                return Ok(result);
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
        }

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        [HttpDelete("MessageSetup/{id}")]
        public IActionResult DeleteMessageSetup(int id)
        {
            var response = _service.DeleteMessageSetup(id).ToString();

            if (response.Equals(MsgKeys.ObjectNotExists))
                return NotFound();
            else if (response.Equals(MsgKeys.ChildEntityExists))
                return BadRequest(MsgKeys.ChildEntityExists);
            else

                return Ok(MsgKeys.DeletedSuccessfully);
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="DowntimeCategoryGlobalMessagesModel"></param>
        /// <returns>An ActionResult.</returns>
        [HttpPost("MessageSetup")]
        public async Task<IActionResult> PostMessageSetup(DowntimeGlobalMessagesModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = await _service.PostMessageSetup(model);
            if (result is null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            return Ok(new { Items = result });
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("MessageSetup/GlobalMessages")]
        public IActionResult GetGlobalMessages()
        {
            var result = _service.GetGlobalMessages();
            return Ok(new { Items = result });
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("MessageCategory/ShortDescriptions")]
        public IActionResult GetShortDescriptionList()
        {
            var result = _service.GetShortDescription();
            return Ok(new { Items = result });
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        /// <param name="id">DowntimeMessageCategoryId.</param>
        [HttpGet]
        [Route("CategorySetupTree/{id}")]
        public IActionResult GetCategorySetupTree(long id) => Ok(_service.GetCategorySetupTree(id));
        

        /// <summary>
        /// Gets the active leaves of the tree.
        /// </summary>
        /// <returns>A list of global categories.</returns>
        [HttpGet("CategorySetupTree/active/{id}")]
        public IActionResult GetLeaves(long id) => Ok(_service.GetLeaves(id));

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="DowntimeCategorySetupModel"></param>
        /// <returns>An ActionResult.</returns>
        [HttpPost("CategorySetup")]
        public ActionResult<DowntimeCategorySetupModel> PostCategorySetup(DowntimeCategorySetupAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = _service.PostCategorySetup(model);
            if (result is null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            if (result.HasNoError) return Ok(result);

            return BadRequest(result.Key);
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="DowntimeMessageCategoryModel"></param>
        /// <returns>An ActionResult.</returns>
        [HttpPost("ListSetup")]
        public ActionResult<DowntimeMessageCategoryUpdateModel> PostListSetup(DowntimeMessageCategoryAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = _service.PostListSetup(model);
            if (result is null)
                return BadRequest(MsgKeys.InvalidInputParameters);

            return Ok(result);
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="DowntimeCategorySetupModel"></param>
        /// <returns>An ActionResult.</returns>
        [HttpPost("DuplicateListCategorySetup/{oldDowntimeCategoryListId}")]
        public ActionResult<DowntimeCategorySetupModel> DuplicateCategorySetup(DowntimeMessageCategoryAddModel model,
                                                                               long oldDowntimeCategoryListId)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = _service.PostListSetup(model);

            _service.DuplicateDowntimeCategoryTree(oldDowntimeCategoryListId, result.Id);

            if (result is null)
                return BadRequest(MsgKeys.InvalidInputParameters);


            return Ok(result);
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="DowntimeCategorySetupModel"></param>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        [HttpPut("CategorySetup/{id}")]
        public IActionResult PutCategorySetup(DowntimeCategorySetupUpdateModel model, int id)
        {
            // Checking if the passed DTO is valid
            if (!ModelState.IsValid || model == null || id != model.Id)
                return BadRequest(MsgKeys.InvalidInputParameters);

            var result = new GenericResponse<List<TreeModel>>();
            try
            {
                result = _service.PutCategorySetup(id, model);

                if (result.HasNoError) return Ok(result);

                return BadRequest(result.Key);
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
        }

        /// <summary>
        /// Update Parent of a global category.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>Generic response which contains updated global category.</returns>
        [HttpPut("CategorySetup/ChangeParent/{modelid}")]
        public IActionResult ChangeParent(int modelid, DowntimeCategorySetupUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || modelid != model.Id || modelid == model.ParentId)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = _service.ChangeParent(model);

            if (result.HasNoError) return Ok(result);

            return BadRequest(result.Key);
        }

        /// <summary>
        /// Delete Global category with the given Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        [HttpPost("CategorySetup/delete/{id}")]
        public IActionResult Delete(long id, DowntimeCategoryMoveAndDeleteModel model) => Ok(_service.Delete(id, model));

        /// <summary>
        /// Move the record of global category One record UP by decrementing sequence Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        [HttpPost("CategorySetup/" + nameof(MoveUp) + "/{id}")]
        public IActionResult MoveUp(long id, DowntimeCategoryMoveAndDeleteModel model) => Ok(_service.MoveUp(id, model));

        /// <summary>
        /// Move the record of global category One record DOWN by Incrementing sequence Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        [HttpPost("CategorySetup/" + nameof(MoveDown) + "/{id}")]
        public IActionResult MoveDown(long id, DowntimeCategoryMoveAndDeleteModel model) => Ok(_service.MoveDown(id, model));
    }
}
