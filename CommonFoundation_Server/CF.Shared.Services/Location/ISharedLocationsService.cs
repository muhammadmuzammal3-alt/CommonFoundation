using CF.Domain.Core.Entities;
using CF.Shared.Models;
using System.Collections.Generic;

namespace CF.Shared.Services.Location
{
    /// <summary>
    /// The locations service interface.
    /// </summary>
    public interface ISharedLocationsService
    {
        /// <summary>
        /// Saves the organization locations.
        /// </summary>
        /// <param name="organizationId">The organization id.</param>
        /// <param name="locations">The list of locations.</param>
        void SaveOrganizationLocations(int organizationId, List<LocationModel> locations);

        /// <summary>
        /// Saves the organization location.
        /// SaveLocationRepositoryChanges function should be called in order to persist changes. 
        /// </summary>
        /// <param name="organizationId">The organization id.</param>
        /// <param name="model">The address model to be associated with location.</param>
        /// <param name="location">The location entity</param>
        LocationEntity AddOrganizationLocation(int? organizationId, AddressModel model, LocationEntity location = null);

        /// <summary>
        /// Gets the city id.
        /// </summary>
        /// <param name="cityName">City Name</param>
        /// <param name="countryName">Country Name</param>
        /// <param name="countryCode">Country Code</param>
        /// <returns>An int of city id.</returns>
        int GetCityId(string cityName, string countryName, string countryCode);

        /// <summary>
        /// Saves the location repository changes.
        /// </summary>
        void SaveLocationRepositoryChanges();

        /// <summary>
        /// Updates the location.
        /// </summary>
        /// <param name="model">The location model.</param>
        void UpdateLocation(LocationModel model);

        /// <summary>
        /// Converts location entity to model.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <returns>A LocationModel.</returns>
        LocationModel ToModel(LocationEntity entity);

        /// <summary>
        /// Converts location entity to anonymous object for get all call.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <returns>An anonymous object.</returns>
        LocationModel ToAllModel(LocationEntity entity);
    }
}
