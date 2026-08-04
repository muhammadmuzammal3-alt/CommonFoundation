using CF.EventBus.RabbitMQ.Config;
using CF.EventBus.RabbitMQ.Event;
using CF.Shared.Models.Helpers;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;

namespace CF.EventBus.RabbitMQ.Sender.Impl
{
    /// <summary>
    /// The event sender implementation.
    /// </summary>
    public class EventSender : IEventSender
    {
        private readonly string _hostname;
        private readonly string _username;
        private readonly string _password;

        /// <summary>
        /// Initializes a new instance of the <see cref="EventSender"/> class.
        /// </summary>
        /// <param name="rabbitMqOptions">The rabbit mq configuration options.</param>
        public EventSender(IOptions<RabbitMqConfiguration> rabbitMqOptions)
        {
            _hostname = rabbitMqOptions.Value.Hostname;
            _username = rabbitMqOptions.Value.UserName;
            _password = EncryptionHelper.DecryptString(rabbitMqOptions.Value.Password);
        }

        /// <summary>
        /// Sends the event.
        /// </summary>
        /// <param name="mqEvent">The mq event.</param>
        /// <returns>An EventSenderStatus enumeration value.</returns>
        public EventSenderStatus SendEvent<TModel>(MQEvent<TModel> mqEvent)
        {
            var factory = new ConnectionFactory()
            {
                HostName = _hostname,
                UserName = _username,
                Password = _password
            };

            try
            {
                using (var connection = factory.CreateConnection())
                {
                    using (var channel = connection.CreateModel())
                    {
                        channel.QueueDeclare(queue: mqEvent.QueueName,
                            durable: false,
                            exclusive: false,
                            autoDelete: false,
                            arguments: null);

                        var json = JsonConvert.SerializeObject(mqEvent);
                        var body = Encoding.UTF8.GetBytes(json);

                        var properties = channel.CreateBasicProperties();
                        properties.Persistent = true;

                        channel.BasicPublish(exchange: string.Empty,
                            routingKey: mqEvent.QueueName,
                            basicProperties: properties,
                            body: body);
                    }
                }
            }
            catch
            {
                throw;
            }

            return EventSenderStatus.Success;
        }
    }
}
