using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.Domain.Core.Repository.Impl;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Services.Helpers;
using CF.Shared.Services.Location;
using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CF.TotalCare.Api.Services.ServicePointAvailability.Impl
{
    public class ServicePointAvailabilityService: BaseService, IServicePointAvailabilityService
    {
        private readonly ICustomEntityRepository<ServicesEntity> _servicesRepository;
        private readonly ICustomEntityRepository<GlobalMessageEntity> _globalMessagesRepository;
        private readonly ILogger<ServicePointAvailabilityService> _logger;
        protected readonly IRepository<ServicePointActivationHistoryEntity> _spActivationHistoryrepository;
        protected readonly ISharedLocationsService _locations;
        private readonly IMapper _mapper;
        protected readonly IRepository<ServicePointEntity> _cfServicePointRepository;
        protected readonly IRepository<ServicePointGroupSPEntity> _cfServicePointGroupRepository;
        private readonly ICustomEntityRepository<IncommingMessageEntity> _IncommingMessageRepository;
        private readonly IDateTimeHelper _helper;
        private readonly ICustomEntityRepository<ServicesServicePointsEntity> _servicesServicePointsRepository;
        private readonly ICustomEntityRepository<TotalCareServicePointEntity> _tcServicePointsRepository;
        private readonly IRepository<WorkingScheduleEntity> _workingSchduleRepository;
        private readonly ICustomEntityRepository<ServiceDownEntity> _serviceDownRepository;
        private readonly ICustomRepository<ServicesView> _servicesViewRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServicePointUptimeService"/> class.
        /// </summary>
        /// <param name="mapper">The mapper.</param>
        /// <param name="cfContext">The cf context.</param>
        /// <param name="tcContext">The tc context.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="httpContext">The http context.</param>
        public ServicePointAvailabilityService(IMapper mapper,
                                            CFDbContext cfContext,
                                            TotalCareContext tcContext,
                                            IEventSender sender,
                                            ISharedLocationsService locations,
                                            ILogger<ServicePointAvailabilityService> logger,
                                            IHttpContextAccessor httpContext,
                                            IDateTimeHelper helper)
            : base(httpContext)
        {
            _logger = logger;
            _mapper = mapper;
            _locations = locations;
            _servicesRepository = new CustomEntityRepository<ServicesEntity>(tcContext);
            _globalMessagesRepository = new CustomEntityRepository<GlobalMessageEntity>(tcContext);
            _spActivationHistoryrepository = new GenericRepository<ServicePointActivationHistoryEntity>(cfContext);
            _cfServicePointRepository = new GenericRepository<ServicePointEntity>(cfContext);
            _cfServicePointGroupRepository = new GenericRepository<ServicePointGroupSPEntity>(cfContext);
            _IncommingMessageRepository = new CustomEntityRepository<IncommingMessageEntity>(tcContext);
            _helper = helper;
            _workingSchduleRepository = new GenericRepository<WorkingScheduleEntity>(cfContext);
            _tcServicePointsRepository = new CustomEntityRepository<TotalCareServicePointEntity>(tcContext);
            _servicesServicePointsRepository = new CustomEntityRepository<ServicesServicePointsEntity>(tcContext);
            _serviceDownRepository = new CustomEntityRepository<ServiceDownEntity>(tcContext);
            _servicesViewRepository = new CustomRepository<ServicesView>(tcContext);

            //((CustomEntityRepository<TotalCareServicePointEntity>)_tcServicePointsRepository).AfterSave = (logs) =>
            //    sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
        }

        public List<ServicePointAvailabilityModel> GetAll(ServiceUptimeRequestModel model)
        {
            List<ServicePointAvailabilityModel> result = new();

            try
            {
                var start = DateHelper.FromStringNotNull(model.FromDate);

                if (start >= DateTime.Today) return result;

                var end = DateHelper.FromStringNotNull(model.ToDate).Date.AddMinutes(1439);
                if (model.ToDate == null)
                    end = DateTime.Today.AddDays(-1);

                List<long> serviceIds = new();
                List<long> servicePointsIds = new();
                List<ServicesServicePointsEntity> servicesServicePoint = new();

                if (model.ServicePointGroupIds.Any())
                {
                    var servicePointIds = _cfServicePointGroupRepository.Query(x => model.ServicePointGroupIds.Contains(-1)
                                                                                || model.ServicePointGroupIds.Contains(x.ServicePointGroupId))
                                                                        .Select(x => (long)x.ServicePointId).ToList();

                    model.ServicePointIds = servicePointIds.Distinct().ToList();
                }

                if (model.ServiceIds.Any())
                {
                    servicesServicePoint = _servicesServicePointsRepository.Query(x => model.ServiceIds.Contains(-1)
                                                                                 || model.ServiceIds.Contains((int)x.ServicesId))
                                                                                .ToList();

                    servicePointsIds = servicesServicePoint.Select(x => x.ServicePointId).Distinct().ToList();

                    serviceIds = servicesServicePoint.Select(x => x.ServicesId).Distinct().ToList();

                    model.ServicePointIds = servicePointsIds;
                }
                else
                {
                    servicesServicePoint = _servicesServicePointsRepository.Query(x => model.ServicePointIds.Contains(-1)
                                                                                 || model.ServicePointIds.Contains((int)x.ServicePointId))
                                                                                .ToList();

                    servicePointsIds = servicesServicePoint.Select(x => x.ServicePointId).Distinct().ToList();

                    serviceIds = servicesServicePoint.Select(x => x.ServicesId).Distinct().ToList();

                    model.ServicePointIds = servicePointsIds;
                }

                var queryResult = _cfServicePointRepository.Query(x => model.ServicePointIds.Contains(x.Id))
                                                           .AsSplitQuery()
                                                           .Include(x => x.Location)
                                                                 .ThenInclude(x => x.Organization)
                                                           .Include(x => x.HolidayProfile)
                                                               .ThenInclude(x => x.Detail)
                                                           .Include(x => x.WorkingSchedule)
                                                               .ThenInclude(x => x.Detail).ToList();

                var list = queryResult.ToList();

                if (list.Count == 0) return result;

                //get all data from in comming megs
                var ServicePointsTmaErrorList = _serviceDownRepository.Query(x => serviceIds.Contains(x.ServicesId))
                                                                      .Include(x => x.GlobalMessage)
                                                                            .ThenInclude(x => x.DowntimeCategorySetup)
                                                                                    .ThenInclude(x => x.DowntimeMessageCategory).ToList();

                //Get data from activation history table
                var activationHistoriesList = _spActivationHistoryrepository.Query(x => (model.ServicePointIds.Contains(-1)
                                                                                || model.ServicePointIds.Contains(x.ServicePointId))
                                                                                && !x.CurrentState).ToList();

                //Organization filter
                if (!model.OrganizationIds.Contains(-1))
                    list = queryResult.Where(x => model.OrganizationIds.Contains((int)(x.Location?.Organization?.Id))).ToList();

                var services = _servicesViewRepository.Query(x => x.IsActive == true && serviceIds.Contains(x.Id)).ToList();

                var workingSchduleIds = services.Select(x => x.WorkingScheduleId).ToList();
                var workingSchedules = _workingSchduleRepository.Query(x => workingSchduleIds.Contains(x.Id))
                                                                .Include(x => x.Detail).ToList();

                var servicesWithWorkingSchedyle = services.Select(x =>
                {
                    var model = _mapper.Map<ServiceWithWorkingScheduleModel>(x);

                    var workingSchedule = workingSchedules.FirstOrDefault(y => y.Id == x.WorkingScheduleId);

                    if (workingSchedule != null)
                        model.WorkingSchedule = _mapper.Map<WorkingScheduleModel>(workingSchedule);

                    return model;
                }).ToList();

                List<ServicesServicePointModel> servicePointWithServices = new();

                servicePointWithServices = list.Select(x =>
                {
                    var model = _mapper.Map<ServicesServicePointModel>(x);

                    var serviceIds = servicesServicePoint.Where(y => y.ServicePointId == x.Id).Select(z => z.ServicesId).ToList();

                    model.Services = servicesWithWorkingSchedyle.Where(y => serviceIds.Contains(y.Id)).ToList();

                    return model;
                }).ToList();

                result = servicePointWithServices.Select(x =>
                {
                    ServicePointAvailabilityModel returnModel = new()
                    {
                        SubRows = new List<ServiceNameDateModel>
                        {
                           
                        }
                    };
                    returnModel.Name = x.Name;
                    returnModel.Code = x.Code;
                    returnModel.SubRows = _helper.ServicePointAvailabilityCalculation(x, ServicePointsTmaErrorList, activationHistoriesList, start,end);
                    if (!(returnModel.SubRows.Count > 0)) return null;
                    var availibility = returnModel.SubRows.Select(x => x.Availability).Sum() / returnModel.SubRows.Count;
                    if(availibility >= 0 && availibility <= 100)
                        returnModel.Availability = Math.Round((double)availibility, 2);
                    return returnModel;
                }).ToList();

                //remove minus time 
                result.RemoveAll(x => x == null);

            }
            catch (ArgumentException e)
            {
                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());
                throw;
            }
            return result;
        }

    }
}
