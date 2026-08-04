
namespace CF.Communication.Api.Services.Email.SendGrid
{
    /// <summary>
    /// The auth message sender options.
    /// </summary>
    public class SendGridOptions
    {
        /// <summary>
        /// Gets or sets the send grid user.
        /// </summary>
        public string SendGridUser { get; set; }

        /// <summary>
        /// Gets or sets the sender email.
        /// </summary>
        public string SenderEmail { get; set; }

        /// <summary>
        /// Gets or sets the send grid key.
        /// </summary>
        public string SendGridKey { get; set; }
    }
}