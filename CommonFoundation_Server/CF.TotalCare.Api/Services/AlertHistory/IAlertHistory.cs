using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.TotalCare.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.AlertHistory
{
    public interface IAlertHistory
    {
        PagedResult<AlertHistoryModel> GetAll([FromQuery] QueryStringParams? queryStringParams);

        void Update(AlertHistoryacknowledgementModel model);

        List<IdNameModelBase> GetStatuses();
    }
}
