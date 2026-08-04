using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.TotalCare.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.DowntimeMessageCategory
{
    public interface IDowntimeMessageCategoryService
    {
        string DuplicateDowntimeCategoryTree(long oldDowntimeCategoryListId, long newDowntimeCategoryListId);

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        /// <returns>An null if input parameters are not valid.</returns>
        DowntimeMessageCategoryUpdateModel PostListSetup(DowntimeMessageCategoryAddModel model);

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        /// <returns>An null if input parameters are not valid.</returns>
        GenericResponse<List<TreeModel>> PostCategorySetup(DowntimeCategorySetupAddModel model);

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        /// <returns>An null if input parameters are not valid.</returns>
        Task<string> PostMessageSetup(DowntimeGlobalMessagesModel model);

        /// <summary>
        /// Update Parent of a global category.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>Generic response which contains updated global category.</returns>
        GenericResponse<List<TreeModel>> ChangeParent(DowntimeCategorySetupUpdateModel model);

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null if input parameters are invalid.</returns>
        Task<DowntimeMessageCategoryUpdateModel> PutListSetup(int id, DowntimeMessageCategoryUpdateModel model);

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null if input parameters are invalid.</returns>
        GenericResponse<List<TreeModel>> PutCategorySetup(int id, DowntimeCategorySetupUpdateModel model);

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null if input parameters are invalid.</returns>
        string PutMessageSetup( DowntimeCategoryGlobalMessagesModel model);

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A DowntimeMessageModel Model.</returns>
        List<TreeModel> Get(int id);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        List<DowntimeCategoryListModel> GetShortDescription();

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        PagedResult<DowntimeMessageCategoryModel> GetAll([FromQuery] QueryStringParams? queryStringParams);

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An list of all active DowntimeMessageModel.</returns>
        List<DowntimeMessageCategoryUpdateModel> GetActive();

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An list of all active DowntimeMessageModel.</returns>
        GenericResponse<List<TreeModel>> GetCategorySetupTree(long id);

        /// <summary>
        /// Gets the active leaves of the tree.
        /// </summary>
        /// <returns>A list of global categories.</returns>
        GenericResponse<List<TreeModel>> GetLeaves(long id);

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        string Delete(int id);

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        string DeleteMessageSetup(int id);

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        public DeleteResponse BulkDelete(BulkDeleteModel model);

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        DeleteResponse DeleteAll([FromQuery] QueryStringParams? queryStringParams);

        /// <summary>
        /// Move the record of global category One record UP by decrementing sequence Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        GenericResponse<List<TreeModel>> MoveUp(long id, DowntimeCategoryMoveAndDeleteModel model);

        /// <summary>
        /// Move the record of global category One record DOWN by Incrementing sequence Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        GenericResponse<List<TreeModel>> MoveDown(long id, DowntimeCategoryMoveAndDeleteModel model);

        /// <summary>
        /// Delete golabal category with the given Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        GenericResponse<List<TreeModel>> Delete(long id, DowntimeCategoryMoveAndDeleteModel model);

        /// <summary>
        /// GetGlobalMessages
        /// </summary>
        /// <returns></returns>
        List<MessageAndCodeWithGlobalCategoryModel> GetGlobalMessages();
    }
}
