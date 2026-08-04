using CF.Domain.Core.Entities;
using CF.Shared.Models.Privileges;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services
{
    /// <summary>
    /// The privileges service.
    /// </summary>
    public interface IPrivilegesService
    {
        /// <summary>
        /// Gets the user privileges Model async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>An UserReadPrivilegesModel object.</returns>
        Task<UserReadPrivilegesModel> GetUserPrivilegesAsync(int userId);

        /// <summary>
        /// Gets the user privileges Model async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>An GetUserPrivilegesReports object.</returns>
        Task<List<AdminReportsModel>> GetUserPrivilegesReports(int userId);
    }
}