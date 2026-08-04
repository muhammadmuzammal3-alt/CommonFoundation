namespace CF.TotalCare.Api.Constants
{
    /// <summary>
    /// The message processing status constants.
    /// </summary>
    public static class MessageProcessingStatusConstants
    {
        /// <summary>
        /// OK: the message was received and processed 
        /// </summary>
        public const string OK = nameof(OK);

        /// <summary>
        /// ERROR: an error occurred while processing the message 
        /// </summary>
        public const string ERROR = nameof(ERROR);

        /// <summary>
        /// FATAL: cannot process message.It should not be resent by TMA 
        /// </summary>
        public const string FATAL = nameof(FATAL);

        /// <summary>
        /// PROCESSED: the message is already processed 
        /// </summary>
        public const string PROCESSED = nameof(PROCESSED);
    }
}
