using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Services.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace CF.Shared.Services.Location.Impl
{
    /// <summary>
    /// The locations service.
    /// </summary>
    public class SharedLocationsService : BaseService, ISharedLocationsService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<LocationEntity> _locationRepository;
        private readonly IRepository<AddressEntity> _addressRepository;
        private readonly IRepository<CountryEntity> _countryRepository;
        private readonly IRepository<CityEntity> _cityRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="SharedLocationsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="httpContext"></param>
        public SharedLocationsService(CFDbContext context,
            IMapper mapper,
            IEventSender sender,
            IHttpContextAccessor httpContext) : base(httpContext)
        {
            _locationRepository = new GenericRepository<LocationEntity>(context);
            _addressRepository = new GenericRepository<AddressEntity>(context);
            _countryRepository = new GenericRepository<CountryEntity>(context);
            _cityRepository = new GenericRepository<CityEntity>(context);

            ((GenericRepository<LocationEntity>)_locationRepository).AfterSave =
            ((GenericRepository<AddressEntity>)_addressRepository).AfterSave =
            ((GenericRepository<CountryEntity>)_countryRepository).AfterSave =
            ((GenericRepository<CityEntity>)_cityRepository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _mapper = mapper;
        }

        /// <summary>
        /// Saves the organization locations.
        /// </summary>
        /// <param name="organizationId">The organization id.</param>
        /// <param name="locations">The list of locations.</param>
        public void SaveOrganizationLocations(int organizationId, List<LocationModel> locations)
        {
            if (organizationId == 0 || locations == null) return;

            // Find all existing locations which are not in the list.
            var locationsIds = locations.Select(x => x.Id).ToList();

            var locationsQuery = _locationRepository.Query(
                x => x.OrganizationId == organizationId && !locationsIds.Contains(x.Id))
                .Include(x => x.ServicePoints);

            var savedLocations = _locationRepository.Get(locationsQuery);

            // Remove existing locations which are not int the list and also not associated with service points.
            if (savedLocations.Count > 0)
            {
                var locationsToBeDeleted = savedLocations.List.FindAll(x => x.ServicePoints.Count == 0)
                    .Select(x => x.Id).ToArray();

                // Permanently delete orphan locations
                _locationRepository.Delete(locationsToBeDeleted, false);
            }

            // Insert all newly added locations (i.e., locations with id = 0).
            locations.FindAll(x => x.Id == 0).ForEach(x => AddOrganizationLocation(organizationId, x.Address));

            // Persist all changes
            SaveLocationRepositoryChanges();
        }

        /// <summary>
        /// Saves the location repository changes.
        /// </summary>
        public void SaveLocationRepositoryChanges()
        {
            // Persist all changes
            _locationRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Saves the organization location.
        /// SaveLocationRepositoryChanges function should be called in order to persist changes. 
        /// </summary>
        /// <param name="organizationId">The organization id.</param>
        /// <param name="model">The address model to be associated with location.</param>
        /// <param name="location">The location entity</param>
        public LocationEntity AddOrganizationLocation(int? organizationId, AddressModel model, LocationEntity location = null)
        {
            // Check if city and country exists or not
            model.CityId = GetCityId(model.CityName, model.CountryName, model.CountryCode);

            // Saves newly added address
            var address = _mapper.Map<AddressEntity>(model);
            _addressRepository.Insert(address);
            _addressRepository.SaveChanges(UserName);

            if (location == null)
                location = new LocationEntity
                {
                    OrganizationId = organizationId,
                    AddressId = address.Id
                };
            else
                location.AddressId = address.Id;

            _locationRepository.Insert(location);

            return location;
        }

        /// <summary>
        /// Gets the city id.
        /// </summary>
        /// <param name="cityName">City Name</param>
        /// <param name="countryName">Country Name</param>
        /// <param name="countryCode">Country Code</param>
        /// <returns>An int of city id.</returns>
        public int GetCityId(string cityName, string countryName, string countryCode)
        {
            var cityQuery = _cityRepository.Query(x => x.Name.ToUpper() == cityName.ToUpper()).AsNoTracking();
            var city = cityQuery.FirstOrDefault();

            if (city != null) return city.Id;

            var countryQuery = _countryRepository.Query(x => x.Name.ToUpper() == countryName.ToUpper()).AsNoTracking();
            var country = countryQuery.FirstOrDefault();
            if (country == null)
            {
                country = new CountryEntity { Code = countryCode ?? string.Empty, Name = countryName };
                _countryRepository.Insert(country);
                _countryRepository.SaveChanges(UserName);
            }
            city = new CityEntity { Name = cityName, NameLatin = cityName, CountryId = country.Id };
            _cityRepository.Insert(city);
            _cityRepository.SaveChanges(UserName);

            return city.Id;
        }

        /// <summary>
        /// Updates the location.
        /// </summary>
        /// <param name="model">The location model.</param>
        public void UpdateLocation(LocationModel model)
        {
            model.IsActive = model.IsActive ?? true;

            var location = _mapper.Map<LocationEntity>(model);

            model.Address.CityId = GetCityId(model.Address.CityName, model.Address.CountryName, model.Address.CountryCode);

            var address = _mapper.Map<AddressEntity>(model.Address);
            _addressRepository.Update(address);
            _addressRepository.SaveChanges(UserName);

            _locationRepository.Update(location);
            _locationRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Converts location entity to model.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <returns>A LocationModel.</returns>
        public LocationModel ToModel(LocationEntity entity)
        {
            var model = _mapper.Map<LocationModel>(entity);
            return ToModel(entity, model);
        }

        /// <summary>
        /// Converts to model.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <param name="model">The model.</param>
        /// <returns>A LocationModel.</returns>
        public static LocationModel ToModel(LocationEntity entity, LocationModel model)
        {
            if (model.Address == null) model.Address = new AddressModel();

            model.Address.CityName = entity.Address?.City?.Name;
            model.Address.CountryName = entity.Address?.City?.Country?.Name;
            model.Address.CountryCode = entity.Address?.City?.Country?.Code;

            return model;
        }

        /// <summary>
        /// Converts location entity to anonymous object for get all call.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <returns>An anonymous object.</returns>
        public LocationModel ToAllModel(LocationEntity entity)
        {
            return ToModel(entity);
           
        }
    }
}
