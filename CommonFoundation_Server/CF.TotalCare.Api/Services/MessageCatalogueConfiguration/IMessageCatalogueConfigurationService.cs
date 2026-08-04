using CF.Shared.Models;
using CF.TotalCare.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.MessageCatalogueConfiguration
{
    /// <summary>
    /// Message catalogue configuration Interface.
    /// </summary>
    public interface IMessageCatalogueConfigurationService
    {

        /// <summary>
        /// Add new message catalogue configuration.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>MessageCatalogueConfigurationMappingAddModel that just added.</returns>
        Task<MessageCatalogueConfigurationMappingAddModel> Post(MessageCatalogueConfigurationMappingAddModel model);

        /// <summary>
        /// Gets the list of messages catalogue configuration,
        /// on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of MessageCatalogueMappingModel.</returns>
        PagedResult<MessageCatalogueMappingModel> GetAll(QueryStringParams queryStringParams);

        /// <summary>
        /// Update existing message catalogue configuration and id should match model's Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>MessageCatalogueConfigurationMappingUpdateModel</returns>
        Task<MessageCatalogueConfigurationMappingUpdateModel> Put(MessageCatalogueConfigurationMappingUpdateModel model);

        /// <summary>
        /// Delete message catalogue configuration.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>success or fail message.</returns>
        Task<string> DeleteById(long id);

        /// <summary>
        ///  Endpoint to delete all Global messages records, 
        ///  on the basis of filter expression. 
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns>success message or bad request if child exist</returns>
        CustomDeleteResponse DeleteAll(string filterExpression);

        /// <summary>
        /// Endpoint to delete bulk of message catalogue configuration records. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Success message or Invalid inputs</returns>
        Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model);


        /// <summary>
        /// Gets all active message catalogue configuration.
        /// </summary>
        /// <returns>List of all active message catalogue configuration.</returns>
        List<MessageCatalogueMappingModel> GetActive();

        /// <summary>
        /// Gets the closing msgs.
        /// </summary>
        /// <param name="messageCatalogueConfigurationId">The message catalogue configuration id.</param>
        /// <returns>A Task.</returns>
        Task<List<GlobalMessagesModel>> GetClosingMsgs(long messageCatalogueConfigurationId);

        /// <summary>
        /// Gets the msgs.
        /// </summary>
        /// <returns>A Task.</returns>
        Task<List<GlobalMessagesModel>> GetMsgs();

        List<SeverityModel> GetAllowDuplicateMsg();
    }
}
