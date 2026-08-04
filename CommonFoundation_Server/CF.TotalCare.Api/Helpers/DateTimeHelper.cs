using AutoMapper;
using CF.Domain.Core.Entities;
using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.BulidCacheMemory;
using CF.TotalCare.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CF.TotalCare.Api.Helpers
{
    public class DateTimeHelper: IDateTimeHelper
    {
        private static readonly DateTime Epoch = new(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        private const int dayOfWeek = 7;
        private readonly IMapper _mapper;
        private readonly ICacheMemoryBuilder _cache;


        //Expected Operational Time::
        public DateTimeHelper(IMapper mapper,
                                     ICacheMemoryBuilder cache)
        {
            _mapper = mapper;
            _cache = cache;

        }
        //Main function : service point with holiday profile and working schedule, tma errors corresponding to that SP
        //and activation history corresponding to that SP
        public ServicePointUptimeBaseModel CalculateExpectedActualUptime(ServicePointEntity servicePoint, 
                                                        List<IncommingMessageEntity> tmaMessages,
                                                        List<ServicePointActivationHistoryEntity> inactivationHistory,
                                                        DateTime start, DateTime end)
        {
            ServicePointUptimeBaseModel returnModel = new();
            // 1.How to calculate Actual no of days?
            // 1.1 check the applied filter date start date and end date.
            //(start and end)
            // 1.2 check SP first activation time.
            var createdAt = UnixTimeStampToDateTime(servicePoint.CreatedAt);

            //actual end time
            var actualEnd = end;

            if (actualEnd.Date < createdAt.Date) return null;

            // 1.3 actual start date = if ( start date > first activation time of SP ) then ( start date ) else ( first activation time )
            if (start < createdAt) start = createdAt;

            if (actualEnd.Date >= DateTime.Today.Date) actualEnd = DateTime.Today.AddDays(-1).AddMinutes(1439);

            var actualDifferenceOfDays = actualEnd - start;

            // 2. How to calculate Expected Operation Time ?
            // 2.1 expected operation time = ( actual no of days  * time as per WS respective to day ) – ( time of holiday profile of Sp in actual no of days  ) )
            //2.1.1 ( actual no of days  * time as per WS respective to day )
            //2.1.1.1 : actual no of days (differenceOfDays)
            //2.1.1.2 : time as per WS respective to day
            var timeAsPerWsRespectiveToDay = ConvertWorkingScheduleToWeekly(servicePoint.WorkingSchedule.Detail.ToList());
            
            // 2.1.2 ( time of holiday profile of Sp in actual no of days  )
            var holidayProfiles = servicePoint.HolidayProfile.Detail.Select(y => UnixTimeStampToDateTime(y.Date)).ToList();
            var timeOfHolidaysOfSpInActualNumberOfDays = RemoveHolidaysFromExpectedDateTime(holidayProfiles, timeAsPerWsRespectiveToDay, start, actualEnd);
            //In case start is the created day then
            var FirstToIqnore = CheckFirstToIqnoreOrNot(timeAsPerWsRespectiveToDay, start);
            var holidayPlusFirstToIqnore = timeOfHolidaysOfSpInActualNumberOfDays + FirstToIqnore;

            //var lastTimeToIqnore = DateTimeHelper.CheckLastToIqnoreOrNot(timeAsPerWsRespectiveToDay, actualEnd);

            //2.1.1.3 ( actual no of days  * time as per WS respective to day )
            var expectedOperationTime = GetExpectedOperationalTime(timeAsPerWsRespectiveToDay, actualDifferenceOfDays, start);

            //expected operation time =
            var expectedOperationalTime = expectedOperationTime - holidayPlusFirstToIqnore;

            // 3. How to calculate SP Inactivation history list  in actual no of days ?
            // 3.1 total inactivation history time with respect to start date , end date.
            // exclude entry whose start date is greater than actual end date.
            // exclude entry whose end date is less than actual start date.
            inactivationHistory = inactivationHistory.Where(x => !(x.Since > ConvertToTimestamp(actualEnd)) && !(ConvertToTimestamp(start) > x.Until)).ToList();

            // if ( start date < actual start date ) then ( replace start date with actual start date )
            // if ( end date > actual end date || end date ==null ) then ( replace end date with actual end date ) 
            inactivationHistory.ForEach(x =>
            {
                if(x.Since < ConvertToTimestamp(start))
                {
                    x.Since = ConvertToTimestamp(start);
                }
                if (x.Until == null || x.Until > ConvertToTimestamp(actualEnd))
                    x.Until = ConvertToTimestamp(actualEnd);
            });

            // 4. How to calculate SP out of order list  in actual no of days ?
            // 4.1total out of order time with respect to start date, end date.
            // 4.2 exclude entry whose start date is greater than actual end date.
            // 4.3 exclude entry whose end date is less than actual start date.
            tmaMessages = tmaMessages.Where(x => !(x.EventStarted > ConvertToTimestamp(actualEnd)) && !(ConvertToTimestamp(start) > x.EventStopped)).ToList();

            // 4.4 if (start date < actual start date ) then(replace start date with actual start date)
            // 4.5 if (end date > actual end date || end date == null ) then(replace end date with actual end date)
            tmaMessages.ForEach(x =>
            {
                if (x.EventStarted < ConvertToTimestamp(start))
                {
                    x.EventStarted = ConvertToTimestamp(start);
                }
                if (x.EventStopped == null || x.EventStopped > ConvertToTimestamp(actualEnd))
                    x.EventStopped = ConvertToTimestamp(actualEnd);
            });

            //Actual Operational Time(Calculation)::
            var mergedList = MergeTwoLists(_mapper.Map<List<UnixTimeFromToDateModel>>(tmaMessages),
                                                            _mapper.Map<List<UnixTimeFromToDateModel>>(inactivationHistory));

            var dateTimeOverlappingRemoved = UnixTimeStampRemoveOverlapping(mergedList);

            var dateTimeList = UnixTimeStampToDateTimeList(dateTimeOverlappingRemoved);

            TimeSpan actualTime = new();
            TimeSpan timeOfHolidaysOfSpInActualTime = new();
            dateTimeList.ForEach(x =>
            {
                timeOfHolidaysOfSpInActualTime += RemoveHolidaysFromExpectedDateTime(holidayProfiles, timeAsPerWsRespectiveToDay, x.FromDate, x.ToDate);
            });

            if (dateTimeList.Count > 0)
            {
                actualTime = GetActualOperationalTime(timeAsPerWsRespectiveToDay, dateTimeList);
                actualTime -= timeOfHolidaysOfSpInActualTime;
            }

            //actualTime -= lastTimeToIqnore;

            // 5. How to calculate Actual Operation Time ?
            // 5.1 actual operation time =
            // expected operation time - ( time after removing overlapping between SP Inactivation history list  and SP out of order list )
            var actualOperationalTime = expectedOperationalTime - actualTime;

            returnModel.ExpectedOperationTime = expectedOperationalTime.ToString();

            returnModel.ActualOperationTime = actualOperationalTime.ToString();

            returnModel.Uptime = 100.0 * actualOperationalTime / expectedOperationalTime;

            return returnModel;
        }

        public ServiceAvailabilityModel CalculateExpectedActualUptimeWithService(ServicePointEntity servicePoint,
                                                        List<ServiceDownEntity> tmaMessages,
                                                        List<ServicePointActivationHistoryEntity> inactivationHistory,
                                                        List<WorkingScheduleDetailModel>? serviceWorkingSchedules,
                                                        DateTime start, DateTime end)
        {
            ServiceAvailabilityModel returnModel = new();
            var createdAt = UnixTimeStampToDateTime(servicePoint.CreatedAt);

            if (start < createdAt) start = createdAt;

            var actualEnd = end;

            if (actualEnd.Date < createdAt.Date) return null;

            if (actualEnd.Date >= DateTime.Today.Date) actualEnd = DateTime.Today.AddDays(-1).AddMinutes(1439);

            var actualDifferenceOfDays = actualEnd - start;

            var timeAsPerWsRespectiveToDay = ConvertWorkingScheduleToWeekly(servicePoint.WorkingSchedule.Detail.ToList());
            var finalworkingSchedule = timeAsPerWsRespectiveToDay;
            //Get Service working schedule
            if (serviceWorkingSchedules != null)
            {
                var serviceWorkingSchedulesEntity = _mapper.Map<List<WorkingScheduleDetailEntity>>(serviceWorkingSchedules);
                var serviceWorkingSchedule = ConvertWorkingScheduleToWeekly(serviceWorkingSchedulesEntity);

                finalworkingSchedule = MergeTwoWorkingSchedules(timeAsPerWsRespectiveToDay, serviceWorkingSchedule);
            }

            var holidayProfiles = servicePoint.HolidayProfile.Detail.Select(y => UnixTimeStampToDateTime(y.Date)).ToList();
            var timeOfHolidaysOfSpInActualNumberOfDays = RemoveHolidaysFromExpectedDateTime(holidayProfiles, finalworkingSchedule, start, actualEnd);

            var FirstToIqnore = CheckFirstToIqnoreOrNot(finalworkingSchedule, start);
            var holidayPlusFirstToIqnore = timeOfHolidaysOfSpInActualNumberOfDays + FirstToIqnore;

            var expectedOperationTime = GetExpectedOperationalTime(finalworkingSchedule, actualDifferenceOfDays, start);

            var expectedOperationalTime = expectedOperationTime - holidayPlusFirstToIqnore;

            inactivationHistory = inactivationHistory.Where(x => !(x.Since > ConvertToTimestamp(actualEnd)) && !(ConvertToTimestamp(start) > x.Until)).ToList();

            inactivationHistory.ForEach(x =>
            {
                if (x.Since < ConvertToTimestamp(start))
                {
                    x.Since = ConvertToTimestamp(start);
                }
                if (x.Until == null || x.Until > ConvertToTimestamp(actualEnd))
                    x.Until = ConvertToTimestamp(actualEnd);
            });

            tmaMessages = tmaMessages.Where(x => !(x.ServiceWentDown > actualEnd) && !(start > x.ServiceRestored)).ToList();

            tmaMessages.ForEach(x =>
            {
                if (x.ServiceWentDown < start)
                {
                    x.ServiceWentDown = start;
                }
                if (x.ServiceRestored == null || x.ServiceRestored > actualEnd)
                    x.ServiceRestored = actualEnd;
            });

            var mergedList = MergeTwoLists(_mapper.Map<List<UnixTimeFromToDateModel>>(tmaMessages),
                                                            _mapper.Map<List<UnixTimeFromToDateModel>>(inactivationHistory));

            var dateTimeOverlappingRemoved = UnixTimeStampRemoveOverlapping(mergedList);

            var dateTimeList = UnixTimeStampToDateTimeList(dateTimeOverlappingRemoved);

            TimeSpan timeOfHolidaysOfSpInActualTime = new();
            dateTimeList.ForEach(x =>
            {
                timeOfHolidaysOfSpInActualTime += RemoveHolidaysFromExpectedDateTime(holidayProfiles, finalworkingSchedule, x.FromDate, x.ToDate);
            });

            TimeSpan actualTime = new();

            if (dateTimeList.Count > 0)
            {
                actualTime = GetActualOperationalTime(finalworkingSchedule, dateTimeList);
                actualTime -= timeOfHolidaysOfSpInActualTime;
            }

            var actualOperationalTime = expectedOperationalTime - actualTime;

            returnModel.ExpectedOperationTime = expectedOperationalTime.ToString();

            returnModel.ActualOperationTime = actualOperationalTime.ToString();

            returnModel.Uptime = Math.Round(100.0 * (actualOperationalTime / expectedOperationalTime), 2);
            if (!(returnModel.Uptime >= 0)) return null;
            returnModel.WorkingSchedule = _mapper.Map<WorkingScheduleReadModel>(servicePoint.WorkingSchedule);

            returnModel.Name = servicePoint.Name;
            returnModel.Id = servicePoint.Id;
            return returnModel;
        }

        public List<UptimePerDayModel> DayByDayCalculation(ServicePointEntity x,
                                                    List<IncommingMessageEntity> ServicePointTmaErrorList,
                                                    List<ServicePointActivationHistoryEntity> activationHistoryList,
                                                    DateTime start, 
                                                    DateTime end)
        {
            List<UptimePerDayModel> result = new();

            var createdAt = UnixTimeStampToDateTime(x.CreatedAt);

            if (start < createdAt) start = createdAt;

            //actual end time
            var actualEnd = end;

            if (actualEnd.Date >= DateTime.Today.Date) actualEnd = DateTime.Today.AddDays(-1).AddMinutes(1439);

            var actualDifferenceOfDays = actualEnd - start;

            var timeAsPerWsRespectiveToDay = ConvertWorkingScheduleToWeekly(x.WorkingSchedule.Detail.ToList());

            var holidayProfiles = x.HolidayProfile.Detail.Select(y => UnixTimeStampToDateTime(y.Date)).ToList();

            activationHistoryList = activationHistoryList.Where(x => !(x.Since > ConvertToTimestamp(actualEnd)) && !(ConvertToTimestamp(start) > x.Until)).ToList();

            activationHistoryList.ForEach(x =>
            {
                if (x.Since < ConvertToTimestamp(start))
                {
                    x.Since = ConvertToTimestamp(start);
                }
                if (x.Until == null || x.Until > ConvertToTimestamp(actualEnd))
                    x.Until = ConvertToTimestamp(actualEnd);
            });

            ServicePointTmaErrorList = ServicePointTmaErrorList.Where(x => !(x.EventStarted > ConvertToTimestamp(actualEnd)) && !(ConvertToTimestamp(start) > x.EventStopped)).ToList();

            ServicePointTmaErrorList.ForEach(x =>
            {
                if (x.EventStarted < ConvertToTimestamp(start))
                {
                    x.EventStarted = ConvertToTimestamp(start);
                }
                if (x.EventStopped == null || x.EventStopped > ConvertToTimestamp(actualEnd))
                    x.EventStopped = ConvertToTimestamp(actualEnd);
            });

            //Actual Operational Time(Calculation)::
            var mergedList = MergeTwoLists(_mapper.Map<List<UnixTimeFromToDateModel>>(ServicePointTmaErrorList),
                                                            _mapper.Map<List<UnixTimeFromToDateModel>>(activationHistoryList));

            var dateTimeOverlappingRemoved = UnixTimeStampRemoveOverlapping(mergedList);

            var dateTimeList = UnixTimeStampToDateTimeList(dateTimeOverlappingRemoved);

            List<StartEndDateTimeModel> actualOperationalTimeFinalList = new();
            dateTimeList.ForEach(x =>
            {
                actualOperationalTimeFinalList.AddRange(BreakRangeToDayByDay(x.FromDate, x.ToDate));
            });

            //actualOperationalTimeFinalList = RemoveDuplicateDateTimeRecord(actualOperationalTimeFinalList, timeAsPerWsRespectiveToDay);

            var weeklyCount = timeAsPerWsRespectiveToDay.Count - 1;
            int dayCount = (int)start.DayOfWeek;
            int actualTimeIndexer = -1;
            var today = start;

            for (int i = 0; i <= actualDifferenceOfDays.Days; i++)
            {
                UptimePerDayModel recordPerDay = new();
                recordPerDay.Date = today.Date;
                var todayTemp = today;

                today = today.Date.AddDays(1);
                //Expected Operational Time (Association)::
                var todayExpected = timeAsPerWsRespectiveToDay.Where(x => x.DayInWeek.Equals(dayCount)).FirstOrDefault();

                if (dayCount == weeklyCount) dayCount = 0;
                else dayCount++;

                if (todayExpected == null) continue;

                if (IsHolidayToday(holidayProfiles, todayTemp)) continue;

                TimeSpan firstTimeToIqnore = new();
                if (todayTemp.Date == start.Date)
                    firstTimeToIqnore = CheckFirstToIqnoreOrNot(timeAsPerWsRespectiveToDay, start);

                var expectedTodayTime = todayExpected.ToDate.Subtract(todayExpected.FromDate);

                //expected operation time = 
                var expectedOperationalTime = expectedTodayTime - firstTimeToIqnore;
                recordPerDay.ExpectedOperationTime = expectedOperationalTime.ToString(@"hh\:mm\:ss");

                //Actual Operational Time(Association)::
                actualTimeIndexer++;
                TimeSpan actualTodayTime = new();
                if (actualOperationalTimeFinalList.Exists(x => x.FromDate.Date == todayTemp.Date))
                {
                    var actualToday = actualOperationalTimeFinalList.Where(x => x.FromDate.Date == todayTemp.Date).ToList();
                    actualToday.ForEach(x =>
                    {
                        actualTodayTime += CalculateActualTime(x, timeAsPerWsRespectiveToDay);

                    });
                }

                var actualOperationalTime = expectedOperationalTime - actualTodayTime;

                recordPerDay.ActualOperationTime = actualOperationalTime.ToString(@"hh\:mm\:ss");

                recordPerDay.Uptime = Math.Round(100.0 * (actualOperationalTime / expectedOperationalTime), 2);

                if (!(recordPerDay.Uptime >= 0)) continue;

                //Add to final list
                result.Add(recordPerDay);
            }
            return result;
        }

        public List<UptimePerDayModel> DayByDayServiceServicePointCalculation(List<ServicePointEntity> servicePoints,
                                                                List<WorkingScheduleDetailEntity>? serviceWorkingSchedules,
                                                                List<ServiceDownEntity> ServicePointTmaErrorList,
                                                                List<ServicePointActivationHistoryEntity> activationHistoryList,
                                                                DateTime start,
                                                                DateTime end)
        {
            List<UptimePerDayModel> result = new();

            servicePoints.ForEach(x =>
            {
                result.AddRange(DayByDayServicePointCalculation(x, serviceWorkingSchedules, ServicePointTmaErrorList,
                                                        activationHistoryList, start, end));

            });

            //merge all times of duplicate dates
            //result = RemoveDuplicateDates(result);
            result = result.OrderBy(x => x.Date).ToList();
            return result;
        }

        public List<ServiceNameDateModel> ServicePointAvailabilityCalculation(ServicesServicePointModel servicePoints,
                                                               List<ServiceDownEntity> ServicePointTmaErrorList,
                                                               List<ServicePointActivationHistoryEntity> activationHistoryList,
                                                               DateTime start,
                                                               DateTime end)
        {
            List<ServiceNameDateModel> result1 = new();
                var ServicePointEntity = _mapper.Map<ServicePointEntity>(servicePoints);
                servicePoints.Services.ForEach(y =>
                {
                    ServiceNameDateModel temp = new()
                    {
                        SubRows = new List<DatePlusReturnModel>
                        {

                        }
                    };
                    if (y.IsCritical == 1) temp.ServiceName = y.ServiceName + " (Critical)";
                    else temp.ServiceName = y.ServiceName;
                    List<WorkingScheduleDetailEntity> serviceWorkingSchedule = null;
                    if (y.WorkingSchedule != null)
                        serviceWorkingSchedule = _mapper.Map<List<WorkingScheduleDetailEntity>>(y.WorkingSchedule.Detail.ToList());

                    var ServicePointsTmaErrorList = ServicePointTmaErrorList.Where(z => z.ServicePointId == ServicePointEntity.Id && z.ServicesId == y.Id).ToList();


                    var result = DayByDayServicePointAvalibilityCalculation(ServicePointEntity, serviceWorkingSchedule,
                                                                            ServicePointsTmaErrorList, activationHistoryList, start, end);
                    if(result != null && result.Count > 0)
                    {
                        temp.SubRows.AddRange(result);
                        var availibility = temp.SubRows.Select(x => x.Availability).Sum() / temp.SubRows.Count;
                        if (availibility >= 0 && availibility <= 100)
                            temp.Availability = Math.Round((double)availibility, 2);

                        result1.Add(temp);
                    }
                });

            return result1;
        }


        public List<DatePlusReturnModel> DayByDayServicePointAvalibilityCalculation(ServicePointEntity x,
                                                                List<WorkingScheduleDetailEntity>? serviceWorkingSchedules,
                                                                List<ServiceDownEntity> ServicePointsTmaErrorList,
                                                                List<ServicePointActivationHistoryEntity> inactivationHistory,
                                                                DateTime start,
                                                                DateTime end)
        {
            List<DatePlusReturnModel> finalResult = new();

            var createdAt = UnixTimeStampToDateTime(x.CreatedAt);

            if (start < createdAt) start = createdAt;

            //actual end time
            var actualEnd = end;

            if (actualEnd.Date < createdAt.Date) return null;

            if (actualEnd.Date >= DateTime.Today.Date) actualEnd = DateTime.Today.AddDays(-1).AddMinutes(1439);

            var actualDifferenceOfDays = actualEnd - start;

            inactivationHistory = inactivationHistory.Where(x => !(x.Since > ConvertToTimestamp(actualEnd)) && !(ConvertToTimestamp(start) > x.Until)).ToList();

            inactivationHistory.ForEach(x =>
            {
                if (x.Since < ConvertToTimestamp(start))
                {
                    x.Since = ConvertToTimestamp(start);
                }
                if (x.Until == null || x.Until > ConvertToTimestamp(actualEnd))
                    x.Until = ConvertToTimestamp(actualEnd);
            });

            ServicePointsTmaErrorList = ServicePointsTmaErrorList.Where(x => !(x.ServiceWentDown > actualEnd) && !(start > x.ServiceRestored)).ToList();

            ServicePointsTmaErrorList.ForEach(x =>
            {
                if (x.ServiceWentDown < start)
                {
                    x.ServiceWentDown = start;
                }
                if (x.ServiceRestored == null || x.ServiceRestored > actualEnd)
                    x.ServiceRestored = actualEnd;
            });
            //Actual Operational Time(Calculation)::
            var mergedList = MergeTwoLists(_mapper.Map<List<UnixTimeFromToDateModel>>(ServicePointsTmaErrorList),
                                                            _mapper.Map<List<UnixTimeFromToDateModel>>(inactivationHistory));

            var dateTimeOverlappingRemoved = UnixTimeStampRemoveOverlapping(mergedList);

            var dateTimeList = UnixTimeStampToDateTimeList(dateTimeOverlappingRemoved);

            var timeAsPerWsRespectiveToDay = ConvertWorkingScheduleToWeekly(x.WorkingSchedule.Detail.ToList());
            var finalworkingSchedule = timeAsPerWsRespectiveToDay;
            //Get Service working schedule
            if (serviceWorkingSchedules != null)
            {
                var serviceWorkingSchedule = ConvertWorkingScheduleToWeekly(serviceWorkingSchedules);

                finalworkingSchedule = MergeTwoWorkingSchedules(timeAsPerWsRespectiveToDay, serviceWorkingSchedule);
            }

            List<StartEndDateTimeModel> errorsTimeFinalList = new();
            dateTimeList.ForEach(x =>
            {
                errorsTimeFinalList.AddRange(BreakRangeToDayByDay(x.FromDate, x.ToDate));
            });

            //remove info messages

            //errorsTimeFinalList = RemoveDuplicateDateTimeRecord(errorsTimeFinalList, finalworkingSchedule);

            var weeklyCount = finalworkingSchedule.Count - 1;
            int dayCount = (int)start.DayOfWeek;
            var today = start;

            for (int i = 0; i <= actualDifferenceOfDays.Days; i++)
            {
                List<ServicePointAvailibalityMessagesModel> resultList = new();
                DatePlusReturnModel subResult = new()
                {
                    SubRows = new()
                };
                subResult.Date = today.Date;
                var todayErrors = errorsTimeFinalList.Where(x => x.FromDate.Date == today.Date).ToList();

                //Expected Operational Time (Association)::
                var todayExpected = finalworkingSchedule.Where(x => x.DayInWeek.Equals(dayCount)).FirstOrDefault();

                var todayTemp = today;
                today = today.Date.AddDays(1);

                if (dayCount == weeklyCount) dayCount = 0;
                else dayCount++;

                if (todayExpected == null) continue;
                var holiday = x.HolidayProfile.Detail.Select(y => UnixTimeStampToDateTime(y.Date)).ToList();

                if (IsHolidayToday(holiday, todayTemp)) continue;

                TimeSpan firstTimeToIqnore = new();
                if (todayTemp.Date == start.Date)
                    firstTimeToIqnore = CheckFirstToIqnoreOrNot(finalworkingSchedule, start);

                var expectedTodayTime = todayExpected.ToDate.Subtract(todayExpected.FromDate);

                //expected operation time = 
                var expectedOperationalTime = expectedTodayTime - firstTimeToIqnore;

                foreach (var day in todayErrors)
                {
                    ServicePointAvailibalityMessagesModel recordPerDay = new();

                    GlobalMessageEntity globalMessage = null;
                    ServicePointsTmaErrorList.ForEach(x =>
                    {
                        if (IsHoliday(x.ServiceWentDown, (DateTime)x.ServiceRestored, day.FromDate))
                        {
                            globalMessage = x.GlobalMessage;
                        }
                    });

                    var todaysWorkingSchedule = finalworkingSchedule.Where(y => y.DayInWeek == day.DayInWeek).FirstOrDefault();
                    TimeSpan actual = new();
                    TimeSpan durationStart = new();
                    TimeSpan durationEnd = new();


                    if (day.FromDate.TimeOfDay <= todaysWorkingSchedule.FromDate && day.ToDate.TimeOfDay <= todaysWorkingSchedule.FromDate
                        || day.FromDate.TimeOfDay >= todaysWorkingSchedule.ToDate && day.ToDate.TimeOfDay >= todaysWorkingSchedule.ToDate) { }
                    else if (day.FromDate.TimeOfDay <= todaysWorkingSchedule.FromDate && day.ToDate.TimeOfDay >= todaysWorkingSchedule.ToDate)
                    {
                        actual = expectedOperationalTime;
                        durationStart = todaysWorkingSchedule.FromDate;
                        durationEnd = todaysWorkingSchedule.ToDate;
                    }
                    else if (day.FromDate.TimeOfDay <= todaysWorkingSchedule.FromDate
                            && day.ToDate.TimeOfDay <= todaysWorkingSchedule.ToDate
                            && day.ToDate.TimeOfDay >= todaysWorkingSchedule.FromDate)
                    {
                        actual = day.ToDate.TimeOfDay.Subtract(todaysWorkingSchedule.FromDate);

                        durationStart = todaysWorkingSchedule.FromDate;
                        durationEnd = day.ToDate.TimeOfDay;
                    }

                    else if (day.FromDate.TimeOfDay >= todaysWorkingSchedule.FromDate
                            && day.FromDate.TimeOfDay <= todaysWorkingSchedule.ToDate
                            && day.ToDate.TimeOfDay >= todaysWorkingSchedule.ToDate)
                    {
                        actual = todaysWorkingSchedule.ToDate.Subtract(day.FromDate.TimeOfDay);

                        durationStart = day.FromDate.TimeOfDay;
                        durationEnd = todaysWorkingSchedule.ToDate;
                    }


                    else if (day.FromDate.TimeOfDay >= todaysWorkingSchedule.FromDate
                            && day.ToDate.TimeOfDay <= todaysWorkingSchedule.ToDate)
                    {
                        actual = day.ToDate.TimeOfDay.Subtract(day.FromDate.TimeOfDay);

                        durationStart = day.FromDate.TimeOfDay;
                        durationEnd = day.ToDate.TimeOfDay;
                    }

                    if (globalMessage != null)
                    {
                        recordPerDay.GlobalMessageCode = globalMessage.GlobalCode;
                        recordPerDay.GlobalMessageDescription = globalMessage.Description;
                        recordPerDay.DowntimeCategory = globalMessage.DowntimeCategorySetup.DowntimeMessageCategory.ShortDescription;
                    }

                    recordPerDay.ServiceWentDown = day.FromDate;
                    recordPerDay.ServiceRestored = day.ToDate;

                    var duration = durationEnd.Subtract(durationStart);

                    recordPerDay.Duration = duration.ToString(@"hh\:mm\:ss");

                    var actualTime = expectedOperationalTime - actual;

                    recordPerDay.Availability = Math.Round(100.0 * (actualTime / expectedOperationalTime), 2);

                    resultList.Add(recordPerDay);
                }

                subResult.SubRows.AddRange(resultList);

                if (subResult.SubRows.Count > 0)
                {
                    var availibility = subResult.SubRows.Select(x => x.Availability).Sum() / subResult.SubRows.Count;
                    subResult.SubRows.ForEach(x => x.Availability = null);
                    if (!(availibility >= 0 && availibility <= 100)) continue;
                    subResult.Availability = Math.Round((double)availibility, 2);
                }

                finalResult.Add(subResult);
            }

            return finalResult;
        }

        public List<UptimePerDayModel> DayByDayServicePointCalculation(ServicePointEntity x,
                                                                List<WorkingScheduleDetailEntity>? serviceWorkingSchedules,
                                                                List<ServiceDownEntity> ServicePointTmaErrorList,
                                                                List<ServicePointActivationHistoryEntity> activationHistoryList,
                                                                DateTime start,
                                                                DateTime end)
        {
            List<UptimePerDayModel> result = new();

            var createdAt = UnixTimeStampToDateTime(x.CreatedAt);

            if (start < createdAt) start = createdAt;

            //actual end time
            var actualEnd = end;

            if (actualEnd.Date >= DateTime.Today.Date) actualEnd = DateTime.Today.AddDays(-1).AddMinutes(1439);

            var actualDifferenceOfDays = actualEnd - start;

            var timeAsPerWsRespectiveToDay = ConvertWorkingScheduleToWeekly(x.WorkingSchedule.Detail.ToList());
            var finalworkingSchedule = timeAsPerWsRespectiveToDay;
            //Get Service working schedule
            if (serviceWorkingSchedules != null)
            {
                var serviceWorkingSchedule = ConvertWorkingScheduleToWeekly(serviceWorkingSchedules);

                finalworkingSchedule = MergeTwoWorkingSchedules(timeAsPerWsRespectiveToDay, serviceWorkingSchedule);
            }
            var holidayProfiles = x.HolidayProfile.Detail.Select(y => UnixTimeStampToDateTime(y.Date)).ToList();

            var ServicePointsTmaErrorList = ServicePointTmaErrorList.Where(z => z.ServicePointId == x.Id).ToList();
            var activationHistoriesList = activationHistoryList.Where(z => z.ServicePointId == x.Id).ToList();

            activationHistoriesList = activationHistoriesList.Where(x => !(x.Since > ConvertToTimestamp(actualEnd)) && !(ConvertToTimestamp(start) > x.Until)).ToList();

            activationHistoriesList.ForEach(x =>
            {
                if (x.Since < ConvertToTimestamp(start))
                {
                    x.Since = ConvertToTimestamp(start);
                }
                if (x.Until == null || x.Until > ConvertToTimestamp(actualEnd))
                    x.Until = ConvertToTimestamp(actualEnd);
            });

            ServicePointsTmaErrorList = ServicePointsTmaErrorList.Where(x => !(x.ServiceWentDown > actualEnd) && !(start > x.ServiceRestored)).ToList();

            ServicePointsTmaErrorList.ForEach(x =>
            {
                if (x.ServiceWentDown < start)
                {
                    x.ServiceWentDown = start;
                }
                if (x.ServiceRestored == null || x.ServiceRestored > actualEnd)
                    x.ServiceRestored = actualEnd;
            });

            //Actual Operational Time(Calculation)::
            var mergedList = MergeTwoLists(_mapper.Map<List<UnixTimeFromToDateModel>>(ServicePointsTmaErrorList),
                                                            _mapper.Map<List<UnixTimeFromToDateModel>>(activationHistoriesList));

            var dateTimeOverlappingRemoved = UnixTimeStampRemoveOverlapping(mergedList);

            var dateTimeList = UnixTimeStampToDateTimeList(dateTimeOverlappingRemoved);

            List<StartEndDateTimeModel> actualOperationalTimeFinalList = new();
            dateTimeList.ForEach(x =>
            {
                actualOperationalTimeFinalList.AddRange(BreakRangeToDayByDay(x.FromDate, x.ToDate));
            });

            //actualOperationalTimeFinalList = RemoveDuplicateDateTimeRecord(actualOperationalTimeFinalList, finalworkingSchedule);

            var weeklyCount = finalworkingSchedule.Count - 1;
            int dayCount = (int)start.DayOfWeek;
            int actualTimeIndexer = -1;
            var today = start;

            for (int i = 0; i <= actualDifferenceOfDays.Days; i++)
            {
                UptimePerDayModel recordPerDay = new();
                recordPerDay.Date = today.Date;
                var todayTemp = today;

                today = today.Date.AddDays(1);
                //Expected Operational Time (Association)::
                var todayExpected = finalworkingSchedule.Where(x => x.DayInWeek.Equals(dayCount)).FirstOrDefault();

                if (dayCount == weeklyCount) dayCount = 0;
                else dayCount++;

                if (todayExpected == null) continue;

                if (IsHolidayToday(holidayProfiles, todayTemp)) continue;

                TimeSpan firstTimeToIqnore = new();
                if (todayTemp.Date == start.Date)
                    firstTimeToIqnore = CheckFirstToIqnoreOrNot(finalworkingSchedule, start);

                var expectedTodayTime = todayExpected.ToDate.Subtract(todayExpected.FromDate);

                //expected operation time = 
                var expectedOperationalTime = expectedTodayTime - firstTimeToIqnore;
                recordPerDay.ExpectedOperationTime = expectedOperationalTime.ToString(@"hh\:mm\:ss");

                //Actual Operational Time(Association)::
                actualTimeIndexer++;
                TimeSpan actualTodayTime = new();
                if (actualOperationalTimeFinalList.Exists(x => x.FromDate.Date == todayTemp.Date))
                {
                    var actualToday = actualOperationalTimeFinalList.Where(x => x.FromDate.Date == todayTemp.Date).ToList();
                    actualToday.ForEach(x =>
                    {
                        actualTodayTime += CalculateActualTime(x, finalworkingSchedule);
                    });
                }

                var actualOperationalTime = expectedOperationalTime - actualTodayTime;

                recordPerDay.ActualOperationTime = actualOperationalTime.ToString(@"hh\:mm\:ss");

                recordPerDay.Uptime = Math.Round(100.0 * (actualOperationalTime / expectedOperationalTime), 2);
                recordPerDay.Code = x.Name;
                if (!(recordPerDay.Uptime >= 0)) continue;

                //Add to final list
                result.Add(recordPerDay);
            }

            return result;
        }

        public List<ServicePointServiceUptimePerDayModel> DayByDayServicePointServiceCalculation(ServicePointEntity servicePoints,
                                                               List<ServiceWithWorkingScheduleModel> services,
                                                               List<ServiceDownEntity> ServicePointTmaErrorList,
                                                               List<ServicePointActivationHistoryEntity> activationHistoryList,
                                                               DateTime start,
                                                               DateTime end)
        {
            List<ServicePointServiceUptimePerDayModel> result = new();

            var createdAt = UnixTimeStampToDateTime(servicePoints.CreatedAt);

            if (start < createdAt) start = createdAt;
            var today = start;

            //actual end time
            var actualEnd = end;

            if (actualEnd.Date >= DateTime.Today.Date) actualEnd = DateTime.Today.AddDays(-1).AddMinutes(1439);

            var actualDifferenceOfDays = actualEnd - start;

            var weeklyCount = dayOfWeek-1;

            int dayCount = (int)start.DayOfWeek;

            for (int i = 0; i <= actualDifferenceOfDays.Days; i++)
            {
                List<ServiceUptimePerDayModel> result1 = new();

                ServicePointServiceUptimePerDayModel model = new()
                {
                    SubRows = new()
                };

                var todayTemp = today;

                today = today.Date.AddDays(1);
                
                services.ForEach(x =>
                {
                    List<WorkingScheduleDetailEntity> serviceWorkingSchedule = null;

                    if (x.WorkingSchedule != null)
                        serviceWorkingSchedule = _mapper.Map<List<WorkingScheduleDetailEntity>>(x.WorkingSchedule.Detail.ToList());

                    var timeAsPerWsRespectiveToDay = ConvertWorkingScheduleToWeekly(servicePoints.WorkingSchedule.Detail.ToList());
                    var finalworkingSchedule = timeAsPerWsRespectiveToDay;

                    //Get Service working schedule
                    if (serviceWorkingSchedule != null)
                    {
                        var serviceWorkingScheduleWeekly = ConvertWorkingScheduleToWeekly(serviceWorkingSchedule);

                        finalworkingSchedule = MergeTwoWorkingSchedules(timeAsPerWsRespectiveToDay, serviceWorkingScheduleWeekly);
                    }
                    var holidayProfiles = servicePoints.HolidayProfile.Detail.Select(y => UnixTimeStampToDateTime(y.Date)).ToList();

                    var ServicePointsTmaErrorList = ServicePointTmaErrorList.Where(z => z.ServicePointId == servicePoints.Id && z.ServicesId == x.Id).ToList();
                    var activationHistoriesList = activationHistoryList.Where(z => z.ServicePointId == servicePoints.Id).ToList();

                    activationHistoriesList = activationHistoriesList.Where(x => !(x.Since > ConvertToTimestamp(actualEnd)) && !(ConvertToTimestamp(start) > x.Until)).ToList();

                    activationHistoriesList.ForEach(x =>
                    {
                        if (x.Since < ConvertToTimestamp(start))
                        {
                            x.Since = ConvertToTimestamp(start);
                        }
                        if (x.Until == null || x.Until > ConvertToTimestamp(actualEnd))
                            x.Until = ConvertToTimestamp(actualEnd);
                    });

                    ServicePointsTmaErrorList = ServicePointsTmaErrorList.Where(x => !(x.ServiceWentDown > actualEnd) && !(start > x.ServiceRestored)).ToList();

                    ServicePointsTmaErrorList.ForEach(x =>
                    {
                        if (x.ServiceWentDown < start)
                        {
                            x.ServiceWentDown = start;
                        }
                        if (x.ServiceRestored == null || x.ServiceRestored > actualEnd)
                            x.ServiceRestored = actualEnd;
                    });

                    //Actual Operational Time(Calculation)::
                    var mergedList = MergeTwoLists(_mapper.Map<List<UnixTimeFromToDateModel>>(ServicePointsTmaErrorList),
                                                                    _mapper.Map<List<UnixTimeFromToDateModel>>(activationHistoriesList));

                    var dateTimeOverlappingRemoved = UnixTimeStampRemoveOverlapping(mergedList);

                    var dateTimeList = UnixTimeStampToDateTimeList(dateTimeOverlappingRemoved);

                    List<StartEndDateTimeModel> actualOperationalTimeFinalList = new();
                    dateTimeList.ForEach(x =>
                    {
                        actualOperationalTimeFinalList.AddRange(BreakRangeToDayByDay(x.FromDate, x.ToDate));
                    });

                    //actualOperationalTimeFinalList = RemoveDuplicateDateTimeRecord(actualOperationalTimeFinalList, finalworkingSchedule);

                    ServiceUptimePerDayModel recordPerDay = new();
                    //Expected Operational Time (Association)::
                    var todayExpected = finalworkingSchedule.Where(x => x.DayInWeek.Equals(dayCount)).FirstOrDefault();

                    if (todayExpected != null)
                    {
                        if (!IsHolidayToday(holidayProfiles, todayTemp))
                        {

                            TimeSpan firstTimeToIqnore = new();
                            if (todayTemp.Date == start.Date)
                                firstTimeToIqnore = CheckFirstToIqnoreOrNot(finalworkingSchedule, start);

                            var expectedTodayTime = todayExpected.ToDate.Subtract(todayExpected.FromDate);

                            //expected operation time = 
                            var expectedOperationalTime = expectedTodayTime - firstTimeToIqnore;
                            recordPerDay.ExpectedOperationTime = expectedOperationalTime.ToString(@"hh\:mm\:ss");

                            //Actual Operational Time(Association)::
                            TimeSpan actualTodayTime = new();
                            if (actualOperationalTimeFinalList.Exists(x => x.FromDate.Date == todayTemp.Date))
                            {
                                var actualToday = actualOperationalTimeFinalList.Where(x => x.FromDate.Date == todayTemp.Date).ToList();
                                actualToday.ForEach(x =>
                                {
                                    actualTodayTime += CalculateActualTime(x, finalworkingSchedule);
                                });
                            }

                            var actualOperationalTime = expectedOperationalTime - actualTodayTime;

                            recordPerDay.ActualOperationTime = actualOperationalTime.ToString(@"hh\:mm\:ss");

                            recordPerDay.Uptime = Math.Round(100.0 * (actualOperationalTime / expectedOperationalTime), 2);
                            recordPerDay.ServiceName = x.ServiceName;
                            if (recordPerDay.Uptime >= 0)
                            {
                                //Add to final list
                                result1.Add(recordPerDay);
                            }
                        }
                    }
                });
                if (dayCount == weeklyCount) dayCount = 0;
                else dayCount++;
                model.Date = todayTemp.Date;
                model.SubRows.AddRange(result1);
                model.SubRows.RemoveAll(y => y == null);

                if(model.SubRows.Count > 0)
                    result.Add(model);
            }

            return result;
        }

        public static TimeSpan CheckFirstToIqnoreOrNot(List<StartEndTimeSpanModel> timeAsPerWsRespectiveToDay, DateTime start)
        {
            var createdAtDayOfWeek = (int)start.DayOfWeek;

            TimeSpan iqnoreTime = new();
            if (timeAsPerWsRespectiveToDay.Exists(y => y.DayInWeek == createdAtDayOfWeek))
            {
                var createdDay = timeAsPerWsRespectiveToDay.Where(y => y.DayInWeek == createdAtDayOfWeek).FirstOrDefault();
                TimeSpan startTime = new(start.Hour, start.Minute, start.Second);
                if (startTime > createdDay.ToDate)
                {
                    iqnoreTime = createdDay.ToDate.Subtract(createdDay.FromDate);
                }
                else if(createdDay.FromDate < startTime && startTime < createdDay.ToDate && startTime != TimeSpan.Zero)
                {
                    iqnoreTime = startTime - createdDay.FromDate;
                }
            }

            return iqnoreTime;
        }

        public static TimeSpan CheckLastToIqnoreOrNot(List<StartEndTimeSpanModel> timeAsPerWsRespectiveToDay, DateTime end)
        {
            var endedAtDayOfWeek = (int)end.DayOfWeek;

            TimeSpan iqnoreTime = new();
            if (timeAsPerWsRespectiveToDay.Exists(y => y.DayInWeek == endedAtDayOfWeek))
            {
                var endedDay = timeAsPerWsRespectiveToDay.Where(y => y.DayInWeek == endedAtDayOfWeek).FirstOrDefault();
                TimeSpan endTime = new(end.Hour, end.Minute, end.Second);
                if (endTime < endedDay.FromDate)
                {
                    iqnoreTime = endedDay.ToDate.Subtract(endedDay.FromDate);
                }
                else if (endedDay.FromDate < endTime && endTime < endedDay.ToDate && endTime != TimeSpan.Zero)
                {
                    iqnoreTime = endTime - endedDay.FromDate;
                }
            }

            return iqnoreTime;
        }

        //1.Make a function: Parameter/s => workingSchedule.Detail List
        //Convert it to a list of seven records of week (start, End and DayOfWeek)
        //In case NO record (start : 00:00:00, End : 00:00:00 , WeekOfDay = -1)
        //Return List of seven record(TimeSpan).
        public static List<StartEndTimeSpanModel> ConvertWorkingScheduleToWeekly(List<WorkingScheduleDetailEntity> workingSchedule)
        {
            List<StartEndTimeSpanModel> expectedOpperationalTime = new();

            for(int i = 0; i < dayOfWeek; i++)
            {
                var today = workingSchedule.Where(x => x.DayInWeek == i).FirstOrDefault();
                StartEndTimeSpanModel day = new();
                if (today != null)
                {
                    day = new StartEndTimeSpanModel
                    {
                        FromDate = StringToTimeSpan(today.StartTime),
                        ToDate = StringToTimeSpan(today.EndTime),
                        DayInWeek = today.DayInWeek
                    };
                }
                else
                {
                    day = new StartEndTimeSpanModel
                    {
                        FromDate = new(),
                        ToDate = new(),
                        DayInWeek = -1
                    };
                }
                expectedOpperationalTime.Add(day);
            }

            return expectedOpperationalTime;
        }

        public static List<StartEndTimeSpanModel> MergeTwoWorkingSchedules(List<StartEndTimeSpanModel> servicePointWorkingSchedule,
                                                                           List<StartEndTimeSpanModel> serviceWorkingSchedule)
        {
            List<StartEndTimeSpanModel> expectedOpperationalTime = new();

            for (int i = 0; i < dayOfWeek; i++)
            {
                StartEndTimeSpanModel day = new();

                var servicePointToday = servicePointWorkingSchedule.Where(x => x.DayInWeek == i).FirstOrDefault();
                var serviceToday = serviceWorkingSchedule.Where(x => x.DayInWeek == i).FirstOrDefault();

                if (servicePointToday == null || serviceToday == null)
                {
                    day = new StartEndTimeSpanModel
                    {
                        FromDate = new(),
                        ToDate = new(),
                        DayInWeek = -1
                    };
                    expectedOpperationalTime.Add(day);
                    continue;
                }
                else 
                {

                    if (serviceToday.FromDate <= servicePointToday.FromDate && serviceToday.ToDate <= servicePointToday.FromDate  
                    || servicePointToday.ToDate <= serviceToday.FromDate && servicePointToday.ToDate <= serviceToday.ToDate)
                    {
                        day = new StartEndTimeSpanModel
                        {
                            FromDate = new(),
                            ToDate = new(),
                            DayInWeek = -1
                        };
                        expectedOpperationalTime.Add(day);
                        continue;
                    }

                    if (serviceToday.FromDate > servicePointToday.FromDate && serviceToday.FromDate < servicePointToday.ToDate)
                        servicePointToday.FromDate = serviceToday.FromDate;

                    if (serviceToday.ToDate < servicePointToday.ToDate && serviceToday.ToDate > servicePointToday.FromDate)
                        servicePointToday.ToDate = serviceToday.ToDate;
                    
                    day = new StartEndTimeSpanModel
                    {
                        FromDate = servicePointToday.FromDate,
                        ToDate = servicePointToday.ToDate,
                        DayInWeek = servicePointToday.DayInWeek
                    };


                }
                expectedOpperationalTime.Add(day);
            }

            return expectedOpperationalTime;
        }

        public static TimeSpan RemoveHolidaysFromExpectedDateTime(List<DateTime> list1, List<StartEndTimeSpanModel> timeAsPerWsRespectiveToDay,
                                                            DateTime start, DateTime end)
        {
            TimeSpan holidaystime = new();
            list1.ForEach(y =>
            {
                var holiday = (int)y.DayOfWeek;
                // Assuming you know end > start
                if (IsHoliday(start, end, y))
                {
                    holidaystime += timeAsPerWsRespectiveToDay[holiday].ToDate.Subtract(timeAsPerWsRespectiveToDay[holiday].FromDate);
                }
            });

            return holidaystime;
        }

        public static bool IsHoliday(DateTime start, DateTime end, DateTime toCheck)
        {
            if (toCheck.Date > start.Date && end.Date > toCheck.Date || toCheck.Date == start.Date || end.Date == toCheck.Date)
                return true;

            return false;
        }

        public static bool IsHolidayToday(List<DateTime> holidaysList, DateTime today)
        {
            return holidaysList.Contains(today);
        }

        //Helper 1
        public static TimeSpan StringToTimeSpan(string time)
        {
            // String to date time
            TimeSpan dateTime = TimeSpan.Parse(time);
            return dateTime;
        }

        //Helper 2
        public static TimeSpan GetExpectedOperationalTime(List<StartEndTimeSpanModel> operationalTime, TimeSpan numberOfDays, DateTime start)
        {
            TimeSpan totalTime = new();
            var loopStarter = (int)start.DayOfWeek;

            for (int i = 0; i <= numberOfDays.Days; i++)
            {
                totalTime += operationalTime[loopStarter].ToDate.Subtract(operationalTime[loopStarter].FromDate);
                if (loopStarter == operationalTime.Count - 1) loopStarter = 0;
                else loopStarter++;
            }

            return totalTime;
        }

        //5.
        public static TimeSpan GetActualOperationalTime(List<StartEndTimeSpanModel> operationalTimeWeekly,
                                                        List<StartEndDateTimeModel> operationalTime)
        {
            TimeSpan totalTime = new();

            List<StartEndDateTimeModel> dayByDay = new();

            operationalTime.ForEach(x =>
            {
                dayByDay.AddRange(BreakRangeToDayByDay(x.FromDate, x.ToDate));
            });

            for (int i = 0; i < dayByDay.Count; i++)
            {
                var today = dayByDay[i];

                totalTime += CalculateActualTime(today, operationalTimeWeekly);
            }

            return totalTime;
        }

        public static TimeSpan CalculateActualTime(StartEndDateTimeModel today, List<StartEndTimeSpanModel> operationalTimeWeekly)
        {
            var dayOfWeek = today.DayInWeek;
            var todaySchedule = operationalTimeWeekly.Where(x => x.DayInWeek == dayOfWeek).FirstOrDefault();

            if (todaySchedule == null) return TimeSpan.Zero;

            TimeSpan startTime = StringToTimeSpan(today.FromDate.ToString("HH:mm"));

            TimeSpan endTime = StringToTimeSpan(today.ToDate.ToString("HH:mm"));

            if (startTime < todaySchedule.FromDate && endTime < todaySchedule.FromDate
                || startTime > todaySchedule.ToDate) 
                return TimeSpan.Zero;

            if (startTime < todaySchedule.FromDate)
                startTime = todaySchedule.FromDate;

            if (endTime > todaySchedule.ToDate || endTime <= TimeSpan.Zero)
                endTime = todaySchedule.ToDate;

            return endTime - startTime;
        }

        //Actual Operational Time::

        //1.Make a function: Parameter/s => Get two list (Incomming msgs and Activation Histories)
        //Make list that merge that two lists that contains (start, End)
        //returns final List (UnixTimeStamp start & End)
        public static List<UnixTimeFromToDateModel> MergeTwoLists(List<UnixTimeFromToDateModel> tmaErrorList,List<UnixTimeFromToDateModel> inActivationHistoryList)
        {
            tmaErrorList.AddRange(inActivationHistoryList);
            return tmaErrorList;
        }


        //2.Make a function: Parameters => A list of (UnixTimeStamp start & End)
        //Remove overlapping time from that list
        //return that the list
        public static List<UnixTimeFromToDateModel> UnixTimeStampRemoveOverlapping(List<UnixTimeFromToDateModel> allItems)
        {
            List<UnixTimeFromToDateModel> overlappingRemovedTime = new();

            allItems.ForEach(x =>
            {
                var result = RemoveOverlappingHelper(x.InActivationStarted, x.InActivationStopped, allItems);
                overlappingRemovedTime.Add(result);
            });

            overlappingRemovedTime.RemoveAll(x => x.InActivationStarted.Equals(0));
            return overlappingRemovedTime;
        }

        //Helper 1
        public static UnixTimeFromToDateModel RemoveOverlappingHelper(long start, long? end, List<UnixTimeFromToDateModel> allItems)
        {
            UnixTimeFromToDateModel removeOverlapping = new();
            allItems.ForEach(x =>
            {
                if (HasOverlap(start, end, x.InActivationStarted, x.InActivationStopped))
                {
                    start = x.InActivationStarted < start ? x.InActivationStarted : start;
                    end = (long)(x.InActivationStopped > end ? x.InActivationStopped : end);
                    x.InActivationStarted = 0;
                    x.InActivationStopped = 0;
                }
            });

            removeOverlapping.InActivationStarted = start;
            removeOverlapping.InActivationStopped = end;

            return removeOverlapping;
        }

        //Helper 2
        public static bool HasOverlap(long start1, long? end1, long start2, long? end2)
        {
            return start1 < end2 && end1 > start2;
        }

        //3.Convert UnixTimeStamp into DateTime 
        public static List<StartEndDateTimeModel> UnixTimeStampToDateTimeList(List<UnixTimeFromToDateModel> list)
        {
            List<StartEndDateTimeModel> dateTimeList = new();

            // Unix timestamp is seconds past epoch
            DateTime dateTime = new(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified);
            dateTimeList = list.Select(x => 
            {
                StartEndDateTimeModel dateTimeTemp = new();
                dateTimeTemp.FromDate = dateTime.AddSeconds(x.InActivationStarted);
                dateTimeTemp.ToDate = dateTime.AddSeconds((double)x.InActivationStopped);

                return dateTimeTemp;
            }).ToList();
            
            return dateTimeList;
        }

        //4.Make a function: Parameters => List (DateTime start & End)
        //Break it to day by day and add DayOfWeek
        //Return final list
        public static List<StartEndDateTimeModel> BreakRangeToDayByDay(DateTime start, DateTime end)
        {
            List<StartEndDateTimeModel> startEndDateTimeList = new();

            DateTime startTime = start;

            // calculate first break time
            var numberOfHoursRemainingInStart = 1439 - start.TimeOfDay.TotalMinutes;
            DateTime breakTime = start.AddMinutes(numberOfHoursRemainingInStart);

            if (breakTime < start)
            {
                breakTime = breakTime.AddDays(1);
            }
            while (breakTime < end)
            {
                startEndDateTimeList.Add(new StartEndDateTimeModel
                {
                    FromDate = startTime,
                    ToDate = breakTime,
                    DayInWeek = (int)startTime.DayOfWeek 
                });
                // move to next day
                startTime = startTime.Date.AddDays(1);
                breakTime = breakTime.AddDays(1);

            }
            startEndDateTimeList.Add(new StartEndDateTimeModel
            {
                FromDate = startTime,
                ToDate = end,
                DayInWeek = (int)startTime.DayOfWeek
            });

            return startEndDateTimeList;
        }

        public static List<StartEndDateTimeModel> RemoveDuplicateDateTimeRecord(List<StartEndDateTimeModel> startEndDateTimeList,
                                                             List<StartEndTimeSpanModel> workingSchedules)
        {
            List<StartEndDateTimeModel> finalList = new();
            List<StartEndDateTimeModel> startEndDateTimeListNew = new();

            //order
            startEndDateTimeList = startEndDateTimeList.OrderBy(x => x.FromDate.Date).ToList();
            startEndDateTimeList.ForEach(x =>
            {
                var date = x.FromDate.Date;
                if(!startEndDateTimeListNew.Exists(y => y.FromDate.Date == date))
                {
                    var dayOfWeek = (int)date.DayOfWeek;
                    var workingSchedule = workingSchedules.FirstOrDefault(y => y.DayInWeek == dayOfWeek);

                    if(workingSchedule != null)
                    {
                        var sameDates = startEndDateTimeList.Where(y => y.FromDate.Date == date).ToList();
                        if (sameDates.Count > 1)
                            startEndDateTimeListNew.Add(RemovingDuplicateDateTimeRecord(date, dayOfWeek, sameDates, workingSchedule));
                        else
                            startEndDateTimeListNew.Add(x);
                    }
                }
                
            });

            return startEndDateTimeListNew;
        }

        public static List<UptimePerDayModel> RemoveDuplicateDates(List<UptimePerDayModel> result)
        {
            List<UptimePerDayModel> duplicatedDatesRemoved = new();

            //order
            result = result.OrderBy(x => x.Date).ToList();
            result.ForEach(x =>
            {
                var date = x.Date;
                if (!duplicatedDatesRemoved.Exists(y => y.Date == date))
                {
                    var sameDates = result.Where(y => y.Date == date).ToList();
                    if (sameDates.Count > 1)
                    {
                        var expectedTime = sameDates.Select(y => TimeSpan.Parse(y.ExpectedOperationTime)).ToList();
                        var expectedSum = SumTimeSpanList(expectedTime);

                        var actualTime = sameDates.Select(y => TimeSpan.Parse(y.ActualOperationTime)).ToList();
                        var actualSum = SumTimeSpanList(actualTime);

                        UptimePerDayModel model = new();

                        model.ExpectedOperationTime = expectedSum.ToString();
                        model.ActualOperationTime = actualSum.ToString();

                        model.Uptime = Math.Round(100.0 * (actualSum / expectedSum), 2);
                        duplicatedDatesRemoved.Add(model);
                    }
                    else
                        duplicatedDatesRemoved.Add(x);
                }

            });

            return duplicatedDatesRemoved;
        }

        public static StartEndDateTimeModel RemovingDuplicateDateTimeRecord(DateTime date, int dayOfWeek, List<StartEndDateTimeModel> sameDates,
                                                             StartEndTimeSpanModel workingSchedule)
        {
            TimeSpan start = new();
            TimeSpan end = new();
            TimeSpan allDayTime = new();
            sameDates.ForEach(y =>
            {
                if (y.FromDate.TimeOfDay < workingSchedule.FromDate) start = workingSchedule.FromDate;
                else start = y.FromDate.TimeOfDay;

                if (y.ToDate.TimeOfDay > workingSchedule.ToDate) end = workingSchedule.ToDate;
                else end = y.ToDate.TimeOfDay;

                allDayTime += end - start;
            });

            var time = workingSchedule.FromDate + allDayTime;
            var onDay = new StartEndDateTimeModel
            {
                FromDate = date + workingSchedule.FromDate,
                ToDate = date + time,
                DayInWeek = dayOfWeek
            };

            return onDay;
        }

        public static DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(unixTimeStamp);

            var dt = dateTimeOffset.DateTime;

            var timeZoneDifference = 5;

            TimeSpan offset = new TimeSpan(timeZoneDifference, 00, 00);
            TimeZoneInfo pst = TimeZoneInfo.CreateCustomTimeZone("PST", offset, "", "");

            var today = TimeZoneInfo.ConvertTimeFromUtc(dt, pst);

            return today;
        }


        public static DateTime UnixTimeStampToDateTimeLocal(long unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }

        public static long ConvertToTimestamp(DateTime value)
        {
            TimeSpan elapsedTime = value - Epoch;
            return (long)elapsedTime.TotalSeconds;
        }

        public static long ToUnixTimestamp(DateTime target)
        {
            var date = new DateTime(1970, 1, 1, 0, 0, 0, target.Kind);
            var unixTimestamp = System.Convert.ToInt64((target - date).TotalSeconds);

            return unixTimestamp;
        }

        public static TimeSpan SumTimeSpanList(List<TimeSpan> target)
        {
            TimeSpan sum = new();

            target.ForEach(x => sum += x);

            return sum;
        }
    }
}
