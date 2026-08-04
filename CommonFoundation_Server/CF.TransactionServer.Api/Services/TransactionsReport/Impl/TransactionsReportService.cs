using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.Impl;
using CF.Shared.Models;
using CF.TransactionServer.Api.Constants;
using CF.TransactionServer.Api.Helpers;
using CF.TransactionServer.Api.Models;
using CF.TransactionServer.Domain.Database;
using CF.TransactionServer.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Services.TransactionsReport.Impl
{
    /// <summary>
    /// TransactionsReportService
    /// </summary>
    public class TransactionsReportService : ITransactionsReportService
    {
        private readonly ICustomRepository<OrderEntity> _repository;
        private readonly ILogger<TransactionsReportService> _logger;

        /// <summary>
        /// TransactionsReportService
        /// </summary>
        /// <param name="context"></param>
        /// <param name="logger"></param>
        public TransactionsReportService(DEH_DEVContext context, ILogger<TransactionsReportService> logger)
        {
            _repository = new CustomRepository<OrderEntity>(context);
            _logger = logger;
        }

        /// <summary>
        /// Filter
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<List<TransactionsReportRowModel>> Filter(TransactionsReportModel model)
        {
            // Log requested criteria
            _logger.LogInformation("Transactions report requested with criteria: {model}", model);

            try
            {
                var data = await GetFilteredData(model);

                var builder = BuildRows(data, model);

                return builder.Rows;
            }
            catch (Exception e)
            {
                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        private static TransactionsReportRowsBuilder BuildRows(List<OrderEntity> data, TransactionsReportModel model)
        {
            var builder = new TransactionsReportRowsBuilder();
            data.ForEach(x =>
            {
                var reportRow = ToReportRow(x, CheckFilter(model.TransactionType, "prepaid"),
                                               CheckFilter(model.TransactionType, "payment"),
                                               CheckFilter(model.PaymentType, "cash"),
                                               CheckFilter(model.PaymentType, "card"));

                // Don't add if the filter data is 'zero'
                bool isZero = false;

                if (!model.TransactionType.Trim().Equals("-1"))
                    isZero = CheckTransactionValuesZero(reportRow.PrepaidTransactions, reportRow.PaymentTransactions);
              
                if (!model.PaymentType.Trim().Equals("-1"))
                    isZero = CheckPaymentValuesZero(reportRow);

                if (!isZero)
                    builder.AddData(reportRow);
            });
         
            return builder;
        }

        private static TransactionsReportRowModel ToReportRow(OrderEntity entity, bool prepaid, bool payment, bool cash, bool card)
        {
            var cashTransactions = CheckCashTransaction(entity.OrderStatus, entity.CashInAmount);
            var cardTransactions = CheckCardTransaction(entity.OrderStatus, entity.CashInAmount, entity.CardInAmount);

            return new TransactionsReportRowModel
            {
                LocationCode = entity.LocationCode,
                ServicePointCode = entity.ServicePointCode,
                PrepaidTransactions = prepaid ? CheckPrepaidTransaction(entity.OrderStatus, entity.OriginalCollectableAmount) : 0,
                PaymentTransactions = payment ? CheckPaymentTransaction(entity.OrderStatus, entity.OriginalCollectableAmount) : 0,
                CashTransactions = cash ? cashTransactions : 0,
                CollectedByCash = cash ? (cashTransactions == 1 ? entity.CashInAmount : 0) : 0,
                CardTransactions = card ? cardTransactions : 0,
                CollectedByCard = card ? (cardTransactions == 1 ? entity.CardInAmount : 0) : 0,
            };
        }

        private static bool CheckFilter(string filterString, string toCheckString)
        {
            return filterString.ToLower().Trim().Equals("-1") || filterString.ToLower().Trim().Equals(toCheckString);
        }

        private static bool CheckTransactionValuesZero(int prepaidTransaction, int paymentTransaction)
        {
            return prepaidTransaction.Equals(0) && paymentTransaction.Equals(0);
        }

        private static bool CheckPaymentValuesZero(TransactionsReportRowModel reportModel)
        {
            return reportModel.CashTransactions.Equals(0) 
                   && reportModel.CollectedByCash.Equals(0)
                   && reportModel.CardTransactions.Equals(0) 
                   && reportModel.CollectedByCard.Equals(0);
        }

        private static int CheckCardTransaction(int orderStatus, decimal cashInAmount, decimal cardInAmount)
            => IsCompletedOrRefused(orderStatus) && cashInAmount == 0 && cardInAmount > 0 ? 1 : 0;

        private static int CheckCashTransaction(int orderStatus, decimal cashInAmount)
            => IsCompletedOrRefused(orderStatus) && cashInAmount > 0 ? 1 : 0;

        private static int CheckPaymentTransaction(int orderStatus, decimal originalCollectableAmount)
            => IsCompletedOrRefused(orderStatus) && originalCollectableAmount > 0 ? 1 : 0;

        private static int CheckPrepaidTransaction(int orderStatus, decimal originalCollectableAmount)
            => IsCompletedOrRefused(orderStatus) && originalCollectableAmount == 0 ? 1 : 0;

        private static bool IsCompletedOrRefused(int orderStatus) 
            => orderStatus == OrderStatus.Completed || orderStatus == OrderStatus.Refused;

        private async Task<List<OrderEntity>> GetFilteredData(TransactionsReportModel model)
        {
            string fromDate = model.FromDate;
            string toDate = model.ToDate;

            var dtFromDate = DateHelper.FromString(fromDate);
            var dtToDate = DateHelper.FromString(toDate);

            var SPCodesAll = model.ServicePointCodes.Contains("-1");

            var LocCodesAll = model.LocationCodes.Contains("-1");

            var query = _repository.Query(x =>
                        (x.CreateTime >= dtFromDate && (dtToDate == null || x.CreateTime <= dtToDate))
                        &&
                        (LocCodesAll == true || model.LocationCodes.Contains(x.LocationCode))
                        && 
                        (SPCodesAll == true || model.ServicePointCodes.Contains(x.ServicePointCode))
                        );

            return await query.ToListAsync();
        }

        /// <summary>
        /// GetSPCodes
        /// </summary>
        /// <returns></returns>
        public async Task<object> GetSPCodes()
        {
            return  await _repository.Query().Select(x => new { Id=x.ServicePointCode, Name = x.ServicePointCode }).Distinct().ToListAsync();
        }

        /// <summary>
        /// GetSPCodes
        /// </summary>
        /// <returns></returns>
        public async Task<object> GetLocCodes()
        {
            return await _repository.Query().Select(x => new { Id = x.LocationCode, Name = x.LocationCode }).Distinct().ToListAsync();
        }


        /// <summary>
        /// GetPrepaidTrasaction
        /// </summary>
        /// <returns></returns>
        public async Task<List<int>> GetPrepaidTrasaction()
        {
            var temp =await _repository.Query().Select(x => new {x.OrderStatus, x.OriginalCollectableAmount}).ToListAsync();
            List<int> prepaidTransactions = new();
            temp.ForEach(x => prepaidTransactions.Add(CheckPrepaidTransaction(x.OrderStatus, x.OriginalCollectableAmount)));

            return prepaidTransactions.Distinct().ToList();
        }

        /// <summary>
        /// GetPaymentTrasaction
        /// </summary>
        /// <returns></returns>
        public async Task<List<int>> GetPaymentTrasaction()
        {
            var temp = await _repository.Query().Select(x => new { x.OrderStatus, x.OriginalCollectableAmount }).ToListAsync();
            List<int> paymentTransactions = new();
            temp.ForEach(x => paymentTransactions.Add(CheckPaymentTransaction(x.OrderStatus, x.OriginalCollectableAmount)));

            return paymentTransactions.Distinct().ToList();
        }

        /// <summary>
        /// GetCashTrasaction
        /// </summary>
        /// <returns></returns>
        public async Task<List<int>> GetCashTrasaction()
        {
            var temp = await _repository.Query().Select(x => new { x.OrderStatus, x.CashInAmount }).ToListAsync();
            List<int> cashTransactions = new();
            temp.ForEach(x => cashTransactions.Add(CheckCashTransaction(x.OrderStatus, x.CashInAmount)));

            return cashTransactions.Distinct().ToList();
        }

        /// <summary>
        /// GetPaymentTrasaction
        /// </summary>
        /// <returns></returns>
        public async Task<List<int>> GetCardTrasaction()
        {
            var temp = await _repository.Query().Select(x => new { x.OrderStatus, x.CashInAmount, x.CardInAmount }).ToListAsync();
            List<int> cardTransactions = new();
            temp.ForEach(x => cardTransactions.Add(CheckCardTransaction(x.OrderStatus, x.CashInAmount, x.CardInAmount)));

            return cardTransactions.Distinct().ToList();
        }
    }
}
