namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// The TMA response body model.
    /// </summary>
    public class TMAResponseBodyModel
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

        /// <summary>
        /// Gets or sets the message processing status.
        /// </summary>
        public string MsgProcessingDescription { get; set; }
    }
}
