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
using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.Colour;
using CF.TotalCare.Api.Services.TotalCareDashboard;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CF.TotalCare.Api.Hubs.Dashboard.Impl;
using CF.Shared.Services.Constants;

namespace CF.TotalCare.Api.Services.Console.Impl
{
    public class ConsolesService : BaseService, IConsolesService
    {
        private readonly IColourService _colourService;
        private readonly ITotalCareDashboardService _totalCareDashboardService;

        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly ICustomEntityRepository<ConsoleEntity> _consoleRepository;

        private readonly ICustomEntityRepository<TotalCareConsoleServicePointGroupEntity> _SPGroupMappingRepository;
        private readonly ICustomEntityRepository<TotalCareConsoleServicePointEntity> _SPointMappingRepository;
        private readonly ICustomEntityRepository<TotalCareConsoleLocationEntity> _LocationMappingRepository;
        private readonly ICustomEntityRepository<ConsoleGlobalCategoryMappingEntity> _GCategoryMappingRepository;
        private readonly ICustomEntityRepository<ConsoleGlobalMessageMappingEntity> _GMessagesMappingRepository;
        private readonly ICustomEntityRepository<ConsoleOperationalStatusMappingEntity> _OperationalStatusMappingRepository;

        protected readonly IRepository<ServicePointEntity> _cfServicePointRepository;
        protected readonly IRepository<ServicePointGroupEntity> _cfServicePointGroupRepository;
        protected readonly IRepository<LocationEntity> _cfLocationRepository;
        protected readonly IRepository<ServicePointGroupSPEntity> _cfServicePointGroupSPRepository;

        public ConsolesService(IMapper mapper,
                               IEventSender sender,
                               CFDbContext cfContext,
                               TotalCareContext context,
                               ILogger<ConsolesController> logger,
                               IHttpContextAccessor httpContext,
                               IColourService colourService,
                               ITotalCareDashboardService totalCareDashboardService) : base(httpContext)
        {

            _cfServicePointRepository = new GenericRepository<ServicePointEntity>(cfContext);
            _cfServicePointGroupRepository = new GenericRepository<ServicePointGroupEntity>(cfContext);
            _cfLocationRepository = new GenericRepository<LocationEntity>(cfContext);
            _cfServicePointGroupSPRepository = new GenericRepository<ServicePointGroupSPEntity>(cfContext);

            _consoleRepository = new CustomEntityRepository<ConsoleEntity>(context);
            _SPGroupMappingRepository = new CustomEntityRepository<TotalCareConsoleServicePointGroupEntity>(context);
            _SPointMappingRepository = new CustomEntityRepository<TotalCareConsoleServicePointEntity>(context);
            _LocationMappingRepository = new CustomEntityRepository<TotalCareConsoleLocationEntity>(context);
            _GCategoryMappingRepository = new CustomEntityRepository<ConsoleGlobalCategoryMappingEntity>(context);
            _GMessagesMappingRepository = new CustomEntityRepository<ConsoleGlobalMessageMappingEntity>(context);
            _OperationalStatusMappingRepository = new CustomEntityRepository<ConsoleOperationalStatusMappingEntity>(context);

            ((CustomEntityRepository<ConsoleEntity>)_consoleRepository).AfterSave = (logs) =>
            {
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
            };

            _mapper = mapper;
            _logger = logger;
            _colourService = colourService;
            _totalCareDashboardService = totalCareDashboardService;

        }

