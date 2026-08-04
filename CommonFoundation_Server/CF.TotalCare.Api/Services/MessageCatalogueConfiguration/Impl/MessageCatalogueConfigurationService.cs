using AutoMapper;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.Domain.Core.Repository.Impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Constants;
using CF.Shared.Services.Helpers;
using CF.Shared.Services.Localizations;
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

namespace CF.TotalCare.Api.Services.MessageCatalogueConfiguration.Impl
{
    /// <summary>
    /// Implementation of Message Catalogue configuration Service.
    /// </summary>
    public class MessageCatalogueConfigurationService : BaseService, IMessageCatalogueConfigurationService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly ICacheMemoryBuilder _cache;
        private readonly ICustomEntityRepository<MessageCatalogueMappingEntity> _customEntityRepository;
        private readonly ICustomEntityRepository<MessageCloseByEntity> _msgCloseByRepository;
        private readonly ICustomRepository<AllowDuplicateMsgEntity> _allowDuplicateMsgRepository;
        /// <summary>
        /// Instantiating Message Close By Entity, 
        /// Message Catalogue Mapping Entity repositories
        /// and sending event in rabbitMQ in after save.
        /// </summary>
        /// <param name="mapper"></param>
        /// <param name="sender"></param>
        /// <param name="context"></param>
        /// <param name="logger"></param>
        /// <param name="httpContext"></param>
        public MessageCatalogueConfigurationService(IMapper mapper,
                                      IEventSender sender,
                                      TotalCareContext context,
                                      ILogger<MessageCatalogueConfigurationService> logger,
                                       IHttpContextAccessor httpContext,
                                      ICacheMemoryBuilder cache) : base(httpContext)
        {
            _customEntityRepository = new CustomEntityRepository<MessageCatalogueMappingEntity>(context);
            _msgCloseByRepository = new CustomEntityRepository<MessageCloseByEntity>(context);
            _allowDuplicateMsgRepository = new CustomRepository<AllowDuplicateMsgEntity>(context);


            ((CustomEntityRepository<MessageCatalogueMappingEntity>)_customEntityRepository).AfterSave = 
            ((CustomEntityRepository<MessageCloseByEntity>)_msgCloseByRepository).AfterSave = (logs) =>
            {
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
            };
            _cache = cache;
            _mapper = mapper;
            _logger = logger;
        }


