using AutoMapper;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.Domain.Core.Repository.Impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using CF.TotalCare.Api.Controllers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.BulidCacheMemory;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.CatalogueConfiguration.Impl
{
    /// <summary>
    /// Implementation of catalogue configuration service.
    /// </summary>
    public class CatalogueConfigurationService : BaseService, ICatalogueConfigurationService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly ICacheMemoryBuilder _cache;
        private readonly ICustomEntityRepository<MessageCatalogueEntity> _customEntityRepository;

        /// <summary>
        /// Instantiating message catalogue entity repository,
        /// and sending event in rabbitMQ in after save.
        /// </summary>
        /// <param name="mapper"></param>
        /// <param name="sender"></param>
        /// <param name="context"></param>
        /// <param name="logger"></param>
        /// <param name="httpContext"></param>
        public CatalogueConfigurationService(IMapper mapper,
                                      IEventSender sender,
                                      TotalCareContext context,
                                      ILogger<CatalogueConfigurationController> logger,
                                       IHttpContextAccessor httpContext,
                                      ICacheMemoryBuilder cache) : base(httpContext)
        {
            _customEntityRepository = new CustomEntityRepository<MessageCatalogueEntity>(context);

            ((CustomEntityRepository<MessageCatalogueEntity>)_customEntityRepository).AfterSave = (logs) =>
            {
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
            };
            _mapper = mapper;
            _logger = logger;
            _cache = cache;

        }

        /// <summary>
        /// To add in catalogue configuration.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Added catalogue configuration add model.</returns>
        public CatalogueConfigurationAddModel Post(CatalogueConfigurationAddModel model)
        {
            var catalogueConfiguration = _mapper.Map<MessageCatalogueEntity>(model);

            _customEntityRepository.Insert(catalogueConfiguration);
            _customEntityRepository.SaveChanges(UserName);

            //Refresh Message catalogue cache.
            //_cache.SetMessageCatalogueCache(catalogueConfiguration);

            return _mapper.Map<CatalogueConfigurationAddModel>(catalogueConfiguration);
        }

        /// <summary>
        /// To update in catalogue configuration.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>An updated model.</returns>
        public CatalogueConfigurationUpdateModel Put(CatalogueConfigurationUpdateModel model)
        {
            var catalogueConfiguration = _mapper.Map<MessageCatalogueEntity>(model);

            _customEntityRepository.Update(catalogueConfiguration);
            _customEntityRepository.SaveChanges(UserName);

            //Refresh Message catalogue cache.
            //_cache.SetMessageCatalogueCache(catalogueConfiguration);

            return _mapper.Map<CatalogueConfigurationUpdateModel>(catalogueConfiguration);
        }

        /// <summary>
        /// Delete Catalogue configuration record with the given Id. 
        /// </summary>
        /// <param name="id"></param>
        /// <returns>success message or not found</returns>
        public async Task<string> DeleteById(long id)
        {
            var entity = await _customEntityRepository.GetById(id);

            if (entity == null) 
                return MsgKeys.ObjectNotExists;
            else
            {
                entity.IsActive = false;
                _customEntityRepository.SaveChanges(UserName);

                //Refresh Message catalogue cache.
                //_cache.SetMessageCatalogueCache(entity);

                return MsgKeys.DeletedSuccessfully;
            }

        }

        /// <summary>
        /// Delete all Catalogue configuration records, on the basis of filter expression. 
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns>Custom Delete Response</returns>
        public CustomDeleteResponse DeleteAll(string filterExpression)
        {
            var result = _customEntityRepository.Get(_customEntityRepository.
                                                    Query(), filterExpression);

            return MultiDelete(result.Count, result.List);
        }

        /// <summary>
        /// Delete multiple records given in the list.
        /// </summary>
        /// <param name="total"></param>
        /// <param name="list"></param>
        /// <returns>Number of records deleted and Ids of that record in Response body.</returns>
        private CustomDeleteResponse MultiDelete(int total, List<MessageCatalogueEntity> list)
        {
            list.ForEach(x => x.IsActive = false);

            _customEntityRepository.SaveChanges(UserName);

            //Refresh Message catalogue cache.
            //list.ForEach(x =>
            //{
            //    _cache.SetMessageCatalogueCache(x);
            //});

            return new CustomDeleteResponse
            {
                Deleted = list.Count,
                Ids = list.Select(x => x.Id).ToArray(),
                Total = total
            };
        }

        /// <summary>
        /// Delete bulk of Catalogue configuration records. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Custom Delete Response</returns>
        public async Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model)
        {
            var query = _customEntityRepository.Query(x => model.Ids.Contains(x.Id));

            var list = await query.ToListAsync();

            return MultiDelete(model.Ids.Length, list);
        }


        /// <summary>
        /// Gets the list of Catalogue Configuration, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of CatalogueConfigurationModel.</returns>
        public Shared.Models.PagedResult<CatalogueConfigurationModel> GetAll(QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("GetRoles Called with params: {QueryStringParams}", queryStringParams);
            Shared.Models.PagedResult<CatalogueConfigurationModel> result = null;

            try
            {
                //Geting all data from in-memory cache
                //var query = _cache.GetValue<List<MessageCatalogueEntity>>();

                var query = _cache.GetMessageCatalogueList();

                QueryResult <MessageCatalogueEntity> queryResult = _customEntityRepository.GetInMemory(query.AsQueryable(),
                                                                                                        queryStringParams.FilterExpression,
                                                                                                        queryStringParams.OrderBy,
                                                                                                        queryStringParams.PageSize,
                                                                                                        queryStringParams.PageNumber);

                int total = queryResult.Count;
                IEnumerable<MessageCatalogueEntity> roleList = queryResult.List;

                result = new Shared.Models.PagedResult<CatalogueConfigurationModel>(
                        total,
                        queryStringParams.PageNumber,
                        roleList.Select(x => _mapper.Map<CatalogueConfigurationModel>(x)).ToList(),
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
        /// Gets the list of Catalogue Configuration.
        /// </summary>
        /// <returns>A list of active Catalogue Configuration.</returns>
        public List<CatalogueConfigurationModel> GetActive()
        {
            //var query = _cache.GetValue<List<MessageCatalogueEntity>>();

            var query = _cache.GetMessageCatalogueList();

            var result = _customEntityRepository.GetAllActiveInMemory(query.AsQueryable(), "Name");

            return result.List.Select(x =>
                                _mapper.Map<CatalogueConfigurationModel>(x)).ToList();
        }


    }
}
