using CF.Shared.Models.Models;
using CF.TotalCare.Api.Models;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Services.ServicePointAvailability
{
    public interface IServicePointAvailabilityService
    {
        List<ServicePointAvailabilityModel> GetAll(ServiceUptimeRequestModel model);
    }
}
