using CF.Shared.Models;
using CF.TotalCare.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.AlertsTemplate
{
    public interface IAlertTemplateService
    {
        Shared.Models.PagedResult<AlertTemplateModel> GetAll([FromQuery] QueryStringParams? queryStringParams);

        List<AlertTemplateModel> GetActive();

        Task<AlertTemplateAddModel> Create(AlertTemplateAddModel model);

        Task<AlertTemplateUpdateModel> Update(AlertTemplateUpdateModel model);

        Task<List<CommunicationChannelModel>> GetCommunicationChannels();
        
        Task<List<CommunicationChannelDynamicFieldModel>> GetCommunicationChannelDynamicFields();

        string DeleteById(long id);

        Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model);

        CustomDeleteResponse DeleteAll(string filterExpression);
    }
}