        public PagedResult<ConsoleReturnModel> GetAll(QueryStringParams queryStringParams)
        {
            _logger.LogInformation("Get Called with params: {QueryStringParams}", queryStringParams);
            Shared.Models.PagedResult<ConsoleReturnModel> result = null;
            try
            {
                QueryResult<ConsoleEntity> queryResult = _consoleRepository.Get(
                                                    queryStringParams.FilterExpression,
                                                    queryStringParams.OrderBy,
                                                    queryStringParams.PageSize,
                                                    queryStringParams.PageNumber,
                                                    x => x.Colour,
                                                    x => x.ViewType,
                                                    x => x.ConsoleOpeartionalMapping);

                int total = queryResult.Count;

                IEnumerable<ConsoleEntity> List = queryResult.List;

                result = new Shared.Models.PagedResult<ConsoleReturnModel>(
                        total,
                        queryStringParams.PageNumber,
                        List.Select(x =>
                        {
                            var model = _mapper.Map<ConsoleReturnModel>(x);

                            model.OperationalStatusIds = x.ConsoleOpeartionalMapping.Where(y => y.ConsoleId == x.Id).Select(y => y.OperationalStatusId).ToList();

                            return model;

                        } ).ToList(),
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

        public ConsoleGetByIdModel GetById(int id)
        {
            //Getting console with related table.
            var queryResult = _consoleRepository.Query(x => x.Id == id)
                                                     .Include(x => x.ViewType)
                                                     .Include(x => x.Colour)
                                                     .Include(x => x.ConsoleGlobalCategoryMapping)
                                                        .ThenInclude(x => x.GlobalCategory)
                                                     .Include(x => x.ConsoleGlobalMessageMapping)
                                                        .ThenInclude(x => x.GlobalMessage)
                                                     .Include(x => x.ConsoleOpeartionalMapping)
                                                        .ThenInclude(x => x.OperationalStatus)
                                                     .Include(x => x.ConsoleServicePoints)
                                                     .Include(x => x.ConsoleServicePointsGroup)
                                                     .Include(x => x.ConsoleLocation).FirstOrDefault();

            //Also Include global category and source with global messages
            var includeGlobalCategoryAndSource = _consoleRepository.Query(x => x.Id == id)
                                                       .Include(x => x.ConsoleGlobalMessageMapping)
                                                            .ThenInclude(x => x.GlobalMessage)
                                                                .ThenInclude(x => x.GlobalCategory)
                                                        .Include(x => x.ConsoleGlobalMessageMapping)
                                                            .ThenInclude(x => x.GlobalMessage)
                                                                .ThenInclude(x => x.Source).FirstOrDefault();

            if (queryResult == null) return null;

            ConsoleGetByIdModel consoleModels = new ConsoleGetByIdModel();

            var tempCategoryList = new List<TreeModel>();

            //Adding related global categories in model.
            foreach (var item in queryResult.ConsoleGlobalCategoryMapping)
                tempCategoryList.Add(_mapper.Map<TreeModel>(item.GlobalCategory));

            TreeHelperFunctions.UpdateCompleteName(tempCategoryList, ScreenIds.GlobalCategoriesScreenId);
            consoleModels.GlobalCategory = _mapper.Map<List<GlobalCategoryModel>>(tempCategoryList);

            //Adding related global messages in model.
            foreach (var item in includeGlobalCategoryAndSource.ConsoleGlobalMessageMapping)
                consoleModels.GlobalMessage.Add(_mapper.Map<GlobalMessagesModel>(item.GlobalMessage));

            //Adding related global messages in model.
            foreach (var item in queryResult.ConsoleOpeartionalMapping)
                consoleModels.OperationalStatus.Add(_mapper.Map<OperationalStatusModel>(item.OperationalStatus));

            //Adding related Service Points in model.
            var servicePointIdsList = queryResult.ConsoleServicePoints.Select(x => x.ServicePointId);
            var listServicePoints = new List<ServicePointEntity>();
            listServicePoints.AddRange(_cfServicePointRepository.Query(x => servicePointIdsList.Contains(x.Id)).ToList());
            consoleModels.ServicePoints = _mapper.Map<List<Shared.Models.ServicePointModel>>(listServicePoints);

            //Adding related Service Point Groups in model.
            var servicePointGroupIdsList = queryResult.ConsoleServicePointsGroup.Select(x => x.ServicePointGroupId);
            var listServicePointGroups = new List<ServicePointGroupEntity>();
            listServicePointGroups.AddRange(_cfServicePointGroupRepository.Query(x => servicePointGroupIdsList.Contains(x.Id)).ToList());
            consoleModels.ServicePointGroup = _mapper.Map<List<Shared.Models.ServicePointGroupModel>>(listServicePointGroups);

            //Adding related Locations in model.
            var locationIdsList = queryResult.ConsoleLocation.Select(x => x.LocationId);
            var listLocations = new List<LocationEntity>();
            listLocations.AddRange(_cfLocationRepository.Query(x => locationIdsList.Contains(x.Id))
                                                        .Include(x => x.Address)
                                                            .ThenInclude(x => x.City)
                                                                .ThenInclude(x => x.Country)
                                                        .Include(x => x.Organization)
                                                        .Include(x => x.HolidayProfile)
                                                        .Include(x => x.WorkingSchedule)
                                                        .ToList());

            consoleModels.Location = _mapper.Map<List<Shared.Models.LocationModel>>(listLocations);

            consoleModels.Id = queryResult.Id;
            consoleModels.Name = queryResult.Name;
            consoleModels.Description = queryResult.Description;
            consoleModels.ColourId = queryResult.ColourId;
            consoleModels.ColourB = queryResult.Colour?.ColourB;
            consoleModels.AddToDashboard = queryResult.AddToDashboard;
            consoleModels.ViewType = _mapper.Map<ViewTypeModel>(queryResult.ViewType);

            return consoleModels;
        }

        public async Task<ConsoleAddModel> Create(ConsoleAddModel model)
        {
           
            var console = _mapper.Map<ConsoleEntity>(model);

            using var trans = _consoleRepository.GetTransaction();
            try
            {

                //Calculating number of Service points applied
                console.NoOfServicePointsApplied = CalculateServicePoints(model.ServicePointIds,
                                                                          model.ServicePointGroupIds,
                                                                          model.LocationIds);
                
                _consoleRepository.Insert(console);
                _consoleRepository.SaveChanges(UserName);

                //Creating relation of console with service points groups
                AddServicePointGroups(console.Id, model.ServicePointGroupIds);

                //Creating relation of console with service points
                //Adding no. of service points applied to the console
                AddServicePoints(console.Id, model.ServicePointIds);

                //Creating relation of console with Locations
                AddLocations(console.Id, model.LocationIds);

                //Creating relation of console with Global messages
                AddGlobalMessages(console.Id, model.GlobalMessageIds);

                //Creating relation of console with Global Category
                AddGlobalCategories(console.Id, model.GlobalCategoryIds);

                //Creating relation of console with Operational Status
                AddOperationalStatuses(console.Id, model.OperationalStatusIds);

                await trans.CommitAsync();

                // Signal dashboard change
                if (console.AddToDashboard)
                    await SignalDashboardChange(console.Id);
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());
                throw;
            }

            return _mapper.Map<ConsoleAddModel>(console);
        }

        private long CalculateServicePoints(List<int> servicePointIds,
                                            List<int> servicePointGroupIds,
                                            List<int> locationIds)
        {

            var finalServicePointsIdsList = new List<int>();

            //Check if servicePointGroupIds is not null
            //Check if locationIds is not null or servicePointIds
            if (servicePointGroupIds != null || locationIds != null || servicePointIds != null)
            {
                var listofServicePointFromGroupIds = _cfServicePointGroupSPRepository.Query(x => servicePointGroupIds
                                                                        .Contains(x.ServicePointGroupId))
                                                                        .Select(x => x.ServicePointId).ToList();


                finalServicePointsIdsList.AddRange(listofServicePointFromGroupIds);
                var listofServicePointFromLocationIds = _cfServicePointRepository.Query(x => locationIds.Contains(x.LocationId))
                                                            .Select(x => x.Id).ToList();

                finalServicePointsIdsList.AddRange(listofServicePointFromLocationIds);

                finalServicePointsIdsList.AddRange(servicePointIds);

                finalServicePointsIdsList = finalServicePointsIdsList.Distinct().ToList();
            }

            return finalServicePointsIdsList.Count;

        }

        public async Task<ConsoleUpdateModel> Update(ConsoleUpdateModel model)
        {

            var console = _mapper.Map<ConsoleEntity>(model);

            using var trans = _consoleRepository.GetTransaction();
            try
            {
                
                //Creating relation of console with service points groups
                AddServicePointGroups(console.Id, model.ServicePointGroupIds);

                //Creating relation of console with service points
                AddServicePoints(console.Id, model.ServicePointIds);

                //Creating relation of console with Locations
                AddLocations(console.Id, model.LocationIds);

                //Calculating number of Service points applied
                console.NoOfServicePointsApplied = CalculateServicePoints(model.ServicePointIds,
                                                                          model.ServicePointGroupIds,
                                                                          model.LocationIds);

                //Creating relation of console with Global messages
                AddGlobalMessages(console.Id, model.GlobalMessageIds);

                //Creating relation of console with Global Category
                AddGlobalCategories(console.Id, model.GlobalCategoryIds);

                //Creating relation of console with Operational Status
                AddOperationalStatuses(console.Id, model.OperationalStatusIds);

                _consoleRepository.Update(console);
                _consoleRepository.SaveChanges(UserName);

                await trans.CommitAsync();

                // Signal dashboard change
                if (console.AddToDashboard)
                    await SignalDashboardChange(console.Id);
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());
                throw;
            }

            return _mapper.Map<ConsoleUpdateModel>(console);
        }

        public async Task SignalDashboardChange(long consoleId)
        {
            // todo: Signal console change here for now, move code afterwards
            await DashboardHubService.HubContext.Clients.All.SendCoreAsync("DashboardUpdated",
                new object[]
                {
                    await _totalCareDashboardService.GetById(consoleId)
                });
        }

        public async Task<string> DeleteById(long id)
        {
            var entity = await _consoleRepository.Query(x => x.Id == id)
                                            .Include(x => x.ConsoleGlobalCategoryMapping)
                                            .Include(x => x.ConsoleGlobalMessageMapping)
                                            .Include(x => x.ConsoleLocation)
                                            .Include(x => x.ConsoleServicePoints)
                                            .Include(x => x.ConsoleServicePointsGroup).FirstOrDefaultAsync();

            if (entity == null)
            {
                return MsgKeys.ObjectNotExists;
            }
            else if (entity.ConsoleGlobalCategoryMapping.Count == 0
                    && entity.ConsoleGlobalMessageMapping.Count == 0
                    && entity.ConsoleLocation.Count == 0
                    && entity.ConsoleServicePoints.Count == 0
                    && entity.ConsoleServicePointsGroup.Count == 0)
            {
                return MsgKeys.InvalidInputParameters;
            }
            else
            {
                entity.IsActive = false;
                _consoleRepository.SaveChanges(UserName);

                return MsgKeys.DeletedSuccessfully;
            }
        }

        public CustomDeleteResponse DeleteAll(string filterExpression)
        {
            var result = _consoleRepository.Get(_consoleRepository.Query(),
                                                        filterExpression,
                                                        x => x.ConsoleGlobalCategoryMapping,
                                                        x => x.ConsoleGlobalMessageMapping,
                                                        x => x.ConsoleLocation,
                                                        x => x.ConsoleServicePoints,
                                                        x => x.ConsoleServicePointsGroup);

            return MultiDelete(result.Count,
                                result.List.FindAll(x =>
                                x.ConsoleGlobalCategoryMapping.Count == 0 
                                && x.ConsoleGlobalMessageMapping.Count == 0
                                && x.ConsoleLocation.Count == 0
                                && x.ConsoleServicePoints.Count == 0
                                && x.ConsoleServicePointsGroup.Count == 0));
        }

        private CustomDeleteResponse MultiDelete(int total, List<ConsoleEntity> list)
        {
            list.ForEach(x => x.IsActive = false);

            _consoleRepository.SaveChanges(UserName);

            return new CustomDeleteResponse
            {
                Deleted = list.Count,
                Ids = list.Select(x => x.Id).ToArray(),
                Total = total
            };
        }

        public async Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model)
        {
            var query = _consoleRepository.Query(x => model.Ids.Contains(x.Id))
                                               .Include(x => x.ConsoleGlobalCategoryMapping)
                                               .Include(x => x.ConsoleGlobalMessageMapping)
                                               .Include(x => x.ConsoleLocation)
                                               .Include(x => x.ConsoleServicePoints)
                                               .Include(x => x.ConsoleServicePointsGroup);

            var list = await query.ToListAsync();

            return MultiDelete(model.Ids.Length,
                                list.FindAll(x =>
                                x.ConsoleGlobalCategoryMapping.Count == 0
                                && x.ConsoleGlobalMessageMapping.Count == 0
                                && x.ConsoleLocation.Count == 0
                                && x.ConsoleServicePoints.Count == 0
                                && x.ConsoleServicePointsGroup.Count == 0));
        }

