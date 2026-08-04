using AutoMapper;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Helpers;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.CacheMemory;
using CF.Shared.Services.Helpers;
using CF.TotalCare.Api.Controllers;
using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.Colour;
using CF.TotalCare.Api.Services.BulidCacheMemory;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Dynamic.Core.Exceptions;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Query;
using CF.Shared.Services.Localizations;
using CF.Shared.Services.Constants;
using CF.Shared.Models.Models;

namespace CF.TotalCare.Api.Services.GlobalMessage.Impl
{
    /// <summary>
    /// Implementation of Global messages service.
    /// </summary>
    public class GlobalMessagesService : BaseService, IGlobalMessagesService
    {
        private readonly IColourService _colourService;
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly ICustomEntityRepository<GlobalMessageEntity> _customEntityRepository;
        private readonly ICustomEntityRepository<GlobalCategoryEntity> _customCategoryRepository;
        private readonly ICustomEntityRepository<ColourEntity> _customColourRepository;
        private readonly ICustomEntityRepository<MessageCatalogueMappingEntity> _customMessageCatalogueMappingRepository;
        private readonly ICacheMemoryBuilder _cache;
        private readonly ILocalizationsService _localizationsService;

        /// <summary>
        /// Instantiating message Global Category Entity,
        /// Global Message Entity,
        /// Colour Entity,
        /// Message Catalogue Mapping Entity repositories
        /// and sending event in rabbitMQ in after save.
        /// </summary>
        /// <param name="mapper"></param>
        /// <param name="sender"></param>
        /// <param name="context"></param>
        /// <param name="logger"></param>
        /// <param name="httpContext"></param>
        public GlobalMessagesService(IMapper mapper,
                                     IEventSender sender,
                                     TotalCareContext context,
                                     ILogger<GlobalMessagesController> logger,
                                     IHttpContextAccessor httpContext,
                                     IColourService colourService,
                                     ILocalizationsService localizationsService,
                                     ICacheMemoryBuilder cache) : base(httpContext)
        {
            _customEntityRepository = new CustomEntityRepository<GlobalMessageEntity>(context);
            _customCategoryRepository = new CustomEntityRepository<GlobalCategoryEntity>(context);
            _customColourRepository = new CustomEntityRepository<ColourEntity>(context);
            _customMessageCatalogueMappingRepository = new CustomEntityRepository<MessageCatalogueMappingEntity>(context);

            ((CustomEntityRepository<GlobalMessageEntity>)_customEntityRepository).AfterSave = (logs) =>
            {
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
            };

            _localizationsService = localizationsService;
            _mapper = mapper;
            _logger = logger;
            _colourService = colourService;
            _cache = cache;
        }

        private QueryResult<GlobalMessageEntity> Get(
              string filter = null,
              string orderBy = "Id desc",
              int pageSize = 10,
              int currentPage = 1,
              List<long> ids = null,
              params Expression<Func<GlobalMessageEntity, object>>[] includes)
        {
            int count;

            //Getting global messages from cache memory.
            //IQueryable<GlobalMessageEntity> query = _cache.GetValue<List<GlobalMessageEntity>>().AsQueryable();

            IQueryable<GlobalMessageEntity> query = _cache.GetGlobalMessagesList().AsQueryable();

            foreach (Expression<Func<GlobalMessageEntity, object>> include in includes)
                query = query.Include(include);

            try
            {
                if (filter != null)
                    query = query.Where(filter);

                if (ids != null)
                    query = query.Where(x => ids.Contains(x.GlobalCategoryId));

                if (orderBy != null)
                    query = query.OrderBy(orderBy);

                count = query.Count();

                query = query.Skip((currentPage - 1) * pageSize)
                    .Take(pageSize);
            }
            catch (ParseException e)
            {
                throw new ArgumentException("Invalid Parameters", e);
            }

            return new QueryResult<GlobalMessageEntity>() { Count = count, List = query.ToList() };
        }

        /// <summary>
        /// Gets the list of Global Messages, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of GlobalMessagesModel.</returns>
        public Shared.Models.PagedResult<GlobalMessagesModel> GetAll(QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get Global Messages Called with params: {QueryStringParams}", queryStringParams);

            Shared.Models.PagedResult<GlobalMessagesModel> result = null;

            try
            {
                QueryResult<GlobalMessageEntity> queryResult = null;
                var categoryEntityList = new List<GlobalCategoryEntity>();

                //Getting global messages from cache memory.
                //var query = _cache.GetValue<List<GlobalMessageEntity>>().AsQueryable();

                var query = _cache.GetGlobalMessagesList().AsQueryable();

                //Get List From Cache Memory 
                //var checklistInCacheMemory = _cache.GetValue<List<GlobalCategoryEntity>>();

                var checklistInCacheMemory = _cache.GetGlobalCategoryList();

                //Check The List is empty or not which received from cache memory
                if (checklistInCacheMemory != null)
                {
                    categoryEntityList = checklistInCacheMemory;
                }
                else
                {
                    //If List Not Found In Cache Memory
                    //Get List From Database
                     categoryEntityList = _customCategoryRepository.Query().Include(x => x.InverseParent).ToList();


                    //Set List Into Cache Memory
                    //_cache.SetValue(categoryEntityList);
                }

                var model = FilterDataExist.FilterDataExistOrNot(queryStringParams.FilterData);


                if (model != null)
                {
                    //Find leaves
                    var list = TreeHelperFunctions.FindNodes(categoryEntityList, model);
                    queryResult = Get(
                                    queryStringParams.FilterExpression,
                                    queryStringParams.OrderBy,
                                    queryStringParams.PageSize,
                                    queryStringParams.PageNumber,
                                    list);
                }
                else
                {

                    queryResult = _customEntityRepository.Get(
                                    queryStringParams.FilterExpression,
                                    queryStringParams.OrderBy,
                                    queryStringParams.PageSize,
                                    queryStringParams.PageNumber,
                                    x => x.Severity,
                                    x => x.Source,
                                    x => x.Colour,
                                    x => x.DowntimeCategorySetup,
                                    x => x.DowntimeCategorySetup.DowntimeMessageCategory);

                    //To be use soon..
                    //queryResult = _customEntityRepository.GetInMemory(query,
                    //                queryStringParams.FilterExpression,
                    //                queryStringParams.OrderBy,
                    //                queryStringParams.PageSize,
                    //                queryStringParams.PageNumber);
                }

                var categoryList = categoryEntityList.Select(x => _mapper.Map<TreeModel>(x)).ToList();
                TreeHelperFunctions.UpdateCompleteName(categoryList, ScreenIds.GlobalCategoriesScreenId);

                int total = queryResult.Count;

                result = new Shared.Models.PagedResult<GlobalMessagesModel>(
                        total,
                        queryStringParams.PageNumber,
                        queryResult.List.Select(x =>
                        {
                            var model = _mapper.Map<GlobalMessagesModel>(x);
                            model.GlobalCategory = _mapper.Map<GlobalCategoryModel>(categoryList.FirstOrDefault(y => y.Id == x.GlobalCategoryId));

                            if(model.GlobalCategory != null)
                                model.GlobalCategory.Description = ILocalizationsService.CreateUniqueKey(model.GlobalCategory.Id.ToString(), ScreenIds.GlobalCategoriesScreenId);

                            model.Description = ILocalizationsService.CreateUniqueKey(x.Id.ToString(), ScreenIds.GlobalMessagesScreenId);
                            model.Severity = _mapper.Map<SeverityModel>(x.Severity);
                            model.Source = _mapper.Map<SourceModel>(x.Source);
                            model.Colour = _mapper.Map<ColourModel>(x.Colour);

                            var downtimeList = x.DowntimeCategorySetup?.DowntimeMessageCategory;

                            if(downtimeList != null)
                                model.DowntimeMessageCategory = _mapper.Map<DowntimeCategoryListModel>(downtimeList);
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
        /// Endpoint to get all active Global messages records, 
        /// on the basis of filter expression. 
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns>A list of all active Global messages</returns>
        public List<GlobalMessagesModel> GetActive(string filterExpression)
        {

            List<GlobalMessageEntity> query = new List<GlobalMessageEntity>();

            //Getting all global messages from cache memory.
            //Get List From Cache Memory 
            //var checklistInCacheMemory = _cache.GetValue<List<GlobalMessageEntity>>();

            var checklistInCacheMemory = _cache.GetGlobalMessagesList();

            //Check The List is empty or not which received from cache memory
            if (checklistInCacheMemory != null)
            {
                query = checklistInCacheMemory;
            }
            else
            {
                //If List Not Found In Cache Memory
                //Get List From Database
                query = _customEntityRepository.Get(x => x.Colour,
                                                    x => x.Source,
                                                    x => x.Severity,
                                                    x => x.GlobalCategory,
                                                    x => x.DowntimeCategorySetup,
                                                    x => x.DowntimeCategorySetup.DowntimeMessageCategory).List;

                //Set List Into Cache Memory
                //_cache.SetValue(query);
            }



            var result = _customEntityRepository.GetAllActiveInMemory(query.AsQueryable(),
                                                    filterExpression);

            return result.List.Select(x =>
            {
                var model = _mapper.Map<GlobalMessagesModel>(x);
                model.GlobalCategory = _mapper.Map<GlobalCategoryModel>(x.GlobalCategory);

                if (model.GlobalCategory != null)
                    model.GlobalCategory.Description = ILocalizationsService.CreateUniqueKey(model.GlobalCategory.Id.ToString(), ScreenIds.GlobalCategoriesScreenId);

                model.Description = ILocalizationsService.CreateUniqueKey(x.Id.ToString(), ScreenIds.GlobalMessagesScreenId);
                model.Severity = _mapper.Map<SeverityModel>(x.Severity);
                model.Source = _mapper.Map<SourceModel>(x.Source);
                model.Colour = _mapper.Map<ColourModel>(x.Colour);

                var downtimeList = x.DowntimeCategorySetup?.DowntimeMessageCategory;

                if (downtimeList != null)
                    model.DowntimeMessageCategory = _mapper.Map<DowntimeCategoryListModel>(downtimeList);
                return model;
            }).ToList();
        }

        /// <summary>
        /// Endpoint to get all active Global messages records, 
        /// on the basis of filter expression. 
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns>A list of all active Global messages</returns>
        public List<GlobalMessagesModel> GetActiveWithOutInfo(string filterExpression)
        {

            List<GlobalMessageEntity> query = new List<GlobalMessageEntity>();

            //Getting all global messages from cache memory.
            //Get List From Cache Memory 
            //var checklistInCacheMemory = _cache.GetValue<List<GlobalMessageEntity>>();

            var checklistInCacheMemory = _cache.GetGlobalMessagesList();

            //Check The List is empty or not which received from cache memory
            if (checklistInCacheMemory != null)
            {
                query = checklistInCacheMemory;
            }
            else
            {
                //If List Not Found In Cache Memory
                //Get List From Database
                query = _customEntityRepository.Get(x => x.Colour,
                                                    x => x.Source,
                                                    x => x.Severity,
                                                    x => x.GlobalCategory,
                                                    x => x.DowntimeCategorySetup,
                                                    x => x.DowntimeCategorySetup.DowntimeMessageCategory).List;

                //Set List Into Cache Memory
                //_cache.SetValue(query);
            }



            var result = _customEntityRepository.GetAllActiveInMemory(query.AsQueryable(),
                                                    filterExpression);

            return result.List.Select(x =>
            {
                var model = _mapper.Map<GlobalMessagesModel>(x);
                model.GlobalCategory = _mapper.Map<GlobalCategoryModel>(x.GlobalCategory);

                if (model.GlobalCategory != null)
                    model.GlobalCategory.Description = ILocalizationsService.CreateUniqueKey(model.GlobalCategory.Id.ToString(), ScreenIds.GlobalCategoriesScreenId);

                model.Description = ILocalizationsService.CreateUniqueKey(x.Id.ToString(), ScreenIds.GlobalMessagesScreenId);
                model.Severity = _mapper.Map<SeverityModel>(x.Severity);
                model.Source = _mapper.Map<SourceModel>(x.Source);
                model.Colour = _mapper.Map<ColourModel>(x.Colour);

                var downtimeList = x.DowntimeCategorySetup?.DowntimeMessageCategory;

                if (downtimeList != null)
                    model.DowntimeMessageCategory = _mapper.Map<DowntimeCategoryListModel>(downtimeList);
                return model;
            }).ToList();
        }

        /// <summary>
        /// Add global message with the model.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Global message add model that just added.</returns>
        public GlobalMessagesAddModel Post(GlobalMessagesAddModel model)
        {
            var query = _customCategoryRepository.Query(x => x.Id == model.GlobalCategoryId);
            var list1 = query.FirstOrDefault();
            if (list1 == null)
            {
                return null;
            }

            var globalMessages = _mapper.Map<GlobalMessageEntity>(model);

            _customEntityRepository.Insert(globalMessages);
            _customEntityRepository.SaveChanges(UserName);

            //Add key to Translation table if it not exist already
            _localizationsService.UpsertKey(globalMessages.Id.ToString(), model.Description, ScreenIds.GlobalMessagesScreenId);

            //Include severity and source
            globalMessages = _customEntityRepository.Query().Where(x => x.Id == globalMessages.Id)
                                    .Include(x => x.Severity)
                                    .Include(x => x.Source)
                                    .Include(x => x.Colour)
                                    .Include(x => x.GlobalCategory)
                                    .Include(x => x.DowntimeCategorySetup).FirstOrDefault();

            //Refresh global messages cache.
            //_cache.SetGlobalMessagesCache(globalMessages);

            return _mapper.Map<GlobalMessagesAddModel>(globalMessages);
        }

        /// <summary>
        /// Update global message with the model.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>Global message update model that just updated</returns>
        public GlobalMessagesUpdateModel Put(GlobalMessagesUpdateModel model)
        {
            var query = _customCategoryRepository.Query(x => x.Id == model.GlobalCategoryId);
            var list = query.FirstOrDefault();
            if (list == null)
            {
                return null;
            }

            var globalMessages = _mapper.Map<GlobalMessageEntity>(model);
            _customEntityRepository.Update(globalMessages);
            _customEntityRepository.SaveChanges(UserName);

            //Add key to Translation table if it not exist already
            _localizationsService.UpsertKey(globalMessages.Id.ToString(), model.Description, ScreenIds.GlobalMessagesScreenId);

            //Include severity and source
            globalMessages = _customEntityRepository.Query().Where(x => x.Id == globalMessages.Id)
                                                               .Include(x => x.Severity)
                                                               .Include(x => x.Source)
                                                               .Include(x => x.Colour)
                                                               .Include(x => x.GlobalCategory)
                                                               .Include(x => x.DowntimeCategorySetup).FirstOrDefault();

            //Refresh global messages cache.
            //_cache.SetGlobalMessagesCache(globalMessages);

            return _mapper.Map<GlobalMessagesUpdateModel>(globalMessages);
        }

        /// <summary>
        /// Delete Global message by Id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>success or not found or bad request</returns>
        public async Task<string> DeleteById(long id)
        {
            var entity = await _customEntityRepository.GetById(id);
            var query = _customMessageCatalogueMappingRepository.GetFirstOrDefault(x => x.GlobalMessageId == entity.Id);

            if (entity == null)
                return MsgKeys.ObjectNotExists;
            else if (query != null)
            {
                return MsgKeys.InvalidInputParameters;
            }
            else
            {
                entity.IsActive = false;
                _customEntityRepository.SaveChanges(UserName);

                //Include severity and source
                entity = _customEntityRepository.Query().Where(x => x.Id == entity.Id)
                                   .Include(x => x.Severity)
                                   .Include(x => x.Source)
                                   .Include(x => x.Colour)
                                   .Include(x => x.GlobalCategory)
                                   .Include(x => x.DowntimeCategorySetup).FirstOrDefault();

                //Refresh global messages cache.
                //_cache.SetGlobalMessagesCache(entity);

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
            var result = _customEntityRepository.Get(_customEntityRepository.Query(),
                                                        filterExpression,
                                                        x => x.TblTcmessageCatalogueMappings,
                                                        x => x.TblTcoutOfOrderRulesDetails,
                                                        x => x.Severity,
                                                        x => x.Source,
                                                        x => x.Colour,
                                                        x => x.GlobalCategory,
                                                        x => x.DowntimeCategorySetup);

            return MultiDelete(result.Count,
                                result.List.FindAll(x =>
                                x.TblTcmessageCatalogueMappings.Count == 0 && x.TblTcoutOfOrderRulesDetails.Count == 0));
        }

        /// <summary>
        /// Delete multiple records given in the list.
        /// </summary>
        /// <param name="total"></param>
        /// <param name="list"></param>
        /// <returns>Number of records deleted and Ids of that record in Response body.</returns>
        private CustomDeleteResponse MultiDelete(int total, List<GlobalMessageEntity> list)
        {
            list.ForEach(x => x.IsActive = false);

            _customEntityRepository.SaveChanges(UserName);

            //Refresh global messages cache.
            //list.ForEach(x =>
            //{
            //    _cache.SetGlobalMessagesCache(x);
            //});

            return new CustomDeleteResponse
            {
                Deleted = list.Count,
                Ids = list.Select(x => x.Id).ToArray(),
                Total = total
            };
        }

        /// <summary>
        /// Endpoint to delete bulk of Global messages records. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Success message or Invalid inputs</returns>
        public async Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model)
        {
            var query = _customEntityRepository.Query(x => model.Ids.Contains(x.Id))
                                                .Include(x => x.TblTcmessageCatalogueMappings)
                                                .Include(x => x.TblTcoutOfOrderRulesDetails)
                                                .Include(x => x.Source)
                                                .Include(x => x.Severity)
                                                .Include(x => x.Colour)
                                                .Include(x => x.GlobalCategory)
                                                .Include(x => x.DowntimeCategorySetup);

            var list = await query.ToListAsync();

            return MultiDelete(model.Ids.Length,
                                list.FindAll(x =>
                                x.TblTcmessageCatalogueMappings.Count == 0 && x.TblTcoutOfOrderRulesDetails.Count == 0));
        }

        /// <summary>
        /// Updates message severity and/or colour and/or message type and/or global category,
        /// of multiple global messages.
        /// </summary>
        /// <param name="model">User bulk update model object containing information to be updated.</param>
        /// <returns>Success or failure message.</returns>
        public async Task<bool> BulkUpdate(GlobalMessagesBulkUpdateModel model)
        {
            using var trans = _customEntityRepository.GetTransaction();
            try
            {
                var query = _customEntityRepository.Query(x =>
                            model.GlobalMessageIds.Contains(x.Id))
                            .Include(x => x.Severity)
                            .Include(x => x.Source)
                            .Include(x => x.GlobalCategory)
                            .Include(x => x.Colour)
                            .Include(x => x.DowntimeCategorySetup);

                var list = await query.ToListAsync();

                // Bulk update function
                BulkUpdate(model, list);

                // Commit transaction
                await trans.CommitAsync();

                return true;
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }

        }

        /// <summary>
        /// Updates message severity and/or colour and/or message type and/or global category, 
        /// of multiple global messages.
        /// </summary>
        /// <param name="model">The global messages bulk update model.</param>
        /// <param name="list">The list of global messages to be updated.</param>
        private void BulkUpdate(GlobalMessagesBulkUpdateModelBase model, List<GlobalMessageEntity> list)
        {
            list.ForEach(x =>
            {
                if (model.SeverityId != null) x.SeverityId = model.SeverityId;

                //Adding Color id
                if (model.ColourId != null) x.ColourId = model.ColourId;

                if (model.SourceId != null) x.SourceId = model.SourceId;
                if (model.GlobalCategoryId != null) x.GlobalCategoryId = (long)model.GlobalCategoryId;
                if (model.DowntimeCategorySetupId != null) x.DowntimeCategorySetupId = (long)model.DowntimeCategorySetupId;

            });

            // Save changes
            _customEntityRepository.SaveChanges(UserName);


            //Refresh global messages cache.
            //list.ForEach(x =>
            //{
            //    _cache.SetGlobalMessagesCache(x);
            //});

        }

        /// <summary>
        /// Updates message severity and/or colour and/or message type and/or global category, 
        /// of multiple global messages.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <param name="model">Global messages bulk update model object containing information to be updated.</param>
        /// <returns>Success or failure message.</returns>
        public async Task<string> BulkUpdate(GlobalMessagesBulkUpdateModelBase model, string filterExpression)
        {
            using var trans = _customEntityRepository.GetTransaction();
            try
            {
                var query = _customEntityRepository.Query()
                                                   .Include(x => x.Source)
                                                   .Include(x => x.Severity)
                                                   .Include(x => x.GlobalCategory)
                                                   .Include(x => x.Colour)
                                                   .Include(x => x.DowntimeCategorySetup);

                var result = _customEntityRepository.Get(query, filterExpression);

                if (result.List.Count > 0)
                {
                    // Bulk update function
                    BulkUpdate(model, result.List);

                    // Commit transaction
                    await trans.CommitAsync();

                }

                return MsgKeys.UpdatedSuccessfully;
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Get List of Get All Colours From Cache Memory or From Database 
        /// </summary>
        /// <returns>Get List of Colours</returns>
        public List<ColourModel> GetAllColours()
        {
            List<ColourModel> list;
            //Get List From Cache Memory
            //var checklistInCacheMemory = _cache.GetValue<List<ColourEntity>>();

            var checklistInCacheMemory = _cache.GetColourList();

            //Check The List is empty or not which received from cache memory
            if (checklistInCacheMemory != null)
            {
                //Then Convert into List<ColourModel> 
                list = checklistInCacheMemory.Select(x => _mapper.Map<ColourModel>(x)).ToList();
            }
            else
            {
                //If List Not Found In Cache Memory
                //Get List From Database
                var listofColours = _customColourRepository.Query().ToList();

                //Set List Into Cache Memory
                //_cache.SetValue(listofColours);

                //Then Convert into List<ColourModel> 
                list = listofColours.Select(x => _mapper.Map<ColourModel>(x)).ToList();
            }
            return list;
        }
    }
}