using CF.Communication.Core.Models;
using CF.Shared.Models.Models;
using System.Threading.Tasks;

namespace CF.Communication.Api.Services.Viber
{
    /// <summary>
    /// Viber Interface
    /// </summary>
    public interface IMsgSender
    {
        /// <summary>
        /// Send viber 
        /// </summary>
        /// <param name="mailMessage"></param>
        /// <param name="responseQueue"></param>
        /// <param name="viberSetting"></param>
        Task<bool> SendViberAsync(MailMessageModel mailMessage, AlertHistoryacknowledgementModel responseQueue, ViberAlertUpdateModel? viberSetting);

        /// <summary>
        /// Send SMS
        /// </summary>
        /// <param name="mailMessage"></param>
        /// <param name="responseQueue"></param>
        /// <param name="smsSetting"></param>
        Task<bool> SendSMSAsync(MailMessageModel mailMessage, AlertHistoryacknowledgementModel responseQueue, SMSAlertUpdateModel? smsSetting);

        /// <summary>
        /// Send Email
        /// </summary>
        /// <param name="mailMessage"></param>
        /// <param name="responseQueue"></param>
        /// <param name="emailSmtp"></param>
        /// <returns></returns>
        Task<bool> SendEmailAsync(MailMessageModel mailMessage, AlertHistoryacknowledgementModel responseQueue, EmailAlertUpdateModel? emailSmtp);

    }
}
