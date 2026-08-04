using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.Impl;
using CF.Shared.Models;
using CF.TransactionServer.Api.Constants;
using CF.TransactionServer.Api.Helpers;
using CF.TransactionServer.Api.Models;
using CF.TransactionServer.Api.Services.TransactionsReport.Impl;
using CF.TransactionServer.Domain.Database;
using CF.TransactionServer.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.TransactionServer.Api.Services.DailyRequestedTransactionsReport.Impl
{
    /// <summary>
    /// Daily Requested Transactions Report Service
    /// </summary>
    public class DailyRequestedTransactionsReportService : IDailyRequestedTransactionsReportService
    {
        private readonly ICustomRepository<OrderEntity> _repository;
        private readonly ILogger<DailyRequestedTransactionsReportService> _logger;


        

        /// <summary>
        /// TransactionsReportService
        /// </summary>
        /// <param name="context"></param>
        /// <param name="logger"></param>
        public DailyRequestedTransactionsReportService(DEH_DEVContext context, ILogger<DailyRequestedTransactionsReportService> logger)
        {
            _repository = new CustomRepository<OrderEntity>(context);
            _logger = logger;
        }

        /// <summary>
        /// Filter
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<List<DailyRequestedTransactionsReportRowModel>> Filter(DailyRequestedTransactionsModel model)
        {
            // Log requested criteria
            _logger.LogInformation("Transactions report requested with criteria: {model}", model);

            try
            {
                var data = await GetFilteredData(model);

                var builder = BuildRows(data);

                return builder.Rows;
            }
            catch (Exception e)
            {
                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        private static DailyRequestedTransactionsReportRowBuilder BuildRows(List<OrderEntity> data)
        {
            var builder = new DailyRequestedTransactionsReportRowBuilder();
            data.ForEach(x => builder.AddData(ToReportRow(x)));
            return builder;
        }

        private static DailyRequestedTransactionsReportRowModel ToReportRow(OrderEntity entity)
        {
            return new DailyRequestedTransactionsReportRowModel
            {
                LocationCode = entity.LocationCode,
                ServicePointCode = entity.ServicePointCode,
                NotProcessed = entity.OrderStatus == OrderStatus.NotProcessed ? 1 : 0,
                InProcess = entity.OrderStatus == OrderStatus.InProcess ? 1 : 0,
                CanceledByUser = entity.OrderStatus == OrderStatus.CanceledByUser ? 1 : 0, 
                CanceledByTimeout = entity.OrderStatus == OrderStatus.CanceledByTimeout ? 1 : 0,
                WaitForDelivery = entity.OrderStatus == OrderStatus.WaitForDelivery ? 1 : 0,
                Completed = entity.OrderStatus == OrderStatus.Completed ? 1 : 0,
                Refused = entity.OrderStatus == OrderStatus.Refused ? 1 : 0,
                Unknown = entity.OrderStatus == OrderStatus.Unknown ? 1 : 0
            };
        }

        private async Task<List<OrderEntity>> GetFilteredData(DailyRequestedTransactionsModel model)
        {
            string fromDate = model.FromDate;
            string toDate = model.ToDate;

            var dtFromDate = DateHelper.FromString(fromDate);
            var dtToDate = DateHelper.FromString(toDate);

            var spCodesAll = model.ServicePointCodes.Contains("-1");

            var locCodesAll = model.LocationCodes.Contains("-1");

            var orderStatusAll = model.OrderStatuses.Contains(-1);

            var query = _repository.Query(x =>
                        (x.CreateTime >= dtFromDate && (dtToDate == null || x.CreateTime <= dtToDate))
                        &&
                        (locCodesAll == true || model.LocationCodes.Contains(x.LocationCode))
                        &&
                        (spCodesAll == true || model.ServicePointCodes.Contains(x.ServicePointCode))
                        &&
                        (orderStatusAll == true || model.OrderStatuses.Contains(x.OrderStatus))
                        );

            return await query.ToListAsync();
        }

        /// <summary>
        /// GetOrderStatus
        /// </summary>
        /// <returns></returns>
        public object GetOrderStatus()
        {
            return OrderStatus.orderStatuses.Select( x => new {Name = x.Key, Id = x.Value}).ToList();
        }

        /// <summary>
        /// GetOrderStatusName
        /// </summary>
        /// <param name="orderStatus"></param>
        /// <returns></returns>
        public static string GetOrderStatusName(int orderStatus)
        {
            return OrderStatus.orderStatuses.Where(y => y.Value == orderStatus).Select(y => y.Key).FirstOrDefault();
        }
    }
}
