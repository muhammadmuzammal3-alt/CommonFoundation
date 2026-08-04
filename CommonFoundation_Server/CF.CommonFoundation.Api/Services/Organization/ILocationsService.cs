using CF.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Organization
{
    /// <summary>
    /// Location Service API
    /// </summary>
    public interface ILocationsService
    {
        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An List object of active locations</returns>
        public Task<object> GetActive();

        /// <summary>
        /// Gets the locations of selected organization with filter query.
        /// </summary>
        /// <param name="organizationId">The organization id.</param>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An list of location models</returns>
        public List<LocationModel> GetLocations(int organizationId, [FromQuery] QueryStringParams? queryStringParams);
    }
}
