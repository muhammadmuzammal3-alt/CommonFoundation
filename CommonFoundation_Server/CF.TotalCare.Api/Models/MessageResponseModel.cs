namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// The message response model.
    /// </summary>
    public class MessageResponseModel
    {
        /// <summary>
        /// Gets or sets the message id.
        /// </summary>
        public string MessageId { get; set; }

        /// <summary>
        /// Gets or sets the client id.
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// Gets or sets the message processing status.
        /// </summary>
        public string MsgProcessingStatus { get; set; }
    }
}
