using CF.Shared.Models;
using CF.TotalCare.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.GlobalMessage
{
    /// <summary>
    /// Global Messages service Interface.
    /// </summary>
    public interface IGlobalMessagesService
    {
        /// <summary>
        /// Add global message with the model.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Global message add model that just added.</returns>
        GlobalMessagesAddModel Post(GlobalMessagesAddModel model);

        /// <summary>
        /// Gets the list of Global messages, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of GlobalMessagesModel.</returns>
        Shared.Models.PagedResult<GlobalMessagesModel> GetAll(QueryStringParams queryStringParams);

        /// <summary>
        /// Update global message with the model.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>Global message update model that just updated</returns>
        GlobalMessagesUpdateModel Put(GlobalMessagesUpdateModel model);

        /// <summary>
        /// Delete Global message by Id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>success or not found or bad request</returns>
        Task<string> DeleteById(long id);

        /// <summary>
        ///  Endpoint to delete all Global messages records,
        ///  on the basis of filter expression. 
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns>success message or bad request if child exist</returns>
        CustomDeleteResponse DeleteAll(string filterExpression);

        /// <summary>
        /// Endpoint to delete bulk of Global messages records. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Success message or Invalid inputs</returns>
        Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model);

        /// <summary>
        /// Updates message severity and/or colour and/or message type and/or global category,
        /// of multiple global messages.
        /// </summary>
        /// <param name="model">Global messages bulk update model object containing information to be updated.</param>
        /// <returns>Success or failure message.</returns>
        Task<bool> BulkUpdate(GlobalMessagesBulkUpdateModel model);

        /// <summary>
        /// Updates message severity and/or colour and/or message type and/or global category,
        /// of multiple global messages.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <param name="model">Global messages bulk update model object containing information to be updated.</param>
        /// <returns>Success or failure message.</returns>
        Task<string> BulkUpdate(GlobalMessagesBulkUpdateModelBase model, string filterExpression);

        /// <summary>
        /// Endpoint to get all active Global messages records, 
        /// on the basis of filter expression. 
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns>A list of all active Global messages</returns>
        List<GlobalMessagesModel> GetActive(string filterExpression);

        List<ColourModel> GetAllColours();

        List<GlobalMessagesModel> GetActiveWithOutInfo(string filterExpression);
    }
}
