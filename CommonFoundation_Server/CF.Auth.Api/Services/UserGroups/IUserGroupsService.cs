using CF.Shared.Models;
using CF.Shared.Models.Privileges;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services
{
    /// <summary>
    /// Interface for User Group service
    /// </summary>
    public interface IUserGroupsService
    {

        /// <summary>
        /// Gets all user groups w.r.t to criteria provided in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string parameters object.</param>
        /// <returns>The result containing list of user groups.</returns>
        PagedResult<UserGroupModel> GetAll(QueryStringParams? queryStringParams);

        /// <summary>
        /// Get all active user groups.
        /// </summary>
        /// <returns>The list of acitve user groups.</returns>
        Task<IEnumerable<UserGroupModel>> GetActive();

        /// <summary>
        /// Gets the specific user group by its id.
        /// </summary>
        /// <param name="id">The id of the required user group.</param>
        /// <returns>The User group model.</returns>
        Task<UserGroupModel> Get(int id);

        /// <summary>
        /// Creates new user group.
        /// </summary>
        /// <param name="model">The user group model.</param>
        /// <returns>The user group model containing id of the newly created user group.</returns>
        Task<UserGroupModel> Post(UserGroupModel model);

        /// <summary>
        /// Updates the user group.
        /// </summary>
        /// <param name="id">The id of the user group that needs to be updated.</param>
        /// <param name="model">The user group model object that contains properties of user group required to be updated.</param>
        /// <returns>Updated user group model.</returns>
        Task<UserGroupModel> Put(int id, UserGroupModel model);

        /// <summary>
        /// Deletes the specified user group.
        /// </summary>
        /// <param name="id">The id of the user group that needs to be deleted.</param>
        /// <returns>A success or failure.</returns>
        Task<string> Delete(int id);

        /// <summary>
        /// Delete multiple user groups by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the user groups.</param>
        /// <returns>Success or failure code with respective message.</returns>
        Task<DeleteResponse> BulkDelete(BulkDeleteModel model);

        /// <summary>
        /// Delete all user groups with respect to filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params object.</param>
        /// <returns>Delete response.</returns>
        Task<DeleteResponse> DeleteAll(QueryStringParams? queryStringParams);

        /// <summary>
        /// Gets all users by user group id.
        /// </summary>
        /// <param name="userGroupId">The user group id.</param>
        /// <returns>List of users.</returns>
        Task<IEnumerable<UserReadModel>> GetUsers(int userGroupId);

        /// <summary>
        /// Gets the service point groups associated with specified user group.
        /// </summary>
        /// <param name="userGroupId">The user group id.</param>
        /// <returns>List of service point groups.</returns>
        Task<IEnumerable<ServicePointGroupModel>> GetServicePointGroups(int userGroupId);
    }
}
