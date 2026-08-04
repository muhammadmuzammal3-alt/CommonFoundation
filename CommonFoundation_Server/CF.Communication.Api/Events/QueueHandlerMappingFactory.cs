using CF.Communication.Core.Constants;
using CF.Communication.Api.Events.Handlers;
using CF.Communication.Api.Services.Email;
using CF.EventBus.RabbitMQ.Receiver;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Options;
using CF.Communication.Api.Services.Email.SMTP;
using CF.Communication.Api.Services.Viber;
using Microsoft.Extensions.Configuration;

namespace CF.Communication.Api
{
    /// <summary>
    /// The queue handler mapping factory.
    /// </summary>
    public class QueueHandlerMappingFactory : IQueueHandlerMappingFactory
    {
        private readonly IMailMsgSender _service;
        private readonly IMsgSender _msgService;

        private readonly ILogger<QueueHandlerMappingFactory> _logger;
        private readonly IOptions<SMTPOptions> _options;
        private IConfiguration _config;


        /// <summary>
        /// Initializes a new instance of the <see cref="QueueHandlerMappingFactory"/> class.
        /// </summary>
        /// <param name="options"></param>
        /// <param name="provider">The service provider.</param>
        public QueueHandlerMappingFactory(IOptions<SMTPOptions> options, IServiceProvider provider)
        {
            var scope = provider.CreateScope();
            _config = scope.ServiceProvider.GetService<IConfiguration>();
            _options = options;
            _service = scope.ServiceProvider.GetService<IMailMsgSender>();
            _logger = scope.ServiceProvider.GetService<ILogger<QueueHandlerMappingFactory>>();
            _msgService = scope.ServiceProvider.GetService<IMsgSender>();
        }

        /// <summary>
        /// Gets the queue to handler mapping.
        /// </summary>
        /// <returns>A Dictionary of event handlers.</returns>
        public Dictionary<string, IEventHandler> GetQueueToHandlerMapping()
        {
            Dictionary<string, IEventHandler> result = new()
            {
                [CommunicationConstants.SendEmailQueue] = new SendEmailEventHandler(_service, _logger),
                [CommunicationConstants.MessageQueue] = new SendAlertEmailEventHandler(_options, _config, _msgService)
            };
            return result;
        }
    }
}
