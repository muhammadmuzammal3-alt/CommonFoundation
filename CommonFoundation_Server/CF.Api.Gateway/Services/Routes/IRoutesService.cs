using System.Collections.Generic;

namespace CF.Api.Gateway.Services.RoutesService
{
    /// <summary>
    /// The routes service interface.
    /// </summary>
    public interface IRoutesService
    {
        /// <summary>
        /// Gets all the routes.
        /// </summary>
        /// <returns>A list of string.</returns>
        List<string> GetAll();
    }
}