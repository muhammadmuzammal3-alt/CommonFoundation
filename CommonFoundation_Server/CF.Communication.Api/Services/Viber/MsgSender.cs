using CF.Communication.Api.Models;
using CF.Communication.Api.Services.Email.SMTP;
using CF.Communication.Core.Constants;
using CF.Communication.Core.Models;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models.Helpers;
using CF.Shared.Models.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using MailKit.Security;

namespace CF.Communication.Api.Services.Viber
{
    /// <summary>
    /// This is viber sender
    /// </summary>
    public class MsgSender : IMsgSender
    {
        private readonly ILogger<MsgSender> _logger;
        private readonly SMTPOptions _options;
        private readonly IEventSender _sender;
        private readonly IHttpClientFactory _httpClient;
        private IConfiguration _config;

        /// <summary>
        /// Initializes a new instance of the <see cref="MsgSender"/> class.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="sender"></param>
        /// <param name="provider"></param>
        /// <param name="httpClientFactory"></param>
        public MsgSender(IOptions<SMTPOptions> options, ILogger<MsgSender> logger, IEventSender sender,
                                    IServiceProvider provider, IHttpClientFactory httpClientFactory)
        {
            var scope = provider.CreateScope();
            _config = scope.ServiceProvider.GetService<IConfiguration>();

            _httpClient = httpClientFactory;
            _options = options.Value;
            _logger = logger;
            _sender = sender;
        }

        /// <summary>
        /// Sends the Viber async.
        /// </summary>
        /// <param name="mailMessage">The mail message.</param>
        /// <param name="responseQueue"></param>
        /// <param name="viberSetting"></param>
        /// <returns>A Task.</returns>
        public async Task<bool> SendViberAsync(MailMessageModel mailMessage, AlertHistoryacknowledgementModel responseQueue, ViberAlertUpdateModel viberSetting)
        {
            try
            {
                HttpResponseMessage response = new();
                bool exception = false;
                var result = mailMessage.To.Select(async y =>
                {
                    var msg = JsonConvert.DeserializeObject<MessageOptions>(viberSetting.JsonTemplate);
                    msg.Url = viberSetting.Url;
                    msg.HeaderValue = viberSetting.ApiKey;
                    msg.Flow = msg.Flow.Select(x =>
                    {
                        x.Viber.Message.Text = mailMessage.HtmlBody;
                        return x;
                    }).ToList();
                    msg.Destination = y;
                    HttpRequestMessage request = new()
                    {
                        Method = HttpMethod.Post,
                        RequestUri = new Uri(viberSetting.Url),
                        Content = new StringContent(JsonConvert.SerializeObject(msg))
                    };
                    request.Headers.Add("API-Token", msg.HeaderValue);
                    var httpClient = _httpClient.CreateClient();
                    
                    try
                    {
                        response = await httpClient.SendAsync(request);

                    }
                    catch
                    {
                        responseQueue.Status = 3;
                        _sender.SendEvent(new MQEvent<AlertHistoryacknowledgementModel>(CommunicationConstants.AlertHistoryAchnowledge, responseQueue));
                        exception = true;
                        return null;
                    }
                    var responseString = await response.Content.ReadAsStringAsync();

                    _logger.LogInformation("Viber Body: '{HtmlBody}', To '{y}", mailMessage.HtmlBody, y);
                    return y;
                }).ToList();
                if (response.IsSuccessStatusCode && !exception)
                {
                    responseQueue.Status = 1;
                    _sender.SendEvent(new MQEvent<AlertHistoryacknowledgementModel>(CommunicationConstants.AlertHistoryAchnowledge, responseQueue));
                    return false;

                }
                else
                {
                    responseQueue.Status = 3;
                    _sender.SendEvent(new MQEvent<AlertHistoryacknowledgementModel>(CommunicationConstants.AlertHistoryAchnowledge, responseQueue));
                    return false;

                }
            }
            catch (Exception ex)
            {
                if (mailMessage.To != null && mailMessage.To.Count > 0)
                    foreach (var item in mailMessage.To)
                        _logger.LogError(ex, "[{CorelationId}] Unable to send Viber To: {To}", mailMessage.CorelationId, item);

                _logger.LogError(ex, "[{CorelationId}] Unable to send Viber : {Error}", mailMessage.CorelationId, ex.ToString());
             
                responseQueue.Status = 3;
                _sender.SendEvent(new MQEvent<AlertHistoryacknowledgementModel>(CommunicationConstants.AlertHistoryAchnowledge, responseQueue));
                return false;
            }

        }

