using CF.Domain.Core.Entities;
using CF.Shared.Models;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Domain.Entities;
using System;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Helpers
{
    public interface IDateTimeHelper
    {
        ServicePointUptimeBaseModel CalculateExpectedActualUptime(ServicePointEntity servicePoint,
                                                        List<IncommingMessageEntity> tmaMessages,
                                                        List<ServicePointActivationHistoryEntity> inactivationHistory,
                                                        DateTime start, DateTime end);

        List<UptimePerDayModel> DayByDayCalculation(ServicePointEntity x,
                                                    List<IncommingMessageEntity> ServicePointTmaErrorList,
                                                    List<ServicePointActivationHistoryEntity> activationHistoryList,
                                                    DateTime start,
                                                    DateTime end);

        ServiceAvailabilityModel CalculateExpectedActualUptimeWithService(ServicePointEntity servicePoint,
                                                        List<ServiceDownEntity> tmaMessages,
                                                        List<ServicePointActivationHistoryEntity> inactivationHistory,
                                                        List<WorkingScheduleDetailModel>? serviceWorkingSchedules,
                                                        DateTime start, DateTime end);

        List<UptimePerDayModel> DayByDayServiceServicePointCalculation(List<ServicePointEntity> servicePoints,
                                                                List<WorkingScheduleDetailEntity>? serviceWorkingSchedules,
                                                                List<ServiceDownEntity> ServicePointTmaErrorList,
                                                                List<ServicePointActivationHistoryEntity> activationHistoryList,
                                                                DateTime start,
                                                                DateTime end);

        List<UptimePerDayModel> DayByDayServicePointCalculation(ServicePointEntity x,
                                                                List<WorkingScheduleDetailEntity>? serviceWorkingSchedules,
                                                                List<ServiceDownEntity> ServicePointTmaErrorList,
                                                                List<ServicePointActivationHistoryEntity> activationHistoryList,
                                                                DateTime start,
                                                                DateTime end);

        List<ServicePointServiceUptimePerDayModel> DayByDayServicePointServiceCalculation(ServicePointEntity servicePoints,
                                                               List<ServiceWithWorkingScheduleModel> services,
                                                               List<ServiceDownEntity> ServicePointTmaErrorList,
                                                               List<ServicePointActivationHistoryEntity> activationHistoryList,
                                                               DateTime start,
                                                               DateTime end);

        List<ServiceNameDateModel> ServicePointAvailabilityCalculation(ServicesServicePointModel servicePoints,
                                                               List<ServiceDownEntity> ServicePointTmaErrorList,
                                                               List<ServicePointActivationHistoryEntity> activationHistoryList,
                                                               DateTime start,
                                                               DateTime end);
    }
}
