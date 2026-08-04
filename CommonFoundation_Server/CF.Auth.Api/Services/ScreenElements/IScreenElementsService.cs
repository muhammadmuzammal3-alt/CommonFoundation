using CF.Auth.Api.Models;
using CF.Shared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.ScreenElements
{
    /// <summary>
    /// Interface for Screen elements service
    /// </summary>
    public interface IScreenElementsService
    {
        /// <summary>
        /// Gets the screen elements by query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string parameters.</param>
        /// <returns>A list of screen elements.</returns>
        PagedResult<ScreenElementModel> GetScreenElements(QueryStringParams? queryStringParams);

        /// <summary>
        /// Get all active screen elements.
        /// </summary>
        /// <returns>List of active screen elements.</returns>
        Task<IEnumerable<ScreenElementModel>> GetAllScreenElements();

        /// <summary>
        /// Gets the specified screen element.
        /// </summary>
        /// <param name="id">The id of the required screen element.</param>
        /// <returns>The required screen element model object.</returns>
        Task<ScreenElementModel> GetScreenElement(int id);

        /// <summary>
        /// Creates new screen element.
        /// </summary>
        /// <param name="model">The screen element model.</param>
        /// <returns>A newly created screen element object.</returns>
        ScreenElementModel PostScreenElement(ScreenElementModel model);

        /// <summary>
        /// Updates the screen element.
        /// </summary>
        /// <param name="id">The id of the screen element to be updated.</param>
        /// <param name="model">The screen element model.</param>
        /// <returns>The object of updated screen element model.</returns>
        ScreenElementModel PutScreenElement(int id, ScreenElementModel model);

        /// <summary>
        /// Creates new screen elements of a particular screen.
        /// </summary>
        /// <param name="screenId">The screen id to which new screen elements will be associated.</param>
        /// <param name="screenElementNames">List of screen element names.</param>
        /// <returns>A success or failure message.</returns>
        string PostAll(int screenId, List<string> screenElementNames);
    }
}
