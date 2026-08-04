using CF.Shared.Models;
using CF.TotalCare.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.ServicesAndRules
{
    public interface IServicesAndRulesService
    {
        Shared.Models.PagedResult<ServicesModel> GetAll(QueryStringParams queryStringParams);

        List<ServicesModel> GetActive(string filterExpression);

        ServicesAddModel Post(ServicesAddModel model);

        ServicesUpdateModel Put(ServicesUpdateModel model);

        Task<string> DeleteById(long id);

        CustomDeleteResponse DeleteAll(string filterExpression);

        Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model);

        List<ServicesRuleModel> GetRulesById(long id);

        List<ServiceRulesMessageCodesModel> GetMessageCodesOfRulesByServiceId(long id);

        List<ServicePointModel> GetServicePointsById(long id);

        List<ServicePointGroupModel> GetServicePointGroupsById(long id);

        List<ServicesModel> GetServicsBySPId(long id);

        List<IdNameModelBase> GetServices();
    }
}
