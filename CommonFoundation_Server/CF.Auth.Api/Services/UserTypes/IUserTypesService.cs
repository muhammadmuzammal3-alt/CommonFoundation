using CF.Shared.Models;
using CF.Shared.Models.Privileges;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.UserTypes
{
    public interface IUserTypesService
    {
        Task<UserTypeModel> Get(int id);
        Task<List<UserTypeModel>> GetActive();
        PagedResult<UserTypeModel> GetAll(QueryStringParams queryStringParams);
    }
}