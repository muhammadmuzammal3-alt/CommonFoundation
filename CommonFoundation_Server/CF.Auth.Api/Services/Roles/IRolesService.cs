using CF.Auth.Api.Models;
using CF.Shared.Models;
using CF.Shared.Models.Privileges;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services
{
    /// <summary>
    /// Interface for Roles service
    /// </summary>
    public interface IRolesService
    {
        /// <summary>
        /// Gets the list of roles, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of RoleModel.</returns>
        PagedResult<RolePaginationModel> GetAll(QueryStringParams? queryStringParams);

        /// <summary>
        /// Get all active roles.
        /// </summary>
        /// <returns>A list of roles model.</returns>
        Task<IEnumerable<RoleModel>> GetActive();

        /// <summary>
        /// Gets the role by its id.
        /// </summary>
        /// <param name="id">The id of the required role.</param>
        /// <returns>A role model.</returns>
        Task<RoleBaseModel> GetRole(int id);

        /// <summary>
        /// Updates the role.
        /// </summary>
        /// <param name="id">The id of the role that needs to be updated.</param>
        /// <param name="roleModel">The role Model.</param>
        /// <returns>An object of role model.</returns>
        RoleModel PutRole(int id, RoleModel roleModel);

        /// <summary>
        /// Creates the role.
        /// </summary>
        /// <param name="roleModel">The roleModel object.</param>
        /// <returns>An object of role model with newly created id.</returns>
        RoleModel PostRole(RoleBaseModel roleModel);

        /// <summary>
        /// Deletes the role.
        /// </summary>
        /// <param name="id">The id of the role that needs to be deleted.</param>
        /// <returns>A success or failure message.</returns>
        Task<string> DeleteRole(int id);

        /// <summary>
        /// Delete multiple roles by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the roles.</param>
        /// <returns>Success or failure code with respective message.</returns>
        Task<DeleteResponse> BulkDelete(BulkDeleteModel model);

        /// <summary>
        /// Delete all roles with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params containing filter expression.</param>
        /// <returns>A delete response containing list of ids of roles deleted.</returns>
        Task<DeleteResponse> DeleteAll(QueryStringParams? queryStringParams);
    }
}