        public void AddServicePointGroups(long ConsoleId, List<int> servicePointGroupIds)
        {
            _SPGroupMappingRepository.Delete(x => x.ConsoleId == ConsoleId);

            if (servicePointGroupIds != null)
            {
                foreach (var item in servicePointGroupIds.Distinct().OrderBy(x => x))
                {
                    
                        _SPGroupMappingRepository.Insert(new TotalCareConsoleServicePointGroupEntity
                        {
                            ServicePointGroupId = item,
                            ConsoleId = ConsoleId
                        });
                }
            }

            _SPGroupMappingRepository.SaveChanges(UserName);
        }

        public void AddServicePoints(long ConsoleId, List<int> servicePointIds)
        {
            _SPointMappingRepository.Delete(x => x.ConsoleId == ConsoleId);

            if (servicePointIds != null)
            {
                foreach (var item in servicePointIds.Distinct().OrderBy(x => x))
                {
                    _SPointMappingRepository.Insert(new TotalCareConsoleServicePointEntity
                    {
                        ServicePointId = item,
                        ConsoleId = ConsoleId
                    });
                }
            }

            _SPointMappingRepository.SaveChanges(UserName);
        }

        public void AddLocations(long ConsoleId, List<int> LocationIds)
        {
            _LocationMappingRepository.Delete(x => x.ConsoleId == ConsoleId);

            if (LocationIds != null)
            {
                foreach (var item in LocationIds.Distinct().OrderBy(x => x))
                {
                    
                    _LocationMappingRepository.Insert(new TotalCareConsoleLocationEntity
                        {
                            LocationId = item,
                            ConsoleId = ConsoleId
                        });
                }
            }

            _LocationMappingRepository.SaveChanges(UserName);
        }

