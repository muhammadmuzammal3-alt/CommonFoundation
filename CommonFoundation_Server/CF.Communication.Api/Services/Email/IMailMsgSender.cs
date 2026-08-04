using CF.Communication.Api.Models;
using CF.Communication.Core.Models;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace CF.Communication.Api.Services.Email
{
    /// <summary>
    /// The mail message sender.
    /// </summary>
    public interface IMailMsgSender : IEmailSender
    {
        /// <summary>
        /// Sends the email async.
        /// </summary>
        /// <param name="mailMessage">The mail message.</param>
        /// <returns>A Task.</returns>
        Task SendEmailAsync(MailMessageModel mailMessage);
    }
}
