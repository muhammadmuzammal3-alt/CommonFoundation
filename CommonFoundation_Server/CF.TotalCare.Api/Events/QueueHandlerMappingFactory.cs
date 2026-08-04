using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Receiver;
using CF.TotalCare.Api.Events.Handlers;
using CF.TotalCare.Api.Services.AlertHistory;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Events
{
    public class QueueHandlerMappingFactory : IQueueHandlerMappingFactory
    {
        private readonly ILogger<AlertHistoryStatusHandler> _logger;
        private readonly ICustomEntityRepository<AlertHistoryEntity> _alertHistoryRepository;
        private readonly IAlertHistory _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="QueueHandlerMappingFactory"/> class.
        /// </summary>
        /// <param name="options"></param>
        /// <param name="provider">The service provider.</param>
        public QueueHandlerMappingFactory(IServiceProvider provider)
        {
            var scope = provider.CreateScope();
            _service = scope.ServiceProvider.GetService<IAlertHistory>();
            var context = scope.ServiceProvider.GetService<TotalCareContext>();
            _alertHistoryRepository = new CustomEntityRepository<AlertHistoryEntity>(context);
            _logger = scope.ServiceProvider.GetService<ILogger<AlertHistoryStatusHandler>>();
        }

        /// <summary>
        /// Gets the queue to handler mapping.
        /// </summary>
        /// <returns>A Dictionary of event handlers.</returns>
        public Dictionary<string, IEventHandler> GetQueueToHandlerMapping()
        {
            Dictionary<string, IEventHandler> result = new()
            {
                ["alert_history_achnowledge"] = new AlertHistoryStatusHandler(_logger, _service, _alertHistoryRepository)
            };
            return result;
        }
    }
}
