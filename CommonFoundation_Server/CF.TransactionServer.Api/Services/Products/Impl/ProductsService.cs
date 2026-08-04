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

namespace CF.TransactionServer.Api.Services.Products.Impl
{
    /// <summary>
    /// The products service.
    /// </summary>
    public class ProductsService : IProductsService
    {
        private readonly ICustomRepository<BankProductEntity> _bankProductRepository;
        private readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="logger">The logger.</param>
        public ProductsService(DEH_DEVContext context, ILogger<ProductsService> logger)
        {
            _bankProductRepository = new CustomRepository<BankProductEntity>(context);
            _logger = logger;
        }

        /// <summary>
        /// Gets the products async.
        /// </summary>
        /// <returns>A Task.</returns>
        public async Task<List<ProductModel>> GetProductsAsync()
        {
            try
            {
                var query = _bankProductRepository.Query();

                var list = await query.Select(x => new ProductModel(x.ApsonlineCode, x.GrDescription)).Distinct().ToListAsync();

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
