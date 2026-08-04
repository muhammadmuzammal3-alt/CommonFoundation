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

namespace CF.TotalCare.Api.Services.ServiceAvailability.Impl
{
    public class ServiceAvailabilityService : BaseService, IServiceAvailabilityService
    {
        private readonly ICustomEntityRepository<ServicesEntity> _servicesRepository;
        protected readonly IRepository<ServicePointEntity> _cfServicePointRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ServiceAvailabilityService> _logger;
        protected readonly IRepository<ServicePointGroupSPEntity> _cfServicePointGroupRepository;
        private readonly ICustomEntityRepository<IncommingMessageEntity> _IncommingMessageRepository;
        protected readonly IRepository<ServicePointActivationHistoryEntity> _spActivationHistoryrepository;
        private readonly IDateTimeHelper _helper;
        private readonly ICustomEntityRepository<TotalCareServicePointEntity> _tcServicePointsRepository;
        private readonly ICustomEntityRepository<ServicesServicePointsEntity> _servicesServicePointsRepository;
        private readonly IRepository<WorkingScheduleEntity> _workingSchduleRepository;
        private readonly ICustomRepository<ServicesView> _servicesViewRepository;
        private readonly ICustomEntityRepository<ServiceDownEntity> _serviceDownRepository;


        /// <summary>
        /// Initializes a new instance of the <see cref="ServicePointUptimeService"/> class.
        /// </summary>
        /// <param name="mapper">The mapper.</param>
        /// <param name="cfContext">The cf context.</param>
        /// <param name="tcContext">The tc context.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="httpContext">The http context.</param>
        public ServiceAvailabilityService(IMapper mapper,
                                            CFDbContext cfContext,
                                            TotalCareContext tcContext,
                                            IEventSender sender,
                                            ILogger<ServiceAvailabilityService> logger,
                                            IHttpContextAccessor httpContext,
                                            IDateTimeHelper helper)
            : base(httpContext)
        {
            _logger = logger;
            _mapper = mapper;
            _servicesRepository = new CustomEntityRepository<ServicesEntity>(tcContext);
            _cfServicePointRepository = new GenericRepository<ServicePointEntity>(cfContext);
            _cfServicePointGroupRepository = new GenericRepository<ServicePointGroupSPEntity>(cfContext);
            _IncommingMessageRepository = new CustomEntityRepository<IncommingMessageEntity>(tcContext);
            _spActivationHistoryrepository = new GenericRepository<ServicePointActivationHistoryEntity>(cfContext);
            _helper = helper;
            _servicesViewRepository = new CustomRepository<ServicesView>(tcContext);
            _tcServicePointsRepository = new CustomEntityRepository<TotalCareServicePointEntity>(tcContext);
            _servicesServicePointsRepository = new CustomEntityRepository<ServicesServicePointsEntity>(tcContext);
            _workingSchduleRepository = new GenericRepository<WorkingScheduleEntity>(cfContext);
            _serviceDownRepository = new CustomEntityRepository<ServiceDownEntity>(tcContext);

            //((CustomEntityRepository<TotalCareServicePointEntity>)_tcServicePointsRepository).AfterSave = (logs) =>
            //    sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
        }

