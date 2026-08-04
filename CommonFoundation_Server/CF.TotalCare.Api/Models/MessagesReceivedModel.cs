namespace CF.TotalCare.Api.Models
{
    public class MessagesReceivedModel
    {

        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Gets or sets the Message Id.
        /// </summary>
        public string MessageId { get; set; }

        /// <summary>
        /// Gets or sets the RequestBody.
        /// </summary>
        public string RequestBody { get; set; }


    }
}
