using CF.Communication.Api.Models;
using CF.Communication.Api.Services.Email;
using CF.Communication.Api.Services.Email.SMTP;
using CF.Communication.Api.Services.Viber;
using CF.Communication.Core.Models;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Receiver;
using CF.Shared.Models.Helpers;
using CF.Shared.Models.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace CF.Communication.Api.Events.Handlers
{
    /// <summary>
    /// SendAlertEmailEventHandler
    /// </summary>
    public class SendAlertEmailEventHandler : IEventHandler
    {
        private readonly IMsgSender _msgService;
        private readonly SMTPOptions _options;
        private IConfiguration _config;

        /// <summary>
        /// Initializes a new instance of the <see cref="SendEmailEventHandler"/> class.
        /// </summary>
        public SendAlertEmailEventHandler(IOptions<SMTPOptions> options, IConfiguration config, IMsgSender msgService)
        {
            _config = config;
           _options = options.Value;
            _msgService = msgService;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventMsg"></param>
        /// <exception cref="System.NotImplementedException"></exception>
        public void HandlerEvent(string eventMsg)
        {
            var eventObj = JsonConvert.DeserializeObject<MQEvent<List<ChennelMessagesModel>>>(eventMsg);

            var model = eventObj.Model;

            model.ForEach(async x =>
            {
                var mailMessage = JsonConvert.DeserializeObject<MailMessageModel>(x.MessageBody);
                AlertHistoryacknowledgementModel responseQueue = new();
                responseQueue.AlertHistoryId = x.AlertHistoryId;
                if (x.IsSMS)
                {
                    if (x.SmsSmtp != null)
                    {
                        int retryCount = _config.GetValue<int>(nameof(retryCount));
                        int retryDelay = _config.GetValue<int>(nameof(retryDelay));

                        for (int i = retryCount; i > 0; i--)
                        {
                            mailMessage.To = x.Numbers;
                            var result = _msgService.SendSMSAsync(mailMessage, responseQueue, x.SmsSmtp).GetAwaiter().GetResult();
                            if (result)
                                break;

                            await Task.Delay(retryDelay);
                        }
                    }
                }
                if (x.IsViber) 
                {
                    if (x.ViberSmtp != null)
                    {
                        mailMessage.To = x.Numbers;
                        int retryCount = _config.GetValue<int>(nameof(retryCount));
                        int retryDelay = _config.GetValue<int>(nameof(retryDelay));

                        for (int i = retryCount; i > 0; i--)
                        {
                            var result = _msgService.SendViberAsync(mailMessage, responseQueue, x.ViberSmtp).GetAwaiter().GetResult();
                            if (result)
                                break;

                            await Task.Delay(retryDelay);
                        }
                    }
                }
                if (x.IsEmail)
                {
                    mailMessage.To = x.Emails;

                    int retryCount = _config.GetValue<int>(nameof(retryCount));
                    int retryDelay = _config.GetValue<int>(nameof(retryDelay));

                    for (int i = retryCount; i > 0;i--)
                    {
                        var result = _msgService.SendEmailAsync(mailMessage, responseQueue, x.EmailSmtp).GetAwaiter().GetResult();
                        if (result)
                            break;

                        await Task.Delay(retryDelay);
                    }

                }
            });
        }

    }
}
