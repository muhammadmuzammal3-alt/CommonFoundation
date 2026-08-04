using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.Impl;
using CF.Shared.Models;
using CF.TransactionServer.Api.Models;
using CF.TransactionServer.Domain.Database;
using CF.TransactionServer.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Services.DetailedTransaction.Impl
{
    /// <summary>
    /// The transaction details service.
    /// </summary>
    public class TransactionDetailsService : ITransactionDetailsService
    {
        private readonly ICustomRepository<TlfEntity> _tlfRepository;
        private readonly ICustomRepository<TdfEntity> _tdfRepository;
        private readonly ICustomRepository<BankProductEntity> _bankProductRepository;
        private readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionDetailsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="logger">The logger.</param>
        public TransactionDetailsService(DEH_DEVContext context, ILogger<TransactionDetailsService> logger)
        {
            _tlfRepository = new CustomRepository<TlfEntity>(context);
            _tdfRepository = new CustomRepository<TdfEntity>(context);
            _bankProductRepository = new CustomRepository<BankProductEntity>(context);
            _logger = logger;
        }

        /// <summary>
        /// Gets the transactions async.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        public async Task<List<TransactionDetailsModel>> GetTransactionsAsync(TransactionDetailsSearchModel model)
        {
            using var trans = _tdfRepository.GetTransaction(System.Data.IsolationLevel.ReadUncommitted);
            try
            {
                var tlfQuery = _tlfRepository.Query();
                var tdfQuery = _tdfRepository.Query();
                var bankProductQuery = _bankProductRepository.Query();

                var query = GetQuery(tlfQuery, tdfQuery, bankProductQuery, model);

                return await query.ToListAsync();
            }
            catch (Exception e)
            {
                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="tlfQuery">The tlf query.</param>
        /// <param name="tdfQuery">The tdf query.</param>
        /// <param name="bankProductQuery">The bank product query.</param>
        /// <param name="model">The model.</param>
        /// <returns>An IQueryable.</returns>
        private static IQueryable<TransactionDetailsModel> GetQuery(IQueryable<TlfEntity> tlfQuery,
                                                                    IQueryable<TdfEntity> tdfQuery,
                                                                    IQueryable<BankProductEntity> bankProductQuery,
                                                                    TransactionDetailsSearchModel model)
        {
            string dbFormat = "yyyyMMdd";

            string fromDate = model.FromDate;
            string toDate = model.ToDate;

            var dtFromDate = DateHelper.FromString(fromDate);
            if (dtFromDate != null) fromDate = dtFromDate.Value.ToString(dbFormat);

            var dtToDate = DateHelper.FromString(toDate);
            if (dtToDate != null) toDate = dtToDate.Value.ToString(dbFormat);

            var allBranches = model.AllBranches;
            var allProducts = model.AllProducts;

            return from a in tlfQuery
                   join terminals in tdfQuery
                      on new { a.Branch, a.ApsNumber } equals new { terminals.Branch, terminals.ApsNumber }
                   join products in bankProductQuery
                      on a.AccountType equals products.ApsonlineCode
                   where string.Compare(a.ApsDate, fromDate) >= 0 &&
                            (toDate == null || string.Compare(a.ApsDate, toDate) <= 0) &&
                            (allBranches || model.Branches.Contains(a.Branch + '-' + a.ApsNumber)) &&
                            (allProducts || model.Products.Contains(a.AccountType))
                   select new TransactionDetailsModel(a.Branch,
                                                       a.ApsNumber,
                                                       terminals.NameDesc,
                                                       a.ApsDate,
                                                       a.ApsTime,
                                                       products.GrDescription,
                                                       a.Amount,
                                                       a.OwnerPhone,
                                                       a.AccountNumber,
                                                       a.Serialnum,
                                                       a.Filler2,
                                                       a.MsgStatus,
                                                       a.PaymentMethod);
        }
    }
}
