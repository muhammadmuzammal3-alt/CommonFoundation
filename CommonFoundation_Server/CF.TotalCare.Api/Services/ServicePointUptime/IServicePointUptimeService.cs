using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.TotalCare.Api.Models;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Services.ServicePointUptime
{
    public interface IServicePointUptimeService
    {
        List<ServicePointUptimeModel> GetAll(ServicePointUptimeRequestModel model);

        List<UptimePerDayModel> GetById(ServicePointUptimeRequestBaseModel model, int id);

        List<ServicePointUptimeMessagesModel> GetMessagesById(ServicePointUptimeRequestBaseModel model, int id);
    }
}
