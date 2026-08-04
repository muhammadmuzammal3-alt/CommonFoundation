using CF.Shared.Models;
using CF.TotalCare.Api.Models;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Services.GlobalCategory
{
    /// <summary>
    /// Global categories service interface.
    /// </summary>
    public interface IGlobalCategoryService
    {
        /// <summary>
        /// Get all global categories in tree form.
        /// </summary>
        /// <returns>A tree of global categories.</returns>
        GenericResponse<List<TreeModel>> Get();

        /// <summary>
        /// Add a global category.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Generic response which contains added global category.</returns>
        GenericResponse<List<TreeModel>> Post(GlobalCategoryAddModel model);

        /// <summary>
        /// Update a global category.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>Generic response which contains updated global category.</returns>
        GenericResponse<List<TreeModel>> Put(GlobalCategoryUpdateModel model);

        /// <summary>
        /// Update Parent of a global category.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>Generic response which contains updated global category.</returns>
        GenericResponse<List<TreeModel>> ChangeParent(GlobalCategoryUpdateModel model);

        /// <summary>
        /// Delete golabal category with the given Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        GenericResponse<List<TreeModel>> Delete(long id, GlobalCategoryMoveAndDeleteModel model);

        /// <summary>
        /// Gets the active leaves of the tree.
        /// </summary>
        /// <returns>A list of global categories.</returns>
        GenericResponse<List<TreeModel>> GetLeaves();

        /// <summary>
        /// Move the record of global category One record UP by decrementing sequence Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        GenericResponse<List<TreeModel>> MoveUp(long id, GlobalCategoryMoveAndDeleteModel model);

        /// <summary>
        /// Move the record of global category One record DOWN by Incrementing sequence Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        GenericResponse<List<TreeModel>> MoveDown(long id, GlobalCategoryMoveAndDeleteModel model);
    }
}