        /// <summary>
        /// Sends the SMS async.
        /// </summary>
        /// <param name="mailMessage">The mail message.</param>
        /// <param name="responseQueue"></param>
        /// <param name="smsSetting"></param>
        /// <returns>A Task.</returns>
        public async Task<bool> SendSMSAsync(MailMessageModel mailMessage, AlertHistoryacknowledgementModel responseQueue, SMSAlertUpdateModel smsSetting)
        {
            try
            {
                HttpResponseMessage response = new();
                bool exception = false;
                var result = mailMessage.To.Select(async y =>
                {
                    var msg = JsonConvert.DeserializeObject<MessageOptions>(smsSetting.JsonTemplate);
                    msg.Url = smsSetting.Url;
                    msg.HeaderValue = smsSetting.ApiKey;
                    msg.Flow = msg.Flow.Select(x =>
                    {
                        x.Viber.Message.Text = mailMessage.HtmlBody;
                        return x;
                    }).ToList();
                    msg.Destination = y;

                    HttpRequestMessage request = new()
                    {
                        Method = HttpMethod.Post,
                        RequestUri = new Uri(smsSetting.Url),
                        Content = new StringContent(JsonConvert.SerializeObject(msg))
                    };
                    request.Headers.Add("API-Token", msg.HeaderValue);

                    var httpClient = _httpClient.CreateClient();
                    try
                    {
                        response = await httpClient.SendAsync(request);

                    }
                    catch
                    {
                        responseQueue.Status = 3;
                        _sender.SendEvent(new MQEvent<AlertHistoryacknowledgementModel>(CommunicationConstants.AlertHistoryAchnowledge, responseQueue));
                        exception = true;
                        return null;
                    }
                    var responseString = await response.Content.ReadAsStringAsync();

                    _logger.LogInformation("SMS Body: '{HtmlBody}', To '{y}", mailMessage.HtmlBody, y);
                    return y;
                }).ToList();
                if (response.IsSuccessStatusCode && !exception)
                {
                    responseQueue.Status = 1;
                    _sender.SendEvent(new MQEvent<AlertHistoryacknowledgementModel>(CommunicationConstants.AlertHistoryAchnowledge, responseQueue));
                    return true;
                }
                else
                {
                    responseQueue.Status = 3;
                    _sender.SendEvent(new MQEvent<AlertHistoryacknowledgementModel>(CommunicationConstants.AlertHistoryAchnowledge, responseQueue));
                    return false;
                }

            }
            catch (HttpRequestException ex)
            {
                if (mailMessage.To != null && mailMessage.To.Count > 0)
                    foreach (var item in mailMessage.To)
                        _logger.LogError(ex, "[{CorelationId}] Unable to send SMS To: {To}", mailMessage.CorelationId, item);

                _logger.LogError(ex, "[{CorelationId}] Unable to send SMS : {Error}", mailMessage.CorelationId, ex.ToString());
                responseQueue.Status = 3;
                _sender.SendEvent(new MQEvent<AlertHistoryacknowledgementModel>(CommunicationConstants.AlertHistoryAchnowledge, responseQueue));
                return false;
            }
            
        }

        /// <summary>
        /// Sends the email async.
        /// </summary>
        /// <param name="mailMessage">The mail message.</param>
        /// <param name="responseQueue"></param>
        /// <param name="emailSmtp"></param>
        /// <returns>A Task.</returns>
        public async Task<bool> SendEmailAsync(MailMessageModel mailMessage, AlertHistoryacknowledgementModel responseQueue, EmailAlertUpdateModel? emailSmtp)
        {
          
            using (SmtpClient client = new())
            {
                try
                {
                    var email = new MimeMessage
                    {
                        Sender = new MailboxAddress(_options.DisplayName, emailSmtp != null?emailSmtp.SenderEmail: _options.From)
                    };
                    mailMessage.To.ForEach(x => email.To.Add(MailboxAddress.Parse(x)));
                    email.Subject = mailMessage.Subject;
                    var builder = new BodyBuilder
                    {
                        HtmlBody = mailMessage.HtmlBody
                    };
                    email.Body = builder.ToMessageBody();

                    await client.ConnectAsync(emailSmtp != null ? emailSmtp.SmtpServer : _options.Server,
                                                (int)(emailSmtp != null ? emailSmtp.Port : _options.Port),
                                                GetConnectionSecurity(emailSmtp?.ConnectionSecurityId));

                    await client.AuthenticateAsync(new NetworkCredential(emailSmtp != null ? emailSmtp.Username : _options.Username,
                                                EncryptionHelper.DecryptString(emailSmtp != null ? emailSmtp.Password : _options.Password)));

                    await client.SendAsync(email);
                    await client.DisconnectAsync(true);

                    _logger.LogInformation("[{CorelationId}] Sending a new email with subject '{MailSubject}' to '{MailRecipients}'...", mailMessage.CorelationId, email.Subject, string.Join(",", mailMessage.To.ToArray()));
                    responseQueue.Status = 1;
                    _sender.SendEvent(new MQEvent<AlertHistoryacknowledgementModel>(CommunicationConstants.AlertHistoryAchnowledge, responseQueue));
                    return true;
                }
                catch (Exception ex)
                {
                    if (mailMessage.To != null && mailMessage.To.Count > 0)
                        foreach (var item in mailMessage.To)
                            _logger.LogError(ex, "[{CorelationId}] Unable to send email To: {To}", mailMessage.CorelationId, item);

                    _logger.LogError(ex, "[{CorelationId}] Unable to send email : {Error}", mailMessage.CorelationId, ex.ToString());

                    responseQueue.Status = 3;
                    _sender.SendEvent(new MQEvent<AlertHistoryacknowledgementModel>(CommunicationConstants.AlertHistoryAchnowledge, responseQueue));

                }
            }

            return false;
        }

        private static SecureSocketOptions GetConnectionSecurity(int? connectionSecurityId)
        {
            if (connectionSecurityId == null) return SecureSocketOptions.StartTls;
            else if (connectionSecurityId == 1) return SecureSocketOptions.None;
            else if (connectionSecurityId == 2) return SecureSocketOptions.StartTlsWhenAvailable;
            else if (connectionSecurityId == 3) return SecureSocketOptions.StartTls;
            else return SecureSocketOptions.SslOnConnect;
        }
    }
}
