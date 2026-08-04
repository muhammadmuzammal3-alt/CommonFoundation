using CF.Shared.Mvc.Controllers;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Localizations;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.GlobalCategory;
using Microsoft.AspNetCore.Mvc;

namespace CF.TotalCare.Api.Controllers
{
    /// <summary>
    /// This class contains all global category controllers.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class GlobalCategoryController : PilotBaseController
    {
        private readonly IGlobalCategoryService _service;
        
        /// <summary>
        /// Instanciate global category service.
        /// </summary>
        /// <param name="service"></param>
        public GlobalCategoryController(IGlobalCategoryService service) => _service = service;

        /// <summary>
        /// Get all global categories in tree form.
        /// </summary>
        /// <returns>A tree of global categories.</returns>
        [HttpGet]
        public IActionResult Get() => Ok(_service.Get());

        /// <summary>
        /// Gets the active leaves of the tree.
        /// </summary>
        /// <returns>A list of global categories.</returns>
        [HttpGet("active")]
        public IActionResult GetLeaves() => Ok(_service.GetLeaves());

        /// <summary>
        /// Add a global category.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Generic response which contains added global category.</returns>
        [HttpPost]
        public IActionResult Post([FromBody] GlobalCategoryAddModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = _service.Post(model);

            if (result.HasNoError) return Ok(result);

            return BadRequest(result.Key);
        }

        /// <summary>
        /// Update a global category.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>Generic response which contains updated global category.</returns>
        [HttpPut("{id}")]
        public IActionResult Put(int id, GlobalCategoryUpdateModel model)
        {
            // Checking if the passed Model is valid
            if (!ModelState.IsValid || model == null || id != model.Id || id == model.ParentId)
            {
                return BadRequest(MsgKeys.InvalidInputParameters);
            }

            var result = _service.Put(model);

            if (result.HasNoError) return Ok(result);

            return BadRequest(result.Key);
        }

        /// <summary>
        /// Update Parent of a global category.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>Generic response which contains updated global category.</returns>
        [HttpPut("ChangeParent/{modelid}")]
        public IActionResult ChangeParent(int modelid, GlobalCategoryUpdateModel model)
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
        [HttpPost("delete/{id}")]
        public IActionResult Delete(long id, GlobalCategoryMoveAndDeleteModel model) => Ok(_service.Delete(id, model));


        /// <summary>
        /// Move the record of global category One record UP by decrementing sequence Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        [HttpPost(nameof(MoveUp) + "/{id}")]
        public IActionResult MoveUp(long id, GlobalCategoryMoveAndDeleteModel model) => Ok(_service.MoveUp(id, model));


        /// <summary>
        /// Move the record of global category One record DOWN by Incrementing sequence Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        [HttpPost(nameof(MoveDown) + "/{id}")]
        public IActionResult MoveDown(long id, GlobalCategoryMoveAndDeleteModel model) => Ok(_service.MoveDown(id, model));
    }
}
