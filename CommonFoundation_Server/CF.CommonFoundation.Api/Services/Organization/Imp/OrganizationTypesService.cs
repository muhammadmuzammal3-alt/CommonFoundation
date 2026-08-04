using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Services.Constants;
using CF.Shared.Services.Helpers;
using CF.Shared.Services.Localizations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Organization.Imp
{
    /// <summary>
    /// The Organization Types Service Implementation
    /// </summary>
    public class OrganizationTypesService : BaseService, IOrganizationTypesService
    {
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly IRepository<OrganizationTypeEntity> _repository;
        
        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationTypesService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="httpContext"></param>
        /// <param name="logger">The logger.</param>
        public OrganizationTypesService(CFDbContext context,
            IMapper mapper,
            IEventSender sender, IHttpContextAccessor httpContext,
            ILogger<OrganizationTypesService> logger) : base(httpContext)
        {
            _repository = new GenericRepository<OrganizationTypeEntity>(context);

            ((GenericRepository<OrganizationTypeEntity>)_repository).AfterSave = (logs) =>
            {
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
            };

            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Get all with pagination.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>Paged Result of Organization Type Model</returns>
        public PagedResult<OrganizationTypeModel> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get all organization types Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<OrganizationTypeModel> result = null;
            try
            {
                QueryResult<OrganizationTypeEntity> queryResult = _repository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber);

                int total = queryResult.Count;
                IEnumerable<OrganizationTypeEntity> list = queryResult.List;

                result = new PagedResult<OrganizationTypeModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x =>
                         {
                             var model = _mapper.Map<OrganizationTypeModel>(x);

                             model.Name = ILocalizationsService.CreateUniqueKey(x.Id.ToString(), ScreenIds.OrganizationTypesScreenId);

                             model.Code = ILocalizationsService.CreateUniqueKey(x.Id.ToString(), ScreenIds.OrganizationTypesScreenId);

                             return model;
                         }).ToList(),
                         queryStringParams.PageSize
                     );
            }
            catch (ArgumentException e)
            {
                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
            return result;
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An List of Organization Type Models.</returns>

        public async Task<IEnumerable<OrganizationTypeModel>> GetActive()
        {
            var result = await _repository.GetAllActiveAsync("Name");
            return result.List.Select(x =>
            {
                var model = _mapper.Map<OrganizationTypeModel>(x);

                model.Name = ILocalizationsService.CreateUniqueKey(x.Id.ToString(), ScreenIds.OrganizationTypesScreenId);

                model.Code = ILocalizationsService.CreateUniqueKey(x.Id.ToString(), ScreenIds.OrganizationTypesScreenId);

                return model;
            }).ToList();
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>Organization Type Model.</returns>
        /// <returns>null if no model if found againt the id.</returns>
        public async Task<OrganizationTypeModel> Get(int id)
        {
            var entity = await _repository.GetById(id);
            if (entity is null)
            {
                return null;
            }

            var model =  _mapper.Map<OrganizationTypeModel>(entity);

            model.Name = ILocalizationsService.CreateUniqueKey(model.Id.ToString(), ScreenIds.OrganizationTypesScreenId);

            model.Code = ILocalizationsService.CreateUniqueKey(model.Id.ToString(), ScreenIds.OrganizationTypesScreenId);

            return model;
        }

    }
}
