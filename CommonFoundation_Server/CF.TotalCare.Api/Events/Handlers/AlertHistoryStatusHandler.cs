using CF.Domain.Core.Repository;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Receiver;
using CF.Shared.Models.Models;
using CF.TotalCare.Api.Services.AlertHistory;
using CF.TotalCare.Domain.Entities;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace CF.TotalCare.Api.Events.Handlers
{
    public class AlertHistoryStatusHandler : IEventHandler
    {
        private readonly ILogger<AlertHistoryStatusHandler> _logger;
        private readonly ICustomEntityRepository<AlertHistoryEntity> _alertHistoryRepository;
        private readonly IAlertHistory _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="SendEmailEventHandler"/> class.
        /// </summary>
        public AlertHistoryStatusHandler(ILogger<AlertHistoryStatusHandler> logger, IAlertHistory service, ICustomEntityRepository<AlertHistoryEntity> alertHistoryRepository)
        {
            _alertHistoryRepository = alertHistoryRepository;
            _logger = logger;
            _service = service;
        }

        public void HandlerEvent(string eventMsg)
        {
            try
            {
                _logger.LogInformation("Starting processing msg from queue {QueueName}", "alert_history_achnowledge");

                var eventObj = JsonConvert.DeserializeObject<MQEvent<AlertHistoryacknowledgementModel>>(eventMsg);

                var model = eventObj.Model;

                _service.Update(model);

                _logger.LogInformation("Decerialized msg from queue 'Alert History Achnowledge'");

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to process msg from queue 'Alert History Achnowledge'");

                throw;
            }
        }
    }
}