        /// <summary>
        /// Gets the list of Messages Catalogue Mapping,
        /// on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of MessageCatalogueMappingModel.</returns>
        public Shared.Models.PagedResult<MessageCatalogueMappingModel> GetAll(QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("GetRoles Called with params: {QueryStringParams}", queryStringParams);
            Shared.Models.PagedResult<MessageCatalogueMappingModel> result = null;
            try
            {
                //Geting all data from in-memory cache
                //var query = _cache.GetValue<List<MessageCatalogueMappingEntity>>();

                var query = _cache.GetMessageCatalogueMappingList();


                QueryResult<MessageCatalogueMappingEntity> queryResult = _customEntityRepository.GetInMemory(query.AsQueryable(),
                                                                                                        queryStringParams.FilterExpression,
                                                                                                        queryStringParams.OrderBy,
                                                                                                        queryStringParams.PageSize,
                                                                                                        queryStringParams.PageNumber);

                int total = queryResult.Count;
                IEnumerable<MessageCatalogueMappingEntity> roleList = queryResult.List;

                result = new Shared.Models.PagedResult<MessageCatalogueMappingModel>(
                        total,
                        queryStringParams.PageNumber,
                        roleList.Select(x => 
                        {
                            var model = _mapper.Map<MessageCatalogueMappingModel>(x);
                            model.MessageCatalogue = _mapper.Map<CatalogueConfigurationModel>(x.MessageCatalogue);
                            model.GlobalMessage = _mapper.Map<GlobalMessagesModel>(x.GlobalMessage);
                            model.GlobalMessage.Description = ILocalizationsService.CreateUniqueKey(x.GlobalMessage.Id.ToString(), ScreenIds.GlobalMessagesScreenId);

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
        /// Gets all active message catalogue configuration.
        /// </summary>
        /// <returns>List of all active message catalogue configuration.</returns>
        public List<MessageCatalogueMappingModel> GetActive()
        {
            //var query = _cache.GetValue<List<MessageCatalogueMappingEntity>>();

            var query = _cache.GetMessageCatalogueMappingList();

            var result = _customEntityRepository.GetAllActiveInMemory(query.AsQueryable(), "Description");

            return result.List.Select(x => _mapper.Map<MessageCatalogueMappingModel>(x)).ToList();
        }

        /// <summary>
        /// Add new message catalogue configuration.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>MessageCatalogueConfigurationMappingAddModel that just added.</returns>
        public async Task<MessageCatalogueConfigurationMappingAddModel> Post(MessageCatalogueConfigurationMappingAddModel model)
        {
            var entity = _mapper.Map<MessageCatalogueMappingEntity>(model);

            using var trans = _customEntityRepository.GetTransaction();
            try
            {
                _customEntityRepository.Insert(entity);
                _customEntityRepository.SaveChanges(UserName);

                SaveClosingMessages(entity.Id, model.ClosingMessagesList);

                //Include Message Catalogue and Global Message
                entity = _customEntityRepository.Query().Where(x => x.Id == entity.Id)
                                        .Include(x => x.MessageCatalogue)
                                        .Include(x => x.GlobalMessage).FirstOrDefault();

                //Refresh Message Catalogue Mapping cache
                //_cache.SetMessageCatalogueMappingCache(entity);

                // Commit transaction
                await trans.CommitAsync();

                return _mapper.Map<MessageCatalogueConfigurationMappingUpdateModel>(entity);
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                // Show Error message
                throw;
            }
        }

        /// <summary>
        /// It saves closing messages.
        /// </summary>
        /// <param name="originalCodeId"></param>
        /// <param name="closingMsgsList"></param>
        private void SaveClosingMessages(long originalCodeId, List<long> closingMsgsList)
        {
            if (closingMsgsList != null)
            {
                foreach (var item in closingMsgsList)
                {
                    _msgCloseByRepository.Insert(new MessageCloseByEntity
                    {
                        OriginalCodeId = originalCodeId,
                        CloseOriginalCodeId = item
                    });
                }
                _msgCloseByRepository.SaveChanges(UserName);
            }
        }

        /// <summary>
        /// Update existing message catalogue configuration and id should match model's Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>MessageCatalogueConfigurationMappingUpdateModel</returns>
        public async Task<MessageCatalogueConfigurationMappingUpdateModel> Put(MessageCatalogueConfigurationMappingUpdateModel model)
        {
            var entity = _mapper.Map<MessageCatalogueMappingEntity>(model);

            using var trans = _customEntityRepository.GetTransaction();
            try
            {
                _customEntityRepository.Update(entity);
                _customEntityRepository.SaveChanges(UserName);

                _msgCloseByRepository.Delete(x => x.OriginalCodeId == entity.Id);
                _msgCloseByRepository.SaveChanges(UserName);

                SaveClosingMessages(entity.Id, model.ClosingMessagesList);

                //Include Message Catalogue and Global Message
                entity = _customEntityRepository.Query().Where(x => x.Id == entity.Id)
                                        .Include(x => x.MessageCatalogue)
                                        .Include(x => x.GlobalMessage).FirstOrDefault();

                //Refresh Message Catalogue Mapping cache
                //_cache.SetMessageCatalogueMappingCache(entity);

                // Commit transaction
                await trans.CommitAsync();

                return _mapper.Map<MessageCatalogueConfigurationMappingUpdateModel>(entity);
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                // Show Error message
                throw;
            }
        }


        /// <summary>
        /// Delete message catalogue configuration.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>success or fail message.</returns>
        public async Task<string> DeleteById(long id)
        {
            var entity = await _customEntityRepository.GetById(id);
            if (entity == null)
                return MsgKeys.ObjectNotExists;
            else
            {
                entity.IsActive = false;
                _customEntityRepository.SaveChanges(UserName);

                //Include Message Catalogue and Global Message
                entity = _customEntityRepository.Query().Where(x => x.Id == entity.Id)
                                        .Include(x => x.MessageCatalogue)
                                        .Include(x => x.GlobalMessage).FirstOrDefault();

                //Refresh Message Catalogue Mapping cache
                //_cache.SetMessageCatalogueMappingCache(entity);

                return MsgKeys.DeletedSuccessfully;
            }
        }

        /// <summary>
        ///  Endpoint to delete all Global messages records, 
        ///  on the basis of filter expression. 
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns>success message or bad request if child exist</returns>
        public CustomDeleteResponse DeleteAll(string filterExpression)
        {
            var result = _customEntityRepository.Get(_customEntityRepository.Query(), filterExpression,
                                                                x => x.GlobalMessage,
                                                                x => x.MessageCatalogue);

            return MultiDelete(result.Count, result.List);
        }

        /// <summary>
        /// Delete multiple records given in the list.
        /// </summary>
        /// <param name="total"></param>
        /// <param name="list"></param>
        /// <returns>Number of records deleted and Ids of that record in Response body.</returns>
        private CustomDeleteResponse MultiDelete(int total, List<MessageCatalogueMappingEntity> list)
        {
            list.ForEach(x => x.IsActive = false);

            _customEntityRepository.SaveChanges(UserName);

            //list.ForEach(x =>
            //{
            //    //Refresh Message Catalogue Mapping cache
            //    _cache.SetMessageCatalogueMappingCache(x);
            //});

            return new CustomDeleteResponse
            {
                Deleted = list.Count,
                Ids = list.Select(x => x.Id).ToArray(),
                Total = total
            };
        }

        /// <summary>
        /// Endpoint to delete bulk of message catalogue configuration records. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Success message or Invalid inputs</returns>
        public async Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model)
        {
            var query = _customEntityRepository.Query(x => model.Ids.Contains(x.Id))
                                               .Include(x => x.MessageCatalogue)
                                               .Include(x => x.GlobalMessage);

            var list = await query.ToListAsync();

            return MultiDelete(model.Ids.Length, list);
        }

        /// <summary>
        /// Gets the closing msgs.
        /// </summary>
        /// <param name="messageCatalogueConfigurationId">The message catalogue configuration id.</param>
        /// <returns>A Task.</returns>
        public async Task<List<GlobalMessagesModel>> GetClosingMsgs(long messageCatalogueConfigurationId)
        {
            var query = _msgCloseByRepository.Query(x => x.OriginalCodeId == messageCatalogueConfigurationId)
                            .AsNoTracking()
                            .Include(x => x.CloseOriginalCode)
                            .ThenInclude(x => x.GlobalMessage)
                            .ThenInclude(x => x.Colour)
                            .Include(x => x.CloseOriginalCode)
                            .ThenInclude(x => x.GlobalMessage)
                            .ThenInclude(x => x.Severity)
                            .Include(x => x.CloseOriginalCode)
                            .ThenInclude(x => x.GlobalMessage)
                            .ThenInclude(x => x.Source)
                            .Include(x => x.CloseOriginalCode)
                            .ThenInclude(x => x.GlobalMessage)
                            .ThenInclude(x => x.GlobalCategory);

            var list = await query.ToListAsync();

            return list.Select(x =>
            {
                var model = _mapper.Map<GlobalMessagesModel>(x.CloseOriginalCode?.GlobalMessage);
                model.Id = x.CloseOriginalCodeId;
                model.Description = ILocalizationsService.CreateUniqueKey(x.CloseOriginalCode?.GlobalMessage.Id.ToString(), ScreenIds.GlobalMessagesScreenId);
                model.GlobalCategory = _mapper.Map<GlobalCategoryModel>(x.CloseOriginalCode?.GlobalMessage?.GlobalCategory);
                model.Severity = _mapper.Map<SeverityModel>(x.CloseOriginalCode?.GlobalMessage?.Severity);
                model.Source = _mapper.Map<SourceModel>(x.CloseOriginalCode?.GlobalMessage?.Source);
                model.Colour = _mapper.Map<ColourModel>(x.CloseOriginalCode?.GlobalMessage?.Colour);
                return model;
            }).ToList();
        }

        /// <summary>
        /// Gets the closing msgs.
        /// </summary>
        /// <param name="messageCatalogueConfigurationId">The message catalogue configuration id.</param>
        /// <returns>A Task.</returns>
        public async Task<List<GlobalMessagesModel>> GetMsgs()
        {
            var query = _customEntityRepository.Query(x => x.IsActive == true)
                            .AsNoTracking()
                            .Include(x => x.GlobalMessage)
                            .ThenInclude(x => x.Colour)
                            .Include(x => x.GlobalMessage)
                            .ThenInclude(x => x.Severity)
                            .Include(x => x.GlobalMessage)
                            .ThenInclude(x => x.Source)
                            .Include(x => x.GlobalMessage)
                            .ThenInclude(x => x.GlobalCategory);

            var list = await query.ToListAsync();

            return list.Select(x =>
            {
                var model = _mapper.Map<GlobalMessagesModel>(x.GlobalMessage);
                model.Id = x.Id;
                model.Description = ILocalizationsService.CreateUniqueKey(x.GlobalMessage.Id.ToString(), ScreenIds.GlobalMessagesScreenId);
                model.GlobalCategory = _mapper.Map<GlobalCategoryModel>(x.GlobalMessage?.GlobalCategory);
                model.Severity = _mapper.Map<SeverityModel>(x.GlobalMessage?.Severity);
                model.Source = _mapper.Map<SourceModel>(x.GlobalMessage?.Source);
                model.Colour = _mapper.Map<ColourModel>(x.GlobalMessage?.Colour);
                return model;
            }).ToList();
        }

        public List<SeverityModel> GetAllowDuplicateMsg()
        {
            var query = _allowDuplicateMsgRepository.Query().ToList();


            var returnModel =  query.Select(x =>
            {
                var model = _mapper.Map<SeverityModel>(x);
                return model;
            }).ToList();

            return returnModel;
        }
    }
}
