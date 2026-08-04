using CF.TransactionServer.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Services.Branches
{
    /// <summary>
    /// The branches service.
    /// </summary>
    public interface IBranchesService
    {
        /// <summary>
        /// Gets the branches async.
        /// </summary>
        /// <returns>A Task.</returns>
        Task<List<BranchModel>> GetBranchesAsync();
    }
}