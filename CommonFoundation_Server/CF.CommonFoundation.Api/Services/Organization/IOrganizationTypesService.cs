using CF.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Organization
{
    /// <summary>
    /// The Organization Types Service API
    /// </summary>
    public interface IOrganizationTypesService
    {
        /// <summary>
        /// Get all with pagination.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>Paged Result of Organization Type Model</returns>
        public PagedResult<OrganizationTypeModel> GetAll([FromQuery] QueryStringParams? queryStringParams);

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An List of Organization Type Models.</returns>
        public Task<IEnumerable<OrganizationTypeModel>> GetActive();
        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>Organization Type Model.</returns>
        /// <returns>null if no model if found againt the id.</returns>
        public Task<OrganizationTypeModel> Get(int id);
    }
}
