using CF.Auth.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.ColPrivileges
{
    /// <summary>
    /// Interface for Column Privileges service
    /// </summary>
    public interface IColPrivilegesService
    {
        /// <summary>
        /// Updates the column privileges.
        /// </summary>
        /// <returns>An String of action result.</returns>
        string Post(WriteColPrivilegesModel model);

        /// <summary>
        /// Gets the column privileges by role id and screen id.
        /// </summary>
        /// <param name="roleId">The role id.</param>
        /// <param name="screenId">The screen id.</param>
        /// <returns>A list of column privileges.</returns>
        Task<IEnumerable<object>> GetByRoleAndScreenId(int roleId, int screenId);
    }
}
