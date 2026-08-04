using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.Impl;
using CF.TransactionServer.Api.Models;
using CF.TransactionServer.Domain.Database;
using CF.TransactionServer.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Services.Branches.Impl
{
    /// <summary>
    /// The branches service.
    /// </summary>
    public class BranchesService : IBranchesService
    {
        private readonly ICustomRepository<TdfEntity> _tdfRepository;
        private readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="BranchesService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="logger">The logger.</param>
        public BranchesService(DEH_DEVContext context, ILogger<BranchesService> logger)
        {
            _tdfRepository = new CustomRepository<TdfEntity>(context);
            _logger = logger;
        }

        /// <summary>
        /// Gets the branches async.
        /// </summary>
        /// <returns>A Task.</returns>
        public async Task<List<BranchModel>> GetBranchesAsync()
        {
            try
            {
                var query = _tdfRepository.Query();
                var list = await query.Select(x => new BranchModel(x.Branch, x.ApsNumber, x.NameDesc)).ToListAsync();

                return list;
            }
            catch (Exception e)
            {
                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }
    }
}
