using CF.TotalCare.Api.Models;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Services.ServiceAvailability
{
    public interface IServiceAvailabilityService
    {
        List<ServiceAvailabilityUptimeModel> GetAll(ServiceUptimeRequestModel model);

        List<UptimePerDayModel> GetServiceById(ServicePointUptimeRequestBaseModel model, int id);

        List<ServicePointServiceUptimePerDayModel> GetServicePointById(ServicePointUptimeRequestBaseModel model, int id);
    }
}
