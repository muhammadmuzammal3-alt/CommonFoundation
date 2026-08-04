using System.Collections.Generic;

namespace CF.Communication.Core.Models
{
    /// <summary>
    /// The mail message model.
    /// </summary>
    public class MailMessageModel
    {
        /// <summary>
        /// Gets the corelation id.
        /// </summary>
        public string CorelationId { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MailMessageModel"/> class.
        /// </summary>
        /// <param name="corelationId">The corelation id.</param>
        public MailMessageModel(string corelationId)
        {
            CorelationId = corelationId;
        }

        /// <summary>
        /// Gets or sets the email addresses to whom email is to be sent.
        /// </summary>
        public List<string> To { get; set; } = new List<string>();

        /// <summary>
        /// Gets or sets the subject of the email.
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the body of the email.
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// Gets or sets the HtmlBody.
        /// </summary>
        public string HtmlBody { get; set; }

        /// <summary>
        /// Gets or sets the retry count.
        /// Number of times email sender should try to send emails.
        /// </summary>
        public int RetryCount { get; set; } = 3;

        /// <summary>
        /// Gets or sets the retry delay in milliseconds.
        /// </summary>
        public int RetryDelay { get; set; } = 1000 * 15 /*Second(s)*/;
    }
}
