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
using System.Threading.Tasks;
using System.Linq;

namespace CF.TransactionServer.Api.Services.CardPaymentTransactionsReport.Impl
{
    /// <summary>
    /// CardPaymentTransactionsReportService
    /// </summary>
    public class CardPaymentTransactionsReportService : ICardPaymentTransactionsReportService
    {

        private readonly ICustomRepository<OrderPaymentTypeEntity> _orderPaymentTypeRepository;
        private readonly ILogger<CardPaymentTransactionsReportService> _logger;
        private readonly ICustomRepository<OrderEntity> _repository;

        /// <summary>
        /// TransactionsReportService
        /// </summary>
        /// <param name="context"></param>
        /// <param name="logger"></param>
        public CardPaymentTransactionsReportService(DEH_DEVContext context, ILogger<CardPaymentTransactionsReportService> logger)
        {
            _orderPaymentTypeRepository = new CustomRepository<OrderPaymentTypeEntity>(context);
            _repository = new CustomRepository<OrderEntity>(context);
            _logger = logger;
        }

        /// <summary>
        /// Filter
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<List<CardPaymentTransactionsReportRowModel>> Filter(CardPaymentModel model)
        {
            // Log requested criteria
            _logger.LogInformation("Transactions report requested with criteria: {model}", model);

            try
            {
                var data = await GetFilteredData(model);

                var builder = BuildRows(data, model.Cards);

                return builder.Rows;
            }
            catch (Exception e)
            {
                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }

        }

        private static decimal CheckTotalCardTransaction(int orderStatus, decimal cardInAmount)
            => IsCompletedOrRefused(orderStatus) && cardInAmount > 0 ? cardInAmount : 0;

        private static int CheckCardTransaction(int orderStatus, decimal cardInAmount)
            => IsCompletedOrRefused(orderStatus) && cardInAmount > 0 ? 1 : 0;

        private static bool IsCompletedOrRefused(int orderStatus)
            => orderStatus == OrderStatus.Completed || orderStatus == OrderStatus.Refused;

        private static CardPaymentTransactionsReportRowBuilder BuildRows(List<OrderEntity> data, List<string> Cards)
        {
            var builder = new CardPaymentTransactionsReportRowBuilder();
            data.ForEach(x => 
            {
                var reportRow = ToReportRow(x);

                //Filter
                var filteredCardValue = new Dictionary<string, decimal>();

                if (Cards.Contains("-1") && reportRow.DeliveredTransactions > 0)
                    builder.AddData(reportRow);
                else
                {
                    foreach (var card in Cards)
                        if (reportRow.CardValue.ContainsKey(card))
                        {
                            filteredCardValue.Add(card, reportRow.CardValue.GetValueOrDefault(card));
                        }

                    reportRow.CardValue = filteredCardValue;

                    if (reportRow.CardValue.Count>0 && reportRow.DeliveredTransactions > 0)
                        builder.AddData(reportRow);
                }

                  
            });
            return builder;
        }

        private static CardPaymentTransactionsReportRowModel ToReportRow(OrderEntity entity)
        {
            decimal totalCardTransaction = new();

            //calculate sum(CardInAmount) with (status 5 or 6)
            //and CardInAmount>0 group in order payment type 
            totalCardTransaction = CheckTotalCardTransaction(entity.OrderStatus, entity.CardInAmount);

            var finalList = entity.OrderPaymentType.Select(x => new { x.CardInfo, totalCardTransaction }).ToList();

            //Get duplicate value
            var duplicates = finalList.Select(x => x.CardInfo)
                                      .GroupBy(s => s)
                                      .SelectMany(grp => grp.Skip(1)).Distinct().ToList();

            //Adding Items and removing duplicate denominations
            duplicates.ForEach(x =>
            {
                finalList.RemoveAll(y => y.CardInfo.Equals(x));

                finalList.Add(new { CardInfo = x, totalCardTransaction });
            });

            return new CardPaymentTransactionsReportRowModel
            {
                LocationCode = entity.LocationCode,
                ServicePointCode = entity.ServicePointCode,
                DeliveredTransactions = CheckCardTransaction(entity.OrderStatus, entity.CardInAmount),
                CollectedByCardInTotal = totalCardTransaction,
                CardValue = finalList.ToDictionary(x => x.CardInfo, y => y.totalCardTransaction)
            };
        }

        private async Task<List<OrderEntity>> GetFilteredData(CardPaymentModel model)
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
                        ).Include(x => x.OrderPaymentType);

            return await query.ToListAsync();
        }

        /// <summary>
        /// GetCards
        /// </summary>
        /// <returns></returns>
        public async Task<object> GetCards()
        {
            return await _orderPaymentTypeRepository.Query().Select(x => new { Id = x.CardInfo, Name = x.CardInfo }).Distinct().ToListAsync();
        }

        /// <summary>
        /// FirstCharToLowerCase
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string? FirstCharToLowerCase(string? str)
        {
            if (!string.IsNullOrEmpty(str) && char.IsUpper(str[0]))
                return str.Length == 1 ? char.ToLower(str[0]).ToString() : char.ToLower(str[0]) + str[1..];

            return str;
        }
    }
}
