using AutoMapper;
using CF.AssetsManager;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.Domain.Core.Repository.Impl;
using CF.Shared.Models;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using CF.Shared.Services.Location.Impl;
using CF.TotalCare.Api.Controllers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.BulidCacheMemory;
using CF.TotalCare.Api.Services.ServicePointsExtended;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.TotalCareDashboard.Impl
{
    /// <summary>
    /// The total care dashboard service.
    /// </summary>
    public class TotalCareDashboardService : BaseService, ITotalCareDashboardService
    {
        private readonly Random _random = new((int)DateTime.Now.Ticks);
        private readonly ILogger _logger;

        private readonly ICustomRepository<ConsoleEntity> _consoleRepository;
        private readonly ICustomRepository<IncommingMessageEntity> _incommingMsgsRepository;
        private readonly ICustomEntityRepository<PreferenceEntity> _preferenceRepository;

        private readonly IRepository<ServicePointEntity> _servicePointsRepository;
        private readonly IMapper _mapper;
        private readonly IStorageManager _storageManager;
        private readonly IServicePointsExtendedService _service;
        private readonly ICacheMemoryBuilder _cache;

        /// <summary>
        /// Initializes a new instance of the <see cref="TotalCareDashboardService"/> class.
        /// </summary>
        /// <param name="context">The total care database context.</param>
        /// <param name="commonContext">The common foundation database context.</param>
        public TotalCareDashboardService(TotalCareContext context, 
                                            CFDbContext commonContext, 
                                            IMapper mapper,
                                            ILogger<DashboardController> logger,
                                            IHttpContextAccessor httpContext,
                                            IStorageManager storageManager,
                                            IServicePointsExtendedService service,
                                            ICacheMemoryBuilder cache) : base(httpContext)
        {
            _preferenceRepository = new CustomEntityRepository<PreferenceEntity>(context);
            _consoleRepository = new CustomRepository<ConsoleEntity>(context);
            _incommingMsgsRepository = new CustomRepository<IncommingMessageEntity>(context);
            _servicePointsRepository = new GenericRepository<ServicePointEntity>(commonContext);
            _mapper = mapper;
            _storageManager = storageManager;
            _logger = logger;
            _service = service;
            _cache = cache;
        }

        /// <summary>
        /// Gets the console by its id.
        /// </summary>
        /// <param name="consoleId">The console id.</param>
        /// <returns>A Task.</returns>
        public async Task<TotalCareDashboardModel> GetById(long consoleId)
        {
            // Create consoles query
            var consoleQuery = _consoleRepository.Query(x => x.Id == consoleId &&
                                                        x.IsActive == true &&
                                                        x.AddToDashboard == true &&
                                                        x.ConsoleOpeartionalMapping.Count > 0)
                                                        .Include(x => x.ViewType)
                                                        .Include(x => x.Colour)
                                                        .Include(x => x.ConsoleOpeartionalMapping)
                                                        .Include(x => x.ConsoleServicePoints)
                                                        .Include(x => x.ConsoleServicePointsGroup)
                                                        .Include(x => x.ConsoleLocation);

            // Get console
            var console = await consoleQuery.FirstOrDefaultAsync();

            // Check if console exists
            if (console == null) return null;

            // Create service points query
            var servicePointQuery = _servicePointsRepository.Query(x => x.IsActive == true)
                                                                .Include(x => x.Location)
                                                                .ThenInclude(x => x.Address)
                                                                .ThenInclude(x => x.City)
                                                                .ThenInclude(x => x.Country)
                                                                .Include(x => x.Machine)
                                                                .ThenInclude(x => x.MachineImages)
                                                                .Include(x => x.ServicePointGroupSPs);

            // Get service point list
            var servicePointList = await servicePointQuery.ToListAsync();

            //Get all preferances
            var preferance = _preferenceRepository.Query(x => x.UserId == UserId && x.ConsoleId == console.Id).ToList();

            // return list of console models
            return ToModel(console, servicePointList, preferance);
        }

        /// <summary>
        /// Gets all consoles.
        /// </summary>
        /// <returns>A Task.</returns>
        public async Task<List<TotalCareDashboardModel>> GetAll()
        {
            //Get all preferances
            var preferances = _preferenceRepository.Query(x => x.UserId == UserId, x => x.OrderBy(x => x.SequenceId)).ToList();

            //Get list of console Ids corresponding to the User
            var consoleIds = preferances?.Select(x => x.ConsoleId.Value).Distinct().ToList();
            var consolesListByPrefernce = new List<ConsoleEntity>();

            var consolesList = _consoleRepository.Query(x => x.IsActive == true &&
                                                        x.AddToDashboard == true &&
                                                        x.ConsoleOpeartionalMapping.Count > 0)
                                                 .Include(x => x.Colour)
                                                 .Include(x => x.ConsoleOpeartionalMapping)
                                                 .Include(x => x.ConsoleServicePoints)
                                                 .Include(x => x.ConsoleServicePointsGroup)
                                                 .Include(x => x.ConsoleLocation).ToList();

            if (preferances != null)
            {
                //Adding console in ordering according to its sequence 
                foreach (var item in consoleIds)
                {
                    var console = consolesList.FirstOrDefault(x => x.Id == item);
                    if (console != null) consolesListByPrefernce.Add(console);
                }
            }

            // Add remaining consoles
            consolesListByPrefernce.AddRange(consolesList.Where(x => !consoleIds.Exists(y => x.Id == y)));

            // Create service points query
            var servicePointQuery = _servicePointsRepository.Query(x => x.IsActive == true)
                                                                .Include(x => x.Location)
                                                                    .ThenInclude(x => x.Address)
                                                                        .ThenInclude(x => x.City)
                                                                             .ThenInclude(x => x.Country)
                                                                .Include(x => x.Location)
                                                                    .ThenInclude(x => x.HolidayProfile)
                                                                .Include(x => x.Location)
                                                                    .ThenInclude(x => x.WorkingSchedule)
                                                                .Include(x => x.Machine)
                                                                    .ThenInclude(x => x.MachineImages)
                                                                .Include(x => x.HolidayProfile)
                                                                .Include(x => x.WorkingSchedule)
                                                                .Include(x => x.InactivationReason)
                                                                .Include(x => x.ServicePointGroupSPs);


            // Get service point list
            var servicePointList = await servicePointQuery.ToListAsync();

            // return list of console models
            return consolesListByPrefernce.Select(x => ToModel(x, servicePointList, preferances)).ToList();
        }

        /// <summary>
        /// Convert console entity to model.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <returns>A TotalCareDashboardModel.</returns>
        private TotalCareDashboardModel ToModel(ConsoleEntity entity, 
                                                List<ServicePointEntity> servicePointList,
                                                List<PreferenceEntity> preferancesList)
        {
            PreferenceEntity preferance = null;

            //Assigning view type to console if user did save preferance 
            if (preferancesList != null)
                    preferance = preferancesList?.Where(x => x.UserId == UserId && x.ConsoleId == entity.Id)?.FirstOrDefault();
            
            //Override viewType if exist
            if (preferance != null)
                if(preferance.ViewTypeId !=  null)
                     entity.ViewTypeId = preferance.ViewTypeId;

            if (entity.ConsoleServicePoints != null)
            {
                return new TotalCareDashboardModel
                {
                    ConsoleId = entity.Id,
                    ColourB = entity.Colour?.ColourB ?? string.Empty,
                    ViewTypeId = entity.ViewTypeId ?? 0,
                    ConsoleName = entity.Name,
                    ConsoleDescription = entity.Description,
                    ConsoleServicePoints = ToConsoleServicePoints(entity, servicePointList)
                };
            }
            else
            {
                return new TotalCareDashboardModel
                {
                    ConsoleId = entity.Id,
                    ColourB = entity.Colour?.ColourB ?? string.Empty,
                    ViewTypeId = entity.ViewTypeId ?? 0,
                    ConsoleName = entity.Name,
                    ConsoleDescription = entity.Description
                };
            }
        }

        /// <summary>
        /// Converts to console service points.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <returns>A list of ConsoleServicePointModels.</returns>
        private List<ConsoleServicePointModel> ToConsoleServicePoints(ConsoleEntity entity, 
                                                                        List<ServicePointEntity> servicePointList)
        {
            // If service point list is empty return empty list of console service point model
            if (servicePointList == null || servicePointList.Count == 0)
                return Array.Empty<ConsoleServicePointModel>().ToList();

            // Build service point ids list
            var spIds = entity.ConsoleServicePoints.Select(x => x.ServicePointId).ToList();

            // Build service point group ids list
            var spGroupIds = entity.ConsoleServicePointsGroup.Select(x => x.ServicePointGroupId).ToList();

            // Get service points related to service point group
            var temp1 = servicePointList.Where(x =>
                x.ServicePointGroupSPs.Select(y => y.ServicePointGroupId).ToList().Any(z => spGroupIds.Any(a => a == z)))
                .Select(b => (long)b.Id).ToList();

            // Add service points related to service point group in service point ids list
            spIds.AddRange(temp1);

            // Build location ids list
            var locIds = entity.ConsoleLocation.Select(x => x.LocationId).ToList();

            // Get service points related to location
            var temp2 = servicePointList.Where(x => locIds.Contains(x.LocationId)).Select(x => (long)x.Id).ToList();

            // Add service points related to location in service point ids list
            spIds.AddRange(temp2);

            //Getting service points data from In memory.
            //var tcServicePointsCache = _cache.GetValue<List<TotalCareServicePointEntity>>();

            var tcServicePointsCache = _cache.GetTCServicePointsList();


            var result = spIds.Distinct().Select(x =>
            {
                // Get service point entity from provided service points list
                var servicePoint = servicePointList.FirstOrDefault(y => y.Id == x);

                if (servicePoint == null)
                    return null;

                // Convert location into location model
                var locationModel = SharedLocationsService.ToModel(servicePoint.Location, 
                                    _mapper.Map<LocationModel>(servicePoint.Location));

                // Get machine images list
                var machineImages = servicePoint.Machine.MachineImages;

                // Get machine image url from storage manager
                var machineImageUrl = machineImages.Any() ? _storageManager.GetFileUrl(machineImages.FirstOrDefault().FilePath) : string.Empty;

                //assign message catalogue
                var servicePointModel = _mapper.Map<ServicePointModel>(servicePoint);

                var spEntity = tcServicePointsCache.FirstOrDefault(k => k.ServicePointId == servicePointModel.Id);
                if (spEntity == null) return null;
                servicePointModel.MessageCatalogeId = spEntity?.MessageCatalogue?.Id;
                servicePointModel.MessageCatalogue = _mapper.Map<CatalogueModel>(spEntity?.MessageCatalogue);
                var operationalStatuses = entity.ConsoleOpeartionalMapping.Select(x => x.OperationalStatusId).ToList();

                //Only add those service point whose status is in console's operational status
                if (operationalStatuses.Contains(spEntity.Status))
                    servicePointModel.Status = spEntity.Status;
                else return null;

                // Create and return service point model
                return new ConsoleServicePointModel
                {
                    ServicePoint = servicePointModel,
                    ServicePointId = servicePoint.Id,
                    OperationalStatusId = servicePointModel.Status,
                    Code = servicePoint?.Code,
                    Description = servicePoint?.Name,
                    Location = locationModel.Address.Name,
                    Longitude = locationModel.Address.Longitude,
                    Latitude = locationModel.Address.Latitude,
                    MachineImageUrl = machineImageUrl
                };
            }).ToList();

            result.RemoveAll(x => x == null);
           
            return result;
        }

        /// <summary>
        /// Gets the random operational status.
        /// </summary>
        /// <param name="consoleOpeartionalMapping">The console opeartional mapping.</param>
        /// <returns>A long.</returns>
        private long GetRandomOperationalStatus(ICollection<ConsoleOperationalStatusMappingEntity> operationalStatuses)
        {
            return operationalStatuses.ToArray()[_random.Next(0, operationalStatuses.Count)].OperationalStatusId;
        }

        /// <summary>
        /// Gets the service point detailed information.
        /// </summary>
        /// <param name="servicePointId">The service point id.</param>
        /// <returns>A Task.</returns>
        public async Task<ConsoleServicePointDetailedModel> GetSPInfo(int servicePointId)
        {
            // Build service points query
            var spQuery = _servicePointsRepository.Query(x => x.Id == servicePointId);

            // Get service point data
            var sp = await spQuery.FirstOrDefaultAsync();

            // Build query for incomming messages
            var msgsQuery = _incommingMsgsRepository.Query(x => x.ServicePointId == servicePointId)
                                                                .Include(x => x.Severity)
                                                                .Include(x => x.MessageReceived);

            // Get incomming messages for service point
            var msgsList = await msgsQuery.ToListAsync();

            // Convert to messages model list
            var msgsModelList = _mapper.Map<List<InCommingMessagesModel>>(msgsList);

            return new ConsoleServicePointDetailedModel 
            { 
                ServicePointId = servicePointId,
                OperationalStatusId = -1, // todo: get actual operational status afterwards
                Code = sp?.Code,
                Description = sp?.Name,
                PendingMessages = msgsModelList, // todo: get actual pending msgs afterwards
                AllMessages = msgsModelList // todo: get actual all msgs afterwards
            };
        }

        /// <summary>
        /// Updates the user preference.
        /// </summary>
        /// <param name="consoleId">The console id.</param>
        /// <param name="viewTypeId">The view type id.</param>
        public async Task PutPreference(long consoleId, long viewTypeId)
        {
            try
            {
                //check if preferance exist
                var totalPreferences = await _preferenceRepository.Query(x => x.UserId == UserId, x => x.OrderByDescending(x => x.SequenceId)).ToListAsync();

                //Get the max sequence id to add the incremented id in the model
                var maxSequence = totalPreferences.Select(x => x.SequenceId).FirstOrDefault();

                var preference = totalPreferences.FirstOrDefault(x => x.ConsoleId == consoleId);
                if (preference != null)
                {
                    preference.ViewTypeId = viewTypeId;
                    _preferenceRepository.Update(preference);
                }
                else
                {
                    _preferenceRepository.Insert(new PreferenceEntity
                    {
                        UserId = UserId,
                        ConsoleId = consoleId,
                        ViewTypeId = viewTypeId,
                        SequenceId = (maxSequence ?? 0) + 1
                    });
                }
                _preferenceRepository.SaveChanges(UserName);
            }
            catch (Exception e)
            {
                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Updates the consoles ordering as per user preferences.
        /// </summary>
        /// <param name="consoleIds">The console ids.</param>
        /// <returns>A string.</returns>
        public string PostOrdering(List<long> consoleIds)
        {
            //Getting all preference with current user and console ids list 
            var query = _preferenceRepository.Query(x => consoleIds.Contains((long)x.ConsoleId))
                                             .Where(x => x.UserId == UserId);

            var result = _preferenceRepository.Get(query).List;
            using (var trans = _preferenceRepository.GetTransaction())
            {
                try
                {
                    var index = 0;
                    foreach (var pref in consoleIds)
                    {
                        //find preference of the given console id
                        var prefspecific = result.FirstOrDefault(x => x.ConsoleId==pref);

                        if (prefspecific !=null)
                        {
                            //Assign index and update
                            prefspecific.SequenceId = index;
                            _preferenceRepository.Update(prefspecific);
                        }
                        else
                        {
                            _preferenceRepository.Insert(new PreferenceEntity
                            {
                                ConsoleId = pref,
                                SequenceId = index
                            }); 
                        }
                       
                        index++;
                    }

                    // Save changes
                    _preferenceRepository.SaveChanges(UserName);

                    // Commit transaction
                    trans.CommitAsync();

                    return MsgKeys.CreatedSuccessfully;
                }
                catch (Exception e)
                {
                    // Rollback transaction
                    trans.RollbackAsync();

                    // Log error
                    _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                    // Throws the exception
                    throw;
                }
            }
        }
    }
}
