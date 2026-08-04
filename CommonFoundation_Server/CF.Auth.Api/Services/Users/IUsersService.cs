using CF.Auth.Api.Models;
using CF.Domain.Core.Entities;
using CF.Shared.Models;
using CF.Shared.Models.Privileges;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.Users
{
    public interface IUsersService
    {
        Task<DeleteResponse> BulkDelete(BulkDeleteModel model);
        Task<bool> BulkUpdate(UserBulkUpdateModel model);
        Task<string> BulkUpdate(UserBulkUpdateModelBase model, string filterExpression);
        UserReadModel ConvertEntityToModel(UserEntity user);
        Task<string> Delete(int id);
        DeleteResponse DeleteAll(string filterExpression);
        Task<List<UserReadModel>> GetActive();
        Task<List<UserGroupModel>> GetGroups(int userId);
        Task<List<RoleBaseModel>> GetRoles(int userId);
        List<UserTypeEntity> GetTypes();
        Task<UserReadModel> GetUser(int id);
        PagedResult<UserReadModel> GetUser(QueryStringParams queryStringParams);
        Task<UserRegistrationResultModel> Post(UserReadModel model);
        Task<UserRegistrationResultModel> Put(int id, UserReadModel userModel);
        Task<UserPreferencesEntity> PutPreferences(int userId, UserPreferencesModel preferencesModel);
        Task<UserRegistrationResultModel> PutUserCredentials(UserCredentialsModel model);
        Dictionary<string, string> GetErrorMessageDictionary(string error);
    }
}