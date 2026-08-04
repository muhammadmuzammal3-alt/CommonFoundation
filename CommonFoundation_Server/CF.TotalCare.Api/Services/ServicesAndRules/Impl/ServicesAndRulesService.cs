using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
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
using System.Linq.Dynamic.Core;
using System.Linq.Dynamic.Core.Exceptions;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.Linq;
using CF.Domain.Core.Repository.Impl;
using CF.Shared.Models.Models;

namespace CF.TotalCare.Api.Services.ServicesAndRules.Impl
{
    public class ServicesAndRulesService: BaseService, IServicesAndRulesService
    {
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly ICustomEntityRepository<ServicesEntity> _servicesRepository;
        private readonly ICustomRepository<ServicesView> _servicesViewRepository;
        private readonly ICustomEntityRepository<ServicesServicePointsEntity> _servicesServicePointsRepository;
        private readonly ICustomEntityRepository<ServicesServicePointGroupsEntity> _servicesServicePointGroupsRepository;
        private readonly ICustomEntityRepository<ServicesRulesEntity> _servicesRulesRepository;
        private readonly ICustomEntityRepository<ServicesRulesMessageCategoriesEntity> _servicesRulesMessageCategoriesRepository;
        private readonly ICustomEntityRepository<ServicesRulesMessagesEntity> _servicesRulesMessagesRepository;
        private readonly IRepository<WorkingScheduleEntity> _workingSchduleRepository;
        protected readonly IRepository<ServicePointEntity> _cfServicePointRepository;
        protected readonly IRepository<ServicePointGroupEntity> _cfServicePointGroupRepository;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper"></param>
        /// <param name="sender"></param>
        /// <param name="cfContext"></param>
        /// <param name="context"></param>
        /// <param name="logger"></param>
        /// <param name="httpContext"></param>
        /// <param name="cache"></param>
        public ServicesAndRulesService(IMapper mapper,
                                       IEventSender sender,
                                       CFDbContext cfContext,
                                       TotalCareContext context,
                                       ILogger<ServicesAndRulesController> logger,
                                       IHttpContextAccessor httpContext) : base(httpContext)
        {
            _cfServicePointRepository = new GenericRepository<ServicePointEntity>(cfContext);
            _cfServicePointGroupRepository = new GenericRepository<ServicePointGroupEntity>(cfContext);
            _workingSchduleRepository = new GenericRepository<WorkingScheduleEntity>(cfContext);
            _servicesViewRepository = new CustomRepository<ServicesView>(context);
            _servicesRepository = new CustomEntityRepository<ServicesEntity>(context);
            _servicesServicePointsRepository = new CustomEntityRepository<ServicesServicePointsEntity>(context);
            _servicesServicePointGroupsRepository = new CustomEntityRepository<ServicesServicePointGroupsEntity>(context);
            _servicesRulesRepository = new CustomEntityRepository<ServicesRulesEntity>(context);
            _servicesRulesMessageCategoriesRepository = new CustomEntityRepository<ServicesRulesMessageCategoriesEntity>(context);
            _servicesRulesMessagesRepository = new CustomEntityRepository<ServicesRulesMessagesEntity>(context);



            ((CustomEntityRepository<ServicesEntity>)_servicesRepository).AfterSave = (logs) =>
            {
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
            };

            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Get all Services with pagination 
        /// </summary>
        /// <param name="queryStringParams"></param>
        /// <returns>all services</returns>
        public Shared.Models.PagedResult<ServicesModel> GetAll(QueryStringParams queryStringParams)
        {
            _logger.LogInformation("Get Called with params: {QueryStringParams}", queryStringParams);
            Shared.Models.PagedResult<ServicesModel> result = null;
            try
            {
                //Get all Services with pagination
                var queryResult = _servicesViewRepository.Get(queryStringParams.FilterExpression,
                                                            queryStringParams.OrderBy,
                                                            queryStringParams.PageSize,
                                                            queryStringParams.PageNumber);


                int total = queryResult.Count;

                IEnumerable<ServicesView> List = queryResult.List;

                var workingSchduleIds = List.Select(x => x.WorkingScheduleId).ToList();
                var workingSchedules = _workingSchduleRepository.Query(x => workingSchduleIds.Contains(x.Id)).ToList();
                result = new Shared.Models.PagedResult<ServicesModel>(
                        total,
                        queryStringParams.PageNumber,
                        List.Select(x =>
                        {
                           var model = _mapper.Map<ServicesModel>(x);

                            var workingSchedule = workingSchedules.FirstOrDefault(y => y.Id == x.WorkingScheduleId);

                            model.WorkingSchedule = _mapper.Map<WorkingScheduleReadModel>(workingSchedule);

                           return model;
                        }),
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
        /// Get all active services with service points to get isCreitical 
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns>List of all active Services</returns>
        public List<ServicesModel> GetActive(string filterExpression)
        {
            //Get all active services with service points to get isCreitical
            var result = _servicesRepository.GetAllActiveAsync("Id desc",
                                                            x => x.tblTCServicesServicePoints);

            return result.Result.List.Select(x =>
            {
                var model = _mapper.Map<ServicesModel>(x);

                //Assign isCritical to Service model
                model.IsCritical = x.tblTCServicesServicePoints.Select(x => x.IsCritical).FirstOrDefault();

                return model;

            }).ToList();
        }

        /// <summary>
        /// Get all active services with service points to get isCreitical 
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns>List of all active Services</returns>
        public List<IdNameModelBase> GetServices()
        {
            //Get all active services with service points to get isCreitical
            var result = _servicesViewRepository.Query(x => x.IsActive == true).ToList();

            return result.Select(x =>
            {
                var model = _mapper.Map<IdNameModelBase>(x);

                return model;

            }).ToList();
        }

        /// <summary>
        /// Insert Service
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Services Add Model</returns>
        public ServicesAddModel Post(ServicesAddModel model)
        {
            //Map to Entity
            var entity = _mapper.Map<ServicesEntity>(model);

            //Insert services
            _servicesRepository.Insert(entity);
            _servicesRepository.SaveChanges(UserName);

            //Adding servicesServicePoints
            AddServicesServicePoints(entity.Id, model.ServicePointsIds, model.IsCritical);

            //Adding serviceServicePointGroups
            AddServicesServicePointGroups(entity.Id, model.ServicePointGroupsIds, model.IsCritical);

            //Adding rules
            AddServicesRules(entity.Id, model.ServicesRules);

            //Map to Model
            return _mapper.Map<ServicesAddModel>(entity);
        }

        /// <summary>
        /// Update Service
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Services Update Model</returns>
        public ServicesUpdateModel Put(ServicesUpdateModel model)
        {
            //Map to Entity
            var entity = _mapper.Map<ServicesEntity>(model);

            //Update services
            _servicesRepository.Update(entity);
            _servicesRepository.SaveChanges(UserName);

            //Adding servicesServicePoints
            AddServicesServicePoints(entity.Id, model.ServicePointsIds, model.IsCritical);

            //Adding serviceServicePointGroups
            AddServicesServicePointGroups(entity.Id, model.ServicePointGroupsIds, model.IsCritical);

            //Adding rules
            AddServicesRules(entity.Id, model.ServicesRules);

            //Map to Model
            return _mapper.Map<ServicesUpdateModel>(entity);
        }

        /// <summary>
        /// Delete serivce by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>DeletedSuccessfully or ObjectNotExists</returns>
        public async System.Threading.Tasks.Task<string> DeleteById(long id)
        {
            //Get service by Id
            var entity = await _servicesRepository.GetById(id);

            if (entity == null)
                return MsgKeys.ObjectNotExists;
            else
            {
                //Soft delete
                entity.IsActive = false;
                _servicesRepository.SaveChanges(UserName);

                return MsgKeys.DeletedSuccessfully;
            }
        }

        /// <summary>
        /// Delete all services
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns>CustomDeleteResponse</returns>
        public CustomDeleteResponse DeleteAll(string filterExpression)
        {
            //Get all services 
            var result = _servicesRepository.Get(_servicesRepository.Query(), filterExpression);

            //Delete all
            return MultiDelete(result.Count, result.List);
        }

        /// <summary>
        /// Delete multiple records given in the list.
        /// </summary>
        /// <param name="total"></param>
        /// <param name="list"></param>
        /// <returns>Number of records deleted and Ids of that record in Response body.</returns>
        private CustomDeleteResponse MultiDelete(int total, List<ServicesEntity> list)
        {
            //Soft detele all in ,ist
            list.ForEach(x => x.IsActive = false);

            _servicesRepository.SaveChanges(UserName);

            return new CustomDeleteResponse
            {
                Deleted = list.Count,
                Ids = list.Select(x => x.Id).ToArray(),
                Total = total
            };
        }

        /// <summary>
        /// Bulk delete services
        /// </summary>
        /// <param name="model"></param>
        /// <returns>CustomDeleteResponse</returns>
        public async System.Threading.Tasks.Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model)
        {
            //Get all services according to Ids
            var query = _servicesRepository.Query(x => model.Ids.Contains(x.Id));

            //To list
            var list = await query.ToListAsync();

            //Bulk Delete
            return MultiDelete(model.Ids.Length, list);
        }

        /// <summary>
        /// Add Services Service Points
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="servicePointIds"></param>
        /// <param name="isCritical"></param>
        public void AddServicesServicePoints(long serviceId, List<long> servicePointIds, short isCritical)
        {
            _servicesServicePointsRepository.Delete(x => x.ServicesId == serviceId);

            if (servicePointIds != null)
            {
                foreach (var servicePointId in servicePointIds.Distinct().OrderBy(x => x))
                {
                    _servicesServicePointsRepository.Insert(new ServicesServicePointsEntity
                    {
                        ServicePointId = servicePointId,
                        ServicesId = serviceId,
                        IsCritical = isCritical
                    });
                }
            }

            _servicesServicePointsRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Add Services Service Point Groups
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="servicePointGroupIds"></param>
        /// <param name="isCritical"></param>
        public void AddServicesServicePointGroups(long serviceId, List<long> servicePointGroupIds, short isCritical)
        {
            _servicesServicePointGroupsRepository.Delete(x => x.ServicesId == serviceId);

            if (servicePointGroupIds != null)
            {
                foreach (var servicePointGroupId in servicePointGroupIds.Distinct().OrderBy(x => x))
                {
                    _servicesServicePointGroupsRepository.Insert(new ServicesServicePointGroupsEntity
                    {
                        ServicePointGroupId = servicePointGroupId,
                        ServicesId = serviceId,
                        IsCritical = isCritical
                    });
                }
            }

            _servicesServicePointGroupsRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Add Services Rules
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="servicesRules"></param>
        public void AddServicesRules(long serviceId, List<ServicesRulesModel> servicesRules)
        {
            _servicesRulesRepository.Delete(x => x.ServicesId == serviceId);

            if (servicesRules != null)
            {
                foreach (var servicesRule in servicesRules)
                {
                    var newRule = new ServicesRulesEntity
                    {
                        RuleName = servicesRule.RuleName,
                        Description = servicesRule.Description,
                        MessageRelation = servicesRule.MessageRelation,
                        ServicesId = serviceId
                    };
                    _servicesRulesRepository.Insert(newRule);
                    _servicesServicePointGroupsRepository.SaveChanges(UserName);

                    //Adding messages
                    AddServicesRulesMessages(newRule.Id, servicesRule.MessagesIds);

                    //Adding MessageCategories
                    AddServicesRulesMessageCategories(newRule.Id, servicesRule.MessageCategoriesIds);
                }
            }

        }

        /// <summary>
        /// Add Services Rules Messages
        /// </summary>
        /// <param name="ruleId"></param>
        /// <param name="servicesRulesMessagesIds"></param>
        public void AddServicesRulesMessages(long ruleId, List<long> servicesRulesMessagesIds)
        {
            _servicesRulesMessagesRepository.Delete(x => x.RuleId == ruleId);

            if (servicesRulesMessagesIds != null)
            {
                foreach (var servicesRulesMessageId in servicesRulesMessagesIds.Distinct().OrderBy(x => x))
                {
                    _servicesRulesMessagesRepository.Insert(new ServicesRulesMessagesEntity
                    {
                        RuleId = ruleId,
                        MessageId = servicesRulesMessageId
                    });
                }
            }

            _servicesRulesMessagesRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Add Services Rules MessageCategories
        /// </summary>
        /// <param name="ruleId"></param>
        /// <param name="servicesRulesMessageCategoriesIds"></param>
        public void AddServicesRulesMessageCategories(long ruleId, List<long> servicesRulesMessageCategoriesIds)
        {
            _servicesRulesMessageCategoriesRepository.Delete(x => x.RuleId == ruleId);

            if (servicesRulesMessageCategoriesIds != null)
            {
                foreach (var servicesRulesMessageCategoryId in servicesRulesMessageCategoriesIds.Distinct().OrderBy(x => x))
                {
                    _servicesRulesMessageCategoriesRepository.Insert(new ServicesRulesMessageCategoriesEntity
                    {
                        RuleId = ruleId,
                        MessageCategoryId = servicesRulesMessageCategoryId
                    });
                }
            }

            _servicesRulesMessageCategoriesRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Get Rules with messages and messageCategories
        /// </summary>
        /// <param name="id"></param>
        /// <returns>List of Rules</returns>
        public List<ServicesRuleModel> GetRulesById(long id)
        {
            //Get services with messages and messageCategories
            var rulesquery = _servicesRepository.Query(x => x.Id == id)
                                          .Include(x => x.tblTCServicesRules)
                                            .ThenInclude(x => x.tblTCServicesRulesMessages)  
                                                .ThenInclude(x => x.Message)
                                                      .ThenInclude(x => x.Colour)
                                          .Include(x => x.tblTCServicesRules)
                                            .ThenInclude(x => x.tblTCServicesRulesMessages)
                                                .ThenInclude(x => x.Message)
                                                    .ThenInclude(x => x.Severity)
                                         .Include(x => x.tblTCServicesRules)
                                            .ThenInclude(x => x.tblTCServicesRulesMessages)
                                                .ThenInclude(x => x.Message)
                                                    .ThenInclude(x => x.Source)
                                         .Include(x => x.tblTCServicesRules)
                                            .ThenInclude(x => x.tblTCServicesRulesMessages)
                                                .ThenInclude(x => x.Message)
                                                    .ThenInclude(x => x.GlobalCategory)
                                         .Include(x => x.tblTCServicesRules)
                                            .ThenInclude(x => x.tblTCServicesRulesMessageCategories)
                                                .ThenInclude(x => x.MessageCategory)
                                                    .ThenInclude(x => x.GlobalMessages)
                                         .FirstOrDefault();

            //To list
            var ruleslist = rulesquery.tblTCServicesRules.ToList();

            var finalRules = ruleslist.Select(x =>
              {
                  var model = _mapper.Map<ServicesRuleModel>(x);

                  //Assign Messages
                  model.Messages = _mapper.Map<List<GlobalMessagesModel>>(x.tblTCServicesRulesMessages.Select(y => y.Message).ToList());

                  //Assign MessageCategories
                  model.MessageCategories = _mapper.Map<List<GlobalCategoryModel>>(x.tblTCServicesRulesMessageCategories.Select(y => y.MessageCategory).ToList());

                  return model;
              }).ToList();

            return finalRules;
        }

        /// <summary>
        /// Get Rules with messages and messageCategories
        /// </summary>
        /// <param name="id"></param>
        /// <returns>List of Rules</returns>
        public List<ServiceRulesMessageCodesModel> GetMessageCodesOfRulesByServiceId(long id)
        {
            //Get services with messages and messageCategories
            var rulesquery = _servicesRepository.Query(x => x.Id == id)
                                          .Include(x => x.tblTCServicesRules)
                                            .ThenInclude(x => x.tblTCServicesRulesMessages)
                                                .ThenInclude(x => x.Message)
                                         .Include(x => x.tblTCServicesRules)
                                            .ThenInclude(x => x.tblTCServicesRulesMessageCategories)
                                                .ThenInclude(x => x.MessageCategory)
                                                    .ThenInclude(x => x.GlobalMessages)
                                         .FirstOrDefault();

            //To list
            var ruleslist = rulesquery.tblTCServicesRules.ToList();

            var finalRules = ruleslist.Select(x =>
            {
                var model = _mapper.Map<ServiceRulesMessageCodesModel>(x);

                //Get message code from global messages
                model.MessageCodes = x.tblTCServicesRulesMessages.Select(y => y.Message.GlobalCode).ToList();

                //Get message code from catagories global messages
                var globalMessagesCodesOfCategories = x.tblTCServicesRulesMessageCategories.Select(y => y.MessageCategory.GlobalMessages.Select(z => z.GlobalCode).ToList()).ToList();

                List<string> categoriesCodes = new();

                //Adding message codes of category's global messages
                globalMessagesCodesOfCategories.ForEach(y =>
                {
                    categoriesCodes.AddRange(y);
                });

                //Adding message codes of category's global messages
                model.MessageCodes.AddRange(categoriesCodes);

                //Removing Distinct messages codes
                model.MessageCodes = model.MessageCodes.Distinct().ToList();

                return model;
            }).ToList();

            return finalRules;
        }

        /// <summary>
        /// Get Service point by giving service id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>List Service Points</returns>
        public List<ServicePointModel> GetServicePointsById(long id)
        {
            //Get servicesServicePoint according to id
            var servicePointslist = _servicesRepository.Query(x => x.Id == id)
                                          .Select(x => x.tblTCServicesServicePoints.ToList())
                                          .FirstOrDefault();

            //Get SP ids
            var servicePointIds = servicePointslist.Select(x => x.ServicePointId).ToList();

            //Get service points 
            var servicePoints = _cfServicePointRepository.Query(x => servicePointIds.Contains(x.Id))
                                                        .Include(x => x.Location)
                                                        .ThenInclude(x => x.Address)
                                                            .ThenInclude(x => x.City)
                                                                .ThenInclude(x => x.Country)
                                                        .Include(x => x.Location)
                                                            .ThenInclude(x => x.HolidayProfile)
                                                        .Include(x => x.Location)
                                                            .ThenInclude(x => x.WorkingSchedule)
                                                        .Include(x => x.HolidayProfile)
                                                        .Include(x => x.WorkingSchedule)
                                                        .Include(x => x.InactivationReason)
                                                        .Include(x => x.Machine).ToList();

            //Map to Model
            return _mapper.Map<List<ServicePointModel>>(servicePoints);
        }

        /// <summary>
        /// Get SPG by giving service id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>List SP gruops</returns>
        public List<ServicePointGroupModel> GetServicePointGroupsById(long id)
        {
            //Get servicesServicePointGroups according to id
            var servicePointGroupslist = _servicesRepository.Query(x => x.Id == id)
                                        .Select(x => x.tblTCServicesServicePointGroups.ToList()).FirstOrDefault();
            //Get SPG ids
            var servicePointGroupIds = servicePointGroupslist.Select(x => x.ServicePointGroupId).ToList();

            //Get service point groups 
            var servicePointGroups = _cfServicePointGroupRepository.Query(x => servicePointGroupIds.Contains(x.Id)).ToList();

            //Map to Model
            return _mapper.Map<List<ServicePointGroupModel>>(servicePointGroups);
        }

        /// <summary>
        /// Get service points corresponding to service
        /// </summary>
        /// <param name="id"></param>
        /// <returns>List of Services</returns>
        public List<ServicesModel> GetServicsBySPId(long id)
        {
            //Get ServiceSP with SPs
            var services = _servicesServicePointsRepository.Query(x => x.ServicePointId == id)
                                                           .Include(x => x.Services)
                                                                .ThenInclude(x => x.tblTCServicesServicePoints)
                                                           .ToList();
            var finalServices = services.Select(x =>
            {
                var model = _mapper.Map<ServicesModel>(x.Services);

                //Assign isCritical
                model.IsCritical = x.Services.tblTCServicesServicePoints.Select(y => y.IsCritical).FirstOrDefault();

                return model;
            }).ToList();

            return finalServices;
        }
    }
}
