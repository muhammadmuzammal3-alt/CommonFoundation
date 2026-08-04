namespace CF.TransactionServer.Api.Enums
{
    /// <summary>
    /// The transaction status enum.
    /// </summary>
    public enum TransactionStatusEnum
    {
        /// <summary>
        /// HostQ table repost status id.
        /// </summary>
        HostQRepostStatusId = 0,

        /// <summary>
        /// Tlf table repost status id.
        /// </summary>
        TlfRepostStatusId = 1,

        /// <summary>
        /// Suspect transactions.
        /// </summary>
        SuspectId = 6,

        /// <summary>
        /// Manually closed transactions.
        /// </summary>
        ManuallyClosedId = 7,

        /// <summary>
        /// HostQ table manually close status id.
        /// </summary>
        HostQManuallyCloseStatusId = 91,
    }
}