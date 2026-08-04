using CF.Shared.Models;
using CF.TotalCare.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.CatalogueConfiguration
{
    /// <summary>
    /// A catalogue configuration service interface.
    /// </summary>
    public interface ICatalogueConfigurationService
    {

        /// <summary>
        /// To add in catalogue configuration.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Added catalogue configuration add model.</returns>
        CatalogueConfigurationAddModel Post(CatalogueConfigurationAddModel model);

        /// <summary>
        /// To update in catalogue configuration.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>An updated model.</returns>
        CatalogueConfigurationUpdateModel Put(CatalogueConfigurationUpdateModel model);

        /// <summary>
        /// Delete Catalogue configuration record with the given Id. 
        /// </summary>
        /// <param name="id"></param>
        /// <returns>success message or not found</returns>
        Task<string> DeleteById(long id);

        /// <summary>
        /// Delete all Catalogue configuration records, on the basis of filter expression. 
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns>Custom Delete Response</returns>
        CustomDeleteResponse DeleteAll(string filterExpression);

        /// <summary>
        /// Delete bulk of Catalogue configuration records. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Custom Delete Response</returns>
        Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model);

        /// <summary>
        /// Gets the list of Catalogue Configuration, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of CatalogueConfigurationModel.</returns>
        Shared.Models.PagedResult<CatalogueConfigurationModel> GetAll(QueryStringParams? queryStringParams);

        /// <summary>
        /// Gets the list of Catalogue Configuration.
        /// </summary>
        /// <returns>A list of active Catalogue Configuration.</returns>
        List<CatalogueConfigurationModel> GetActive();
    }
}
