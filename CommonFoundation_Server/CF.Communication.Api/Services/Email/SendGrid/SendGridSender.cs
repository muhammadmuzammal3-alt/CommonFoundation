using CF.Communication.Core.Models;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Communication.Api.Services.Email.SendGrid
{
    /// <summary>
    /// The email sender.
    /// </summary>
    public class SendGridSender : IMailMsgSender
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SendGridSender"/> class.
        /// </summary>
        /// <param name="optionsAccessor">The configuration options accessor.</param>
        public SendGridSender(IOptions<SendGridOptions> optionsAccessor)
        {
            Options = optionsAccessor.Value;
        }

        /// <summary>
        /// Gets the configuration options.
        /// </summary>
        public SendGridOptions Options { get; }

        /// <summary>
        /// Sends the email async.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <param name="subject">The subject.</param>
        /// <param name="message">The message.</param>
        /// <returns>A Task.</returns>
        public Task SendEmailAsync(string email, string subject, string message)
        {
            return Execute(Options.SendGridKey, subject, message, new List<EmailAddress>
            {
                new EmailAddress(email)
            });
        }

        /// <summary>
        /// Sends the email async.
        /// </summary>
        /// <param name="mailMessage">The mail message.</param>
        /// <returns>A Task.</returns>
        public Task SendEmailAsync(MailMessageModel mailMessage)
        {
            string apiKey = Options.SendGridKey;
            string subject = mailMessage.Subject;
            string message = mailMessage.Body;

            var emails = new List<EmailAddress>();
            mailMessage.To?.ForEach(x => emails.Add(new EmailAddress(x)));

            return Execute(apiKey, subject, message, emails);
        }

        /// <summary>
        /// Executes the email sending using send grid.
        /// </summary>
        /// <param name="apiKey">The api key.</param>
        /// <param name="subject">The subject.</param>
        /// <param name="message">The message.</param>
        /// <param name="emails">The email.</param>
        /// <returns>A Task.</returns>
        private Task Execute(string apiKey, string subject, string message, List<EmailAddress> emails)
        {
            var client = new SendGridClient(apiKey);
            var from = new EmailAddress(Options.SenderEmail, Options.SendGridUser);

            var plainTextContent = message;
            var htmlContent = message;

            SendGridMessage msg;

            if (emails.Count > 0)
                msg = MailHelper.CreateSingleEmailToMultipleRecipients(from, emails, subject, plainTextContent, htmlContent);
            else
                msg = MailHelper.CreateSingleEmail(from, emails[0], subject, plainTextContent, htmlContent);

            return client.SendEmailAsync(msg);
        }
    }
}