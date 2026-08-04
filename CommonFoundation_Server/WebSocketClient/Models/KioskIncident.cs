namespace WebSocketClient.Models
{
    /// <summary>
    /// The kiosk incident.
    /// </summary>
    public class KioskIncident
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
        /// Gets or sets the date time occured.
        /// </summary>
        public long DateTimeOccured { get; set; }

        /// <summary>
        /// Gets or sets the message code.
        /// </summary>
        public string MessageCode { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the terminal vendor.
        /// </summary>
        public string TerminalVendor { get; set; }

        /// <summary>
        /// Gets or sets the terminal type.
        /// </summary>
        public string TerminalType { get; set; }
    }
}
