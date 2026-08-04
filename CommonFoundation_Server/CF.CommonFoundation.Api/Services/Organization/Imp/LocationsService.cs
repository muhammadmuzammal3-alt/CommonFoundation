using AutoMapper;
using CF.CommonFoundation.Api.Controllers.v1;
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
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Organization.Imp
{
    /// <summary>
    /// Location Service Implementation
    /// </summary>
    public class LocationsService : BaseService, ILocationsService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<LocationEntity> _repository;
        
        /// <summary>
        /// Initializes a new instance of the <see cref="LocationsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="httpContext"></param>
        /// <param name="sender">The sender.</param>
        public LocationsService(CFDbContext context,
            IMapper mapper,
            ILogger<OrganizationTypesController> logger,
            IHttpContextAccessor httpContext,
            IEventSender sender) : base(httpContext)
        {
            _repository = new GenericRepository<LocationEntity>(context);

            ((GenericRepository<LocationEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
            _mapper = mapper;
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An List object of active locations</returns>
        public async Task<object> GetActive()
        {
            var result = await _repository.GetAllActiveAsync("Id desc",
                x => x.Address,
                x => x.Address.City,
                x => x.Address.City.Country);

            return result.List.Select(x =>
                {
                    return new
                    {
                        LocationId = x.Id,
                        Location = _mapper.Map<LocationModel>(x)
                    };
                }).ToList();
        }

        /// <summary>
        /// Gets the locations of selected organization with filter query.
        /// </summary>
        /// <param name="organizationId">The organization id.</param>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An list of location models</returns>
        public List<LocationModel> GetLocations(int organizationId, [FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get organization locations Called with params: {QueryStringParams}", queryStringParams);

            var query = _repository.Query(x => x.OrganizationId == organizationId && x.IsActive == true);

            var queryResult = _repository.Get(query,
                queryStringParams.FilterExpression,
                x => x.Address,
                x => x.Address.City,
                x => x.Address.City.Country);

            return queryResult.List.Select(x =>
               {
                   var model = _mapper.Map<LocationModel>(x);

                   model.Address.CityName = x.Address.City.Name;
                   model.Address.CountryName = x.Address.City.Country.Name;
                   model.Address.CountryCode = x.Address.City.Country.Code;
                   model.Address.City = null;

                   return model;
               }).ToList();
        }
    }
}