        public List<ServiceAvailabilityUptimeModel> GetAll(ServiceUptimeRequestModel model)
        {
            List<ServiceAvailabilityUptimeModel> result = new();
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

                var services = _servicesViewRepository.Query(x => x.IsActive == true && serviceIds.Contains(x.Id)).ToList();

                if (services.Count == 0) return result;

                var workingSchduleIds = services.Select(x => x.WorkingScheduleId).ToList();
                workingSchduleIds = workingSchduleIds.Distinct().ToList();
                var workingSchedules = _workingSchduleRepository.Query(x => workingSchduleIds.Contains(x.Id))
                                                                .Include(x => x.Detail).ToList();

                var servicesWithWorkingSchedyle = services.Select(x =>
                {
                    var model = _mapper.Map<ServiceWithWorkingScheduleModel>(x);

                    var workingSchedule = workingSchedules.FirstOrDefault(y => y.Id == x.WorkingScheduleId);

                    if(workingSchedule != null)
                        model.WorkingSchedule = _mapper.Map<WorkingScheduleModel>(workingSchedule);

                    return model;
                }).ToList();

                var queryResult = _cfServicePointRepository.Query(x => x.IsActive == true && (model.ServicePointIds.Contains(-1) 
                                                                                        || model.ServicePointIds.Contains(x.Id)))
                                                           .AsSplitQuery()
                                                           .Include(x => x.Location)
                                                                 .ThenInclude(x => x.Organization)
                                                           .Include(x => x.HolidayProfile)
                                                               .ThenInclude(x => x.Detail)
                                                           .Include(x => x.WorkingSchedule)
                                                               .ThenInclude(x => x.Detail).ToList();

                var list = queryResult.ToList();
             
                //Organization filter
                if (!model.OrganizationIds.Contains(-1))
                    list = queryResult.Where(x => model.OrganizationIds.Contains((int)(x.Location?.Organization?.Id))).ToList();

                //get all data from in comming megs
                var ServicePointsTmaErrorList = _serviceDownRepository.Query(x => serviceIds.Contains(x.ServicesId)).ToList();

                //Get data from activation history table
                var activationHistoriesList = _spActivationHistoryrepository.Query(x => (model.ServicePointIds.Contains(-1)
                                                                                || model.ServicePointIds.Contains(x.ServicePointId))
                                                                                && !x.CurrentState).ToList();

                servicesWithWorkingSchedyle = servicesWithWorkingSchedyle.OrderBy(x => x.IsCritical).ToList();

                result = servicesWithWorkingSchedyle.Select(x =>
                {
                    var model1 = new ServiceAvailabilityUptimeModel
                    {
                        SubRows = new()
                    };
                    model1.ServiceId = x.Id;
                    if (x.IsCritical == 1) model1.ServiceName = x.ServiceName + " (Critical)";
                    else  model1.ServiceName = x.ServiceName;
                    var currentWorkingSchedule = _mapper.Map<WorkingScheduleReadModel>(x.WorkingSchedule);
                    if(currentWorkingSchedule != null)
                        model1.WorkingSchedule = currentWorkingSchedule;

                    var servicePointIDs = servicesServicePoint.Where(y => y.ServicesId == x.Id).Select(y => y.ServicePointId).ToList();
                    var servicePointsOfService = list.Where(y => servicePointIDs.Contains(y.Id)).ToList();
                    servicePointsOfService.ForEach(y =>
                    {
                        var ServicePointTmaErrorList = ServicePointsTmaErrorList.Where(z => z.ServicesId == x.Id && z.ServicePointId == y.Id).ToList();
                        var activationHistoryList = activationHistoriesList.Where(z=> z.ServicePointId == y.Id).ToList();
                        List<WorkingScheduleDetailModel> serviceWorkingSchedule = null;

                        if (x.WorkingSchedule != null)
                            serviceWorkingSchedule = x.WorkingSchedule?.Detail?.ToList();

                        var servicePoint = _helper.CalculateExpectedActualUptimeWithService(y, ServicePointTmaErrorList,
                                                                              activationHistoryList,
                                                                              serviceWorkingSchedule, start, end);
                        if(servicePoint != null)
                            model1.SubRows.Add(servicePoint);
                    });

                    model1.SubRows.RemoveAll(x => x == null);
                    var expectedTime = model1.SubRows.Select(y => TimeSpan.Parse(y.ExpectedOperationTime)).ToList();
                    var expectedSum = DateTimeHelper.SumTimeSpanList(expectedTime);

                    var actualTime = model1.SubRows.Select(y => TimeSpan.Parse(y.ActualOperationTime)).ToList();
                    var actualSum = DateTimeHelper.SumTimeSpanList(actualTime);

                    model1.ExpectedOperationTime = expectedSum.ToString();
                    model1.ActualOperationTime = actualSum.ToString();

                    model1.Uptime = Math.Round(100.0 * (actualSum / expectedSum), 2);
                    if (!(model1.Uptime >= 0)) return null;

                    return model1;
                }).ToList();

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

        /// <summary>
        /// Get Day to day report by giving service point ID
        /// </summary>
        /// <param name="model"></param>
        /// <param name="id"></param>
        /// <returns>List<UptimePerDayModel></returns>
        public List<UptimePerDayModel> GetServiceById(ServicePointUptimeRequestBaseModel model, int id)
        {
            List<UptimePerDayModel> result = new();

            try
            {
                var start = DateHelper.FromStringNotNull(model.FromDate);

                if (start >= DateTime.Today) return result;

                var end = DateHelper.FromStringNotNull(model.ToDate).Date.AddMinutes(1439);
                if (model.ToDate == null)
                    end = DateTime.Today.AddDays(-1);

                var servicesServicePoint = _servicesServicePointsRepository.Query(x => x.ServicesId == id).ToList();

                var servicePointsIds = servicesServicePoint.Select(z => z.ServicePointId).Distinct().ToList();

                var serviceIds = servicesServicePoint.Select(x => x.ServicesId).FirstOrDefault();

                var services = _servicesViewRepository.Query(x => x.IsActive == true && serviceIds == x.Id ).ToList();

                if (services.Count == 0) return result;

                var workingSchduleId = services.Select(x => x.WorkingScheduleId).FirstOrDefault();
                var workingSchedules = _workingSchduleRepository.Query(x => workingSchduleId == x.Id)
                                                                .Include(x => x.Detail).FirstOrDefault();

                var ServicePoints = _cfServicePointRepository.Query(x => servicePointsIds.Contains(x.Id))
                                                            .AsSplitQuery()
                                                            .Include(x => x.WorkingSchedule)
                                                                .ThenInclude(x => x.Detail)
                                                            .Include(x => x.HolidayProfile)
                                                                .ThenInclude(x => x.Detail)
                                                            .ToList();

                if (ServicePoints == null) return null;

                //get all data from in comming megs
                var ServicePointsTmaErrorList = _serviceDownRepository.Query(x => serviceIds == x.ServicesId).ToList();

                var activationHistoriesList = _spActivationHistoryrepository.Query(x => servicePointsIds.Contains(x.ServicePointId)
                                                                                && !x.CurrentState).ToList();
                List<WorkingScheduleDetailEntity>? serviceWorkingSchedules = null;
                if (workingSchedules != null)
                    serviceWorkingSchedules = workingSchedules.Detail.ToList();

                result = _helper.DayByDayServiceServicePointCalculation(ServicePoints, serviceWorkingSchedules,
                                                            ServicePointsTmaErrorList, activationHistoriesList, start, end);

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
        /// Get Day to day report by giving service point ID
        /// </summary>
        /// <param name="model"></param>
        /// <param name="id"></param>
        /// <returns>List<UptimePerDayModel></returns>
        public List<ServicePointServiceUptimePerDayModel> GetServicePointById(ServicePointUptimeRequestBaseModel model, int servicePointsId)
        {
            List<UptimePerDayModel> servicePointPerDay = new();

            List<ServicePointServiceUptimePerDayModel> result = new();


            try
            {
                var start = DateHelper.FromStringNotNull(model.FromDate);
                var end = DateHelper.FromStringNotNull(model.ToDate).Date.AddMinutes(1439);
                if (model.ToDate == null)
                    end = DateTime.Now;

                var servicesServicePoint = _servicesServicePointsRepository.Query(x => x.ServicePointId == servicePointsId).ToList();

                var serviceIds = servicesServicePoint.Select(x => x.ServicesId).Distinct().ToList();

                var services = _servicesViewRepository.Query(x => x.IsActive == true && serviceIds.Contains(x.Id)).ToList();

                if (services.Count == 0) return result;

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

                var singleServicePoint = _cfServicePointRepository.Query(x => x.Id == servicePointsId)
                                                            .AsSplitQuery()
                                                            .Include(x => x.WorkingSchedule)
                                                                .ThenInclude(x => x.Detail)
                                                            .Include(x => x.HolidayProfile)
                                                                .ThenInclude(x => x.Detail)
                                                            .FirstOrDefault();

                if (singleServicePoint == null) return null;

                //get all data from in comming megs
                var ServicePointsTmaErrorList = _serviceDownRepository.Query(x => serviceIds.Contains(x.ServicesId)).ToList();

                var activationHistoryList = _spActivationHistoryrepository.Query(x => x.ServicePointId == servicePointsId
                                                                                && !x.CurrentState).ToList();

                result = _helper.DayByDayServicePointServiceCalculation(singleServicePoint, servicesWithWorkingSchedyle, ServicePointsTmaErrorList,
                                                                   activationHistoryList,start, end);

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
