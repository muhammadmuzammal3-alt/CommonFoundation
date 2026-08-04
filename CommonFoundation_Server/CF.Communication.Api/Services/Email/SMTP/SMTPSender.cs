using CF.Communication.Api.Models;
using CF.Communication.Core.Models;
using CF.Shared.Models.Helpers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace CF.Communication.Api.Services.Email.SMTP
{
    /// <summary>
    /// The SMTP sender.
    /// </summary>
    public class SMTPSender : IMailMsgSender
    {
        private readonly SMTPOptions _options;
        private readonly ILogger<SMTPSender> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SMTPSender"/> class.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <param name="logger">The logger.</param>
        public SMTPSender(IOptions<SMTPOptions> options, ILogger<SMTPSender> logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        /// <summary>
        /// Sends the email async.
        /// </summary>
        /// <param name="mailMessage">The mail message.</param>
        /// <returns>A Task.</returns>
        public async Task SendEmailAsync(MailMessageModel mailMessage)
        {
            var client = new SmtpClient
            {
                Port = _options.Port,
                Host = _options.Server,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_options.Username, EncryptionHelper.DecryptString(_options.Password))
            };

            var mm = new MailMessage()
            {
                From = new MailAddress(_options.From, _options.DisplayName),
                BodyEncoding = UTF8Encoding.UTF8,
                IsBodyHtml = true,
                DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure,
                Subject = mailMessage.Subject,
                Body = mailMessage.Body
            };
            mailMessage.To.ForEach(x => mm.To.Add(new MailAddress(x)));
            if (!_options.SSLEnabled) client.EnableSsl = false;
            try
            {
                _logger.LogInformation("[{CorelationId}] Sending a new email with subject '{MailSubject}' to '{MailRecipients}'...", mailMessage.CorelationId, mm.Subject, string.Join(",", mailMessage.To.ToArray()));
                await client.SendMailAsync(mm);
            }
            catch (Exception ex)
            {
                if (mailMessage.To != null && mailMessage.To.Count > 0)
                    foreach (var item in mailMessage.To)
                        _logger.LogError(ex, "[{CorelationId}] Unable to send email To: {To}", mailMessage.CorelationId, item);

                _logger.LogError(ex, "[{CorelationId}] Unable to send email : {Error}", mailMessage.CorelationId, ex.ToString());

                throw;
            }
        }

        /// <summary>
        /// Sends the email async.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <param name="subject">The subject.</param>
        /// <param name="htmlMessage">The html message.</param>
        /// <returns>A Task.</returns>
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            await SendEmailAsync(new MailMessageModel(Guid.NewGuid().ToString())
            {
                To = new List<string> { email },
                Subject = subject,
                Body = htmlMessage
            });
        }

    }
}