        public void AddGlobalMessages(long ConsoleId, List<long> GlobalMessagesIds)
        {
            _GMessagesMappingRepository.Delete(x => x.ConsoleId == ConsoleId);

            if (GlobalMessagesIds != null)
            {
                foreach (var item in GlobalMessagesIds.Distinct().OrderBy(x => x))
                {
                    _GMessagesMappingRepository.Insert(new ConsoleGlobalMessageMappingEntity
                        {
                            GlobalMessageId = item,
                            ConsoleId = ConsoleId
                        });
                }
            }

            _GMessagesMappingRepository.SaveChanges(UserName);
        }

        public void AddGlobalCategories(long ConsoleId, List<long> GlobalCategoryIds)
        {
            _GCategoryMappingRepository.Delete(x => x.ConsoleId == ConsoleId);

            if (GlobalCategoryIds != null)
            {
                foreach (var item in GlobalCategoryIds.Distinct().OrderBy(x => x))
                {

                  _GCategoryMappingRepository.Insert(new ConsoleGlobalCategoryMappingEntity
                        {
                            GlobalCategoryId = item,
                            ConsoleId = ConsoleId
                        });
                }
            }

            _GCategoryMappingRepository.SaveChanges(UserName);
        }

        public void AddOperationalStatuses(long ConsoleId, List<long> OperationalStatusIds)
        {
            _OperationalStatusMappingRepository.Delete(x => x.ConsoleId == ConsoleId);

            if (OperationalStatusIds != null)
            {
                foreach (var item in OperationalStatusIds.Distinct().OrderBy(x => x))
                {

                    _OperationalStatusMappingRepository.Insert(new ConsoleOperationalStatusMappingEntity
                        {
                            OperationalStatusId = item,
                            ConsoleId = ConsoleId
                        });
                }
            }

            _OperationalStatusMappingRepository.SaveChanges(UserName);
        }
    }
}
