using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.Impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.TransactionServer.Api.Enums;
using CF.TransactionServer.Api.Models;
using CF.TransactionServer.Domain.Database;
using CF.TransactionServer.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Services.Transactions.Impl
{
    /// <summary>
    /// The transactions service.
    /// </summary>
    public class TransactionsService : ITransactionsService
    {
        private readonly IEventSender _sender;
        private readonly ILogger _logger;
        private readonly ICustomRepository<TlfEntity> _tlfRepository;
        private readonly ICustomRepository<TdfEntity> _tdfRepository;
        private readonly ICustomRepository<HostqEntity> _hostQRepository;
        private readonly ICustomRepository<BankProductEntity> _bankProductRepository;
        private readonly string _userName;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="httpContext">The http context.</param>
        /// <param name="logger">The logger.</param>
        public TransactionsService(DEH_DEVContext context,
            IEventSender sender,
            IHttpContextAccessor httpContext,
            ILogger<TransactionsService> logger)
        {
            _tlfRepository = new CustomRepository<TlfEntity>(context);
            _tdfRepository = new CustomRepository<TdfEntity>(context);
            _hostQRepository = new CustomRepository<HostqEntity>(context);
            _bankProductRepository = new CustomRepository<BankProductEntity>(context);

            _sender = sender;
            _logger = logger;
            _userName = httpContext.HttpContext.Request.Headers["UserName"];
            _userName = string.IsNullOrWhiteSpace(_userName) ? "System" : _userName;
        }

        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A Shared.Models.PagedResult&lt;TransactionModel&gt;.</returns>
        public Shared.Models.PagedResult<TransactionModel> Get(QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get all transactions Called with params: {QueryStringParams}", queryStringParams);

            Shared.Models.PagedResult<TransactionModel> result = null;
            try
            {
                var tlfQuery = _tlfRepository.Query();
                var tdfQuery = _tdfRepository.Query();
                var bankProductQuery = _bankProductRepository.Query();

                var query = GetQuery(tlfQuery, tdfQuery, bankProductQuery);

                int total = query.Count();
                var list = query.Skip((queryStringParams.PageNumber - 1) * queryStringParams.PageSize)
                                    .Take(queryStringParams.PageSize).ToList();

                result = new Shared.Models.PagedResult<TransactionModel>(
                         total,
                         queryStringParams.PageNumber,
                         list,
                         queryStringParams.PageSize);
            }
            catch (ArgumentException e)
            {
                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }

            return result;
        }

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        public List<TransactionModel> GetTransactions(TransactionSearchModel model)
        {
            List<TransactionModel> result = null;

            using var trans = _tdfRepository.GetTransaction(System.Data.IsolationLevel.ReadUncommitted);
            try
            {
                var tlfQuery = _tlfRepository.Query();
                var tdfQuery = _tdfRepository.Query();
                var bankProductQuery = _bankProductRepository.Query();

                IQueryable<TransactionModel> query;

                if (model != null)
                    query = GetQuery(tlfQuery, tdfQuery, bankProductQuery, model);
                else
                    query = GetQuery(tlfQuery, tdfQuery, bankProductQuery);

                result = query.ToList();
            }
            catch (Exception e)
            {
                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }

            return result;
        }

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="tlfQuery">The tlf query.</param>
        /// <param name="tdfQuery">The tdf query.</param>
        /// <param name="bankProductQuery">The bank product query.</param>
        /// <param name="model">The model.</param>
        /// <returns>An IQueryable.</returns>
        private static IQueryable<TransactionModel> GetQuery(IQueryable<TlfEntity> tlfQuery,
                                                                IQueryable<TdfEntity> tdfQuery,
                                                                IQueryable<BankProductEntity> bankProductQuery,
                                                                TransactionSearchModel model)
        {
            string dbFormat = "yyyyMMdd";

            string fromDate = model.FromDate;
            string toDate = model.ToDate;

            var dtFromDate = DateHelper.FromString(fromDate);
            if (dtFromDate != null) fromDate = dtFromDate.Value.ToString(dbFormat);

            var dtToDate = DateHelper.FromString(toDate);
            if (dtToDate != null) toDate = dtToDate.Value.ToString(dbFormat);
                        
            return from a in tlfQuery
                   join terminals in tdfQuery
                      on new { a.Branch, a.ApsNumber } equals new { terminals.Branch, terminals.ApsNumber }
                   join products in bankProductQuery
                      on a.AccountType equals products.ApsonlineCode
                   where a.MsgStatus == (byte)model.Status &&
                            string.Compare(a.ApsDate, fromDate) >= 0 &&
                            (toDate == null || string.Compare(a.ApsDate, toDate) <= 0)
                   select new TransactionModel(a.Branch,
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

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="tlfQuery">The tlf query.</param>
        /// <param name="tdfQuery">The tdf query.</param>
        /// <param name="bankProductQuery">The bank product query.</param>
        /// <returns>An IQueryable.</returns>
        private static IQueryable<TransactionModel> GetQuery(IQueryable<TlfEntity> tlfQuery,
                                                                IQueryable<TdfEntity> tdfQuery,
                                                                IQueryable<BankProductEntity> bankProductQuery)
        {
            return from a in tlfQuery
                   join terminals in tdfQuery
                      on new { a.Branch, a.ApsNumber } equals new { terminals.Branch, terminals.ApsNumber }  
                   join products in bankProductQuery
                      on a.AccountType equals products.ApsonlineCode
                   select new TransactionModel(a.Branch,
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

        /// <summary>
        /// RePost the transaction.
        /// </summary>
        /// <param name="listOfIDs">The list of ids to be reposted.</param>
        /// <returns>A Task.</returns>
        public async Task<bool> RePost(List<decimal> listOfIDs)
        {
            CreateAfterSaveEvent("RePosted");

            _logger.LogInformation($"Transactions to Repost: {listOfIDs?.Count} ");

            using var trans = _tlfRepository.GetTransaction(System.Data.IsolationLevel.ReadUncommitted);
            try
            {
                var tlfQuery = _tlfRepository.Query(x => listOfIDs.Contains(x.Serialnum));
                var hostQQuery = _hostQRepository.Query(x =>  listOfIDs.Contains(x.TlfSerialnum));

                var tlfList = await tlfQuery.ToListAsync();
                var hostQList = await hostQQuery.ToListAsync();

                _logger.LogInformation($"Transactions found into TLF :{tlfList?.Count}  ");
                _logger.LogInformation($"Transactions found into HostQ :{hostQList?.Count}  ");

                tlfList.ForEach(x =>
                {
                    x.MsgStatus = (byte)TransactionStatusEnum.TlfRepostStatusId;
                    _tlfRepository.Update(x);
                    _logger.LogInformation($"Status changed to 'MUST_PROCESS' into TLF for transaction with Serialnum:{x.Serialnum}  ");
                });

                hostQList.ForEach(x =>
                {
                    x.MsgStatus = (byte)TransactionStatusEnum.HostQRepostStatusId;
                    _hostQRepository.Update(x);
                    _logger.LogInformation($"Status changed to 'MUST_PROCESS' into HostQ for transaction with Serialnum:{x.Serialnum}  ");
                });

                // Save changes
                _tlfRepository.SaveChanges(_userName);
                _hostQRepository.SaveChanges(_userName);

                // Commit transaction
                await trans.CommitAsync();

                return true;
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
               _logger.LogError("RePost Error: {Exception}",  e.ToString());

                // re throw exception
                throw;
            }
        }

        /// <summary>
        /// Creates the after save event.
        /// </summary>
        private void CreateAfterSaveEvent(string auditType)
        {
            ((CustomRepository<TlfEntity>)_tlfRepository).AfterSave =
                        ((CustomRepository<HostqEntity>)_hostQRepository).AfterSave = (logs) =>
                        {
                            var updatedLogs = (List<AuditEntry>)logs;

                            updatedLogs.ForEach(x => x.AuditType = auditType);

                            var msg = new MQEvent<List<AuditEntry>>("audit_event", updatedLogs);

                            _sender.SendEvent(msg);
                        };
        }

        /// <summary>
        /// Manually close the transaction.
        /// </summary>
        /// <param name="listOfIDs">The list of ids to be reposted.</param>
        /// <returns>A Task.</returns>
        public async Task<bool> ManuallyClose(List<decimal> listOfIDs)
        {
            CreateAfterSaveEvent("ManuallyClosed");

            using var trans = _tlfRepository.GetTransaction(System.Data.IsolationLevel.ReadUncommitted);
            try
            {
                var tlfQuery = _tlfRepository.Query(x => listOfIDs.Contains(x.Serialnum));
                var hostQQuery = _hostQRepository.Query(x => listOfIDs.Contains(x.TlfSerialnum));

                var tlfList = await tlfQuery.ToListAsync();
                var hostQList = await hostQQuery.ToListAsync();

                tlfList.ForEach(x => 
                {
                    x.MsgStatus = (byte)TransactionStatusEnum.ManuallyClosedId;
                    _tlfRepository.Update(x);
                });
                hostQList.ForEach(x => 
                {
                    x.MsgStatus = (byte)TransactionStatusEnum.HostQManuallyCloseStatusId;
                    _hostQRepository.Update(x);
                });

                // Save changes
                _tlfRepository.SaveChanges(_userName);
                _hostQRepository.SaveChanges(_userName);

                // Commit transaction
                await trans.CommitAsync();

                return true;
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                // re throw exception
                throw;
            }
        }
    }
}
