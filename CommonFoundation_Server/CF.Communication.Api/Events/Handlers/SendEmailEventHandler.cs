using CF.Communication.Core.Models;
using CF.Communication.Api.Services.Email;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Receiver;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using CF.Communication.Core.Constants;

namespace CF.Communication.Api.Events.Handlers
{
    /// <summary>
    /// The send email event handler.
    /// </summary>
    public class SendEmailEventHandler : IEventHandler
    {
        private readonly IMailMsgSender _service;
        private readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SendEmailEventHandler"/> class.
        /// </summary>
        public SendEmailEventHandler(IMailMsgSender service, ILogger logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Handles the event.
        /// </summary>
        /// <param name="eventMsg">The event msg.</param>
        public void HandlerEvent(string eventMsg)
        {
            try
            {
                _logger.LogInformation("Starting processing msg from queue {QueueName}", CommunicationConstants.SendEmailQueue);

                var eventObj = JsonConvert.DeserializeObject<MQEvent<MailMessageModel>>(eventMsg);

                var model = eventObj.Model;

                _logger.LogInformation("[{CorelationId}] Decerialized msg from queue {QueueName}", model.CorelationId, CommunicationConstants.SendEmailQueue);

                SendEmailAsync(model).GetAwaiter();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to process msg from queue {QueueName}", CommunicationConstants.SendEmailQueue);

                throw;
            }
        }

        /// <summary>
        /// Sends the email async.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        private async Task SendEmailAsync(MailMessageModel model)
        {
            try
            {
                await _service.SendEmailAsync(model);

                _logger.LogInformation("[{CorelationId}] Mail Sent Successfully to following recipients: {Email_Address}", model.CorelationId, model.To);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{CorelationId}] Email cannot be sent due to following error: {Exception}",  model.CorelationId, ex.ToString());

                if (model.RetryCount > 0)
                {
                    model.RetryCount--;

                    await Task.Delay(model.RetryDelay);

                    await SendEmailAsync(model);
                }
            }
        }
    }
}
