using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.Impl;
using CF.Shared.Models;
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

namespace CF.TransactionServer.Api.Services.DailyDispensedPiecesPerDenominationReport.Impl
{
    /// <summary>
    /// Daily Dispensed Pieces Per Denomination Report Service
    /// </summary>
    public class DailyDispensedPiecesPerDenominationReportService : IDailyDispensedPiecesPerDenominationReportService
    {
        private readonly ICustomRepository<OrderEntity> _repository;
        private readonly ILogger<DailyDispensedPiecesPerDenominationReportService> _logger;

        /// <summary>
        /// DailyDispensedPiecesPerDenominationReportService Constructor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="logger"></param>
        public DailyDispensedPiecesPerDenominationReportService(DEH_DEVContext context, ILogger<DailyDispensedPiecesPerDenominationReportService> logger)
        {
            _repository = new CustomRepository<OrderEntity>(context);
            _logger = logger;
        }

        /// <summary>
        /// Filter
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public async Task<List<DailyDispensedPiecesPerDenominationReportRowModel>> Filter(DailyDispensedModel model)
        {
            // Log requested criteria
            _logger.LogInformation("Transactions report requested with criteria: {model}", model);

            try
            {
                var data = await GetFilteredData(model);

                var builder = BuildRows(data, model.CashOutType);

                return builder.Rows;
            }
            catch (Exception e)
            {
                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        private async Task<List<OrderEntity>> GetFilteredData(DailyDispensedModel model)
        {
            string fromDate = model.FromDate;
            string toDate = model.ToDate;

            var dtFromDate = DateHelper.FromString(fromDate);
            var dtToDate = DateHelper.FromString(toDate);

            var spCodesAll = model.ServicePointCodes.Contains("-1");

            var locCodesAll = model.LocationCodes.Contains("-1");

            var query = _repository.Query(x =>
                        (x.CreateTime >= dtFromDate && (dtToDate == null || x.CreateTime <= dtToDate))
                        &&
                        (locCodesAll == true || model.LocationCodes.Contains(x.LocationCode))
                        &&
                        (spCodesAll == true || model.ServicePointCodes.Contains(x.ServicePointCode))
                        ).Include(x => x.CashOut)
                            .ThenInclude(x => x.OrderPaymentType);

            return await query.ToListAsync();
        }

        private static DailyDispensedPiecesPerDenominationReportRowBuilder BuildRows(List<OrderEntity> data, List<string> cashOutType)
        {
            var builder = new DailyDispensedPiecesPerDenominationReportRowBuilder();
            data.ForEach(x =>
            {
                bool change = false;
                bool returendToCustomer = false;

                //filter on cashout depending on order statues (change (5) / returendToCustomer (2,3))
                if (cashOutType.Contains("1"))
                    change = x.OrderStatus.Equals(5);

                if (cashOutType.Contains("2"))
                    returendToCustomer = x.OrderStatus.Equals(2) || x.OrderStatus.Equals(3);

                if(cashOutType.Contains("-1") || change || returendToCustomer)
                    builder.AddData(ToReportRow(x));
            });
            return builder;
        }

        private static DailyDispensedPiecesPerDenominationReportRowModel ToReportRow(OrderEntity entity)
        {
            var finalList = entity.CashOut.Select(x => new { x.Denomination, x.Items }).ToList();

            //Get duplicate value
            var duplicates = finalList.Select(x => x.Denomination)
                                      .GroupBy(s => s)
                                      .SelectMany(grp => grp.Skip(1)).Distinct().ToList();

            //Adding Items and removing duplicate denominations
            duplicates.ForEach(x =>
            {
                var sumItems = finalList.FindAll(y => y.Denomination.Equals(x)).Sum(z => z.Items);

                finalList.RemoveAll(y => y.Denomination.Equals(x));

                finalList.Add(new { Denomination = x, Items = sumItems });

            });

            return new DailyDispensedPiecesPerDenominationReportRowModel
            {
                LocationCode = entity.LocationCode,
                ServicePointCode = entity.ServicePointCode,
                DenominationItems = finalList.ToDictionary(x => x.Denomination.ToString().Replace('.','_'), y => y.Items) 
            };
        }
    }
}
