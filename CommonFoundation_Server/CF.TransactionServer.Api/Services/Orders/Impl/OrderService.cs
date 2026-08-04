
using AutoMapper;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.Impl;
using CF.EventBus.RabbitMQ.Sender;
using CF.TransactionServer.Domain.Database;
using CF.TransactionServer.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TestPlugin.PickUP;

namespace CF.TransactionServer.Api.Services.Orders.Impl
{
    /// <summary>
    /// The Orders service.
    /// </summary>
    public class OrderService : IOrderServices
    {
        private readonly IEventSender _sender;
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly ICustomRepository<OrderEntity> _ordersRepository;
        private readonly ICustomRepository<OrderImbalanceEntity> _imbalanceRepository;
        private readonly ICustomRepository<CashInEntity> _cashInRepository;
        private readonly ICustomRepository<CashOutEntity> _cashOutRepository;
        private readonly ICustomRepository<OrderPaymentTypeEntity> _paymentTypeRepository;
        private readonly string _userName;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="httpContext">The http context.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="mapper">The mapper.</param>
        public OrderService(DEH_DEVContext context,
            IEventSender sender,
            IMapper mapper,
            IHttpContextAccessor httpContext,
            ILogger<OrderService> logger)
        {
            _ordersRepository = new CustomRepository<OrderEntity>(context);
            _cashInRepository = new CustomRepository<CashInEntity>(context);
            _cashOutRepository = new CustomRepository<CashOutEntity>(context);
            _imbalanceRepository = new CustomRepository<OrderImbalanceEntity>(context);
            _paymentTypeRepository = new CustomRepository<OrderPaymentTypeEntity>(context);

            _sender = sender;
            _logger = logger;
            _mapper = mapper;
            _userName = httpContext.HttpContext.Request.Headers["UserName"];
            _userName = string.IsNullOrWhiteSpace(_userName) ? "System" : _userName;
        }

        /// <summary>
        /// service to place order the order.
        /// </summary>
        /// <param name="model">The OrderExtModel model.</param>
        /// <returns>A Task(Guid Id).</returns>
        public async Task<Guid> PostOrderAsync(OrderExtModel model)
        {
            // log information
            _logger.LogInformation("Saving Order Id: {0}", model.OrderId);

            await using var trans = _ordersRepository.GetTransaction(System.Data.IsolationLevel.ReadUncommitted);
            try
            {
                //saving order
                var entityOrder = _mapper.Map<OrderEntity>(model);
                _ordersRepository.Insert(entityOrder);
                _ordersRepository.SaveChanges(_userName);

                foreach (var payment in model.PaymentTypes)
                {
                    //storing orders payment type
                    var paymentTypeId = SaveOrderPaymentType(payment, entityOrder.Id);

                    //storing list of cashIns
                    SaveCashIns(payment.CashIns, entityOrder.Id, paymentTypeId);

                    //storing list of  cashouts
                    SaveCashOuts(payment.CashOuts, entityOrder.Id, paymentTypeId);

                    //storing list of  imbalances
                    SaveImbalances(payment.Imbalances, entityOrder.Id, paymentTypeId);
                }

                await trans.CommitAsync();

                // Log successfully insert
                _logger.LogInformation("Order with Id: {Id} added successfully!", model.OrderId);

                return entityOrder.Id;
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
                _logger.LogError(e, "Following error occurred while adding order Id: {Id}, Message: {Message}, Exception: {Exception}", 
                                    model.OrderId, e.Message, e.ToString());

                // re throw exception
                throw;
            }
        }

        /// <summary>
        /// save list of order cash Ins
        /// </summary>
        /// <param name="payment">The OrderPaymentTypeExtModel model</param>
        /// <param name="orderId">RThe orderId</param>
        /// <returns>Guid Id of OrderPaymentTypeEntity .</returns>
        private Guid SaveOrderPaymentType(OrderPaymentTypeExtModel payment, Guid orderId)
        {
            payment.OrderId = orderId;
            var entityPaymentType = _mapper.Map<OrderPaymentTypeEntity>(payment);
            _paymentTypeRepository.Insert(entityPaymentType);
            _paymentTypeRepository.SaveChanges(_userName);
            return entityPaymentType.Id;
        }

        /// <summary>
        /// save list of order cash Ins
        /// </summary>
        /// <param name="cashIns">List of cashins</param>
        /// <param name="orderId">RThe orderId</param>
        /// <param name="paymentTypeId">The paymentTypeId</param>
        /// <returns>void.</returns>
        private void SaveCashIns(List<CashInModel> cashIns, Guid orderId, Guid paymentTypeId)
        {
            //saving orders payment type
            foreach (var cashIn in cashIns)
            {
                cashIn.OrderId = orderId;
                cashIn.PaymentTypeId = paymentTypeId;
                var entityCashIn = _mapper.Map<CashInEntity>(cashIn);
                _cashInRepository.Insert(entityCashIn);
            }
            _cashInRepository.SaveChanges(_userName);
        }

        /// <summary>
        /// save list of order cash Outs
        /// </summary>
        /// <param name="cashOuts">List of cashOuts</param>
        /// <param name="orderId">RThe orderId</param>
        /// <param name="paymentTypeId">The paymentTypeId</param>
        /// <returns>void.</returns>
        private void SaveCashOuts(List<CashOutModel> cashOuts, Guid orderId, Guid paymentTypeId)
        {
            foreach (var cashOut in cashOuts)
            {
                cashOut.OrderId = orderId;
                cashOut.PaymentTypeId = paymentTypeId;
                var entityCashOut = _mapper.Map<CashOutEntity>(cashOut);
                _cashOutRepository.Insert(entityCashOut);
            }
            _cashOutRepository.SaveChanges(_userName);
        }

        /// <summary>
        /// save list of order Imbalances
        /// </summary>
        /// <param name="OrderImbalances">List of OrderImbalances</param>
        /// <param name="orderId">RThe orderId</param>
        /// <param name="paymentTypeId">The paymentTypeId</param>
        /// <returns>void.</returns>
        private void SaveImbalances(List<OrderImbalance> OrderImbalances, Guid orderId, Guid paymentTypeId)
        {
            //saving orders payment type
            foreach (var imbalance in OrderImbalances)
            {
                imbalance.OrderId = orderId;
                imbalance.PaymentTypeId = paymentTypeId;
                var entityOrderImbalance = _mapper.Map<OrderImbalanceEntity>(imbalance);
                _imbalanceRepository.Insert(entityOrderImbalance);
            }
            _imbalanceRepository.SaveChanges(_userName);
        }
    }
}
