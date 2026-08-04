using CF.Shared.Models;
using CF.Shared.Models.Privileges;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.RoleScreens
{
    public interface IRoleScreensService
    {
        Task<string> BulkInsert(int roleId, List<PrivilegesModel> models, List<int> allowedApplicationIds);
        Task<string> BulkInsertElements(int roleId, int screenId, List<RoleScreenElementModel> models);
        Task<IEnumerable<RoleScreenModel>> GetActive();
        PagedResult<RoleScreenModel> GetAll(QueryStringParams queryStringParams);
        Task<IEnumerable<RoleScreenElementModel>> GetElementsByRoleAndScreenId(int roleId, int screenId);
        Task<IEnumerable<RoleScreenElementModel>> GetElementsByRoleId(int roleId);
        Task<IEnumerable<RoleScreenModel>> GetScreensByRoleId(int roleId);
        Task<object> PostRoleScreen(RoleScreenModel model);
        Task<string> PostRoleScreenElement(RoleScreenElementModel model);
    }
}