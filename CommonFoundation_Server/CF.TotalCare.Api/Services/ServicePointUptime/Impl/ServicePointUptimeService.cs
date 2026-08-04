using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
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
using NodaTime;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CF.TotalCare.Api.Services.ServicePointUptime.Impl
{
    public class ServicePointUptimeService : BaseService, IServicePointUptimeService
    {
        private readonly ICustomEntityRepository<GlobalMessageEntity> _globalMessagesRepository;
        private readonly ILogger<ServicePointUptimeService> _logger;
        protected readonly IRepository<ServicePointActivationHistoryEntity> _spActivationHistoryrepository;
        protected readonly ISharedLocationsService _locations;
        private readonly IMapper _mapper;
        protected readonly IRepository<ServicePointEntity> _cfServicePointRepository;
        protected readonly IRepository<ServicePointGroupSPEntity> _cfServicePointGroupRepository;
        private readonly ICustomEntityRepository<IncommingMessageEntity> _IncommingMessageRepository;
        private readonly IDateTimeHelper _helper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServicePointUptimeService"/> class.
        /// </summary>
        /// <param name="mapper">The mapper.</param>
        /// <param name="cfContext">The cf context.</param>
        /// <param name="tcContext">The tc context.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="httpContext">The http context.</param>
        public ServicePointUptimeService(IMapper mapper,
                                            CFDbContext cfContext,
                                            TotalCareContext tcContext,
                                            IEventSender sender,
                                            ISharedLocationsService locations,
                                            ILogger<ServicePointUptimeService> logger,
                                            IHttpContextAccessor httpContext,
                                            IDateTimeHelper helper)
            : base(httpContext)
        {
            _logger = logger;
            _mapper = mapper;
            _locations = locations;
            _globalMessagesRepository = new CustomEntityRepository<GlobalMessageEntity>(tcContext);
            _spActivationHistoryrepository = new GenericRepository<ServicePointActivationHistoryEntity>(cfContext);
            _cfServicePointRepository = new GenericRepository<ServicePointEntity>(cfContext);
            _cfServicePointGroupRepository = new GenericRepository<ServicePointGroupSPEntity>(cfContext);
            _IncommingMessageRepository = new CustomEntityRepository<IncommingMessageEntity>(tcContext);
            _helper = helper;
            //((CustomEntityRepository<TotalCareServicePointEntity>)_tcServicePointsRepository).AfterSave = (logs) =>
            //    sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
        }

        public List<ServicePointUptimeModel> GetAll(ServicePointUptimeRequestModel model)
        {
            List<ServicePointUptimeModel> result = new();

            try
            {

                var start = DateHelper.FromStringNotNull(model.FromDate);

                if (start >= DateTime.Today) return result;

                var end = DateHelper.FromStringNotNull(model.ToDate).Date.AddMinutes(1439);
                if (model.ToDate == null)
                    end = DateTime.Today.AddDays(-1);

                if (model.ServicePointGroupIds.Any())
                {
                    var servicePointIds = _cfServicePointGroupRepository.Query(x => model.ServicePointGroupIds.Contains(-1) || model.ServicePointGroupIds.Contains(x.ServicePointGroupId)).Select(x => (long)x.ServicePointId).ToList();
                    model.ServicePointIds = servicePointIds.Distinct().ToList();
                }

                 var queryResult = _cfServicePointRepository.Query(x => x.IsActive == true && (model.ServicePointIds.Contains(-1) || model.ServicePointIds.Contains(x.Id)))
                                                            .AsSplitQuery()
                                                            .Include(x => x.Location)
                                                                .ThenInclude(x => x.Address)
                                                                    .ThenInclude(x => x.City)
                                                                        .ThenInclude(x => x.County)
                                                            .Include(x => x.Location)
                                                                  .ThenInclude(x =>x.Organization)
                                                            .Include(x => x.HolidayProfile)
                                                                .ThenInclude(x => x.Detail)
                                                            .Include(x => x.WorkingSchedule)
                                                                .ThenInclude(x => x.Detail).ToList();

                var list = queryResult.ToList();

                if (list.Count == 0) return result;

                //Organization filter
                if (!model.OrganizationIds.Contains(-1))
                    list = queryResult.Where(x => model.OrganizationIds.Contains((int)(x.Location?.Organization?.Id))).ToList();

                //get all data from in comming megs
                var ServicePointsTmaErrorList = _IncommingMessageRepository.Query(x => model.ServicePointIds.Contains(-1) 
                                                                           || model.ServicePointIds.Contains((int)x.ServicePointId))
                                                                            .ToList();

                //Get data from activation history table
                var activationHistoriesList = _spActivationHistoryrepository.Query(x => (model.ServicePointIds.Contains(-1) 
                                                                                || model.ServicePointIds.Contains(x.ServicePointId))
                                                                                && !x.CurrentState).ToList();

                result = list.Select(x =>
                {
                    var returnModel = _mapper.Map<ServicePointUptimeModel>(x);

                    returnModel.Location = _locations.ToAllModel(x.Location);

                    returnModel.Organization = _mapper.Map<OrganizationModel>(x.Location.Organization);

                    var ServicePointTmaErrorList = ServicePointsTmaErrorList.Where(y => y.ServicePointId == x.Id).ToList();
                    var activationHistoryList = activationHistoriesList.Where(y => y.ServicePointId == x.Id).ToList();

                    var finalModel = _helper.CalculateExpectedActualUptime(x, ServicePointTmaErrorList,
                                                                              activationHistoryList,
                                                                              start, end);
                    if (finalModel == null) return null;
                    if (TimeSpan.Parse(finalModel.ActualOperationTime) > TimeSpan.Parse(finalModel.ExpectedOperationTime)) return null;

                    returnModel.ExpectedOperationTime = finalModel.ExpectedOperationTime;
                    returnModel.ActualOperationTime = finalModel.ActualOperationTime;
                    returnModel.Uptime = Math.Round(finalModel.Uptime, 2);
                    if (!(returnModel.Uptime >= 0)) return null;
                    return returnModel;
                }).ToList();

                //remove minus time 
                result.RemoveAll(x => x == null);

                //Add final uptime row of all average uptimes
                if (result.Count > 0)
                {

                    var allUptimes = result.Select(x => x.Uptime).ToList();

                    var averageUptime = allUptimes.Sum() / allUptimes.Count;


                    result.Add(new ServicePointUptimeModel
                    {
                        Name = "",
                        Code = "",
                        ExpectedOperationTime = "",
                        ActualOperationTime = "",
                        Organization = new(),
                        Location = new(),
                        WorkingSchedule = new()
                        {
                            Name = ""
                        },
                        Uptime = Math.Round(averageUptime, 2),
                        IsAverage = true
                    });
                }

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
        public List<UptimePerDayModel> GetById(ServicePointUptimeRequestBaseModel model, int id)
        {
            List<UptimePerDayModel> result = new();

            try
            {
                var start = DateHelper.FromStringNotNull(model.FromDate);
                var end = DateHelper.FromStringNotNull(model.ToDate).Date.AddMinutes(1439);
                if (model.ToDate == null)
                    end = DateTime.Now;

                var singleServicePoint = _cfServicePointRepository.Query(x => x.Id == id)
                                                            .AsSplitQuery()
                                                            .Include(x => x.WorkingSchedule)
                                                                .ThenInclude(x => x.Detail)
                                                            .Include(x => x.HolidayProfile)
                                                                .ThenInclude(x => x.Detail)
                                                            .FirstOrDefault();

                if (singleServicePoint == null) return null;

                //get all data from in comming megs
                var ServicePointTmaErrorList = _IncommingMessageRepository.Query(x => x.ServicePointId == id).ToList();

                var activationHistoryList = _spActivationHistoryrepository.Query(x =>  x.ServicePointId == id
                                                                                && !x.CurrentState).ToList();

                result = _helper.DayByDayCalculation(singleServicePoint, ServicePointTmaErrorList, activationHistoryList, start, end);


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
        /// Get Messages by giving service point ID
        /// </summary>
        /// <param name="model"></param>
        /// <param name="id"></param>
        /// <returns>List<ServicePointUptimeMessagesModel></returns>
        public List<ServicePointUptimeMessagesModel> GetMessagesById(ServicePointUptimeRequestBaseModel model, int id)
        {
            List<ServicePointUptimeMessagesModel> result = new();

            try
            {
                var start = DateHelper.FromStringNotNull(model.FromDate);

                var end = DateHelper.FromStringNotNull(model.ToDate).Date.AddMinutes(1439);
                if (model.ToDate == null)
                    end = DateTime.Now;

                //actual end time
                var actualEnd = end;

                if (actualEnd > DateTime.Now) actualEnd = DateTime.Now;
                //get all data from in comming megs
                var ServicePointTmaErrorList = _IncommingMessageRepository.Query(x =>  x.ServicePointId == id)
                                                                           .ToList();

                if (ServicePointTmaErrorList == null) return null;

                ServicePointTmaErrorList = ServicePointTmaErrorList.Where(x => !(x.EventStarted > DateTimeHelper.ConvertToTimestamp(actualEnd)) && !(DateTimeHelper.ConvertToTimestamp(start) > x.EventStopped)).ToList();

                // 4.4 if (start date < actual start date ) then(replace start date with actual start date)
                // 4.5 if (end date > actual end date || end date == null ) then(replace end date with actual end date)
                ServicePointTmaErrorList.ForEach(x =>
                {
                    if (x.EventStarted < DateTimeHelper.ConvertToTimestamp(start))
                        x.EventStarted = DateTimeHelper.ConvertToTimestamp(start);
                    if (x.EventStopped == null || x.EventStopped > DateTimeHelper.ConvertToTimestamp(actualEnd))
                        x.EventStopped = DateTimeHelper.ConvertToTimestamp(actualEnd);
                });

                var globalMessagesIds = ServicePointTmaErrorList.Select(x => x.GlobalMessageId).ToList();

                var globalMessagesList = _globalMessagesRepository.Query(x => globalMessagesIds.Contains(x.Id))
                                                                  .Include(x => x.DowntimeCategorySetup)
                                                                        .ThenInclude(x => x.DowntimeMessageCategory).ToList();

                result = _mapper.Map<List<ServicePointUptimeMessagesModel>>(ServicePointTmaErrorList);

                result.ForEach(x =>
                {
                    x.GlobalMessageDescription = globalMessagesList.Where(y => y.Id == x.GlobalMessageId).Select(y => y.Description).FirstOrDefault();

                    x.DowntimeCategory = globalMessagesList.Where(y => y.Id == x.GlobalMessageId).Select(y => y.DowntimeCategorySetup?.DowntimeMessageCategory?.ShortDescription).FirstOrDefault();

                    x.Duration = x.DowntimeEnd.Subtract(x.DowntimeStart);
                });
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
