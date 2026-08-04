namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// The kiosk incident model.
    /// </summary>
    public class KioskIncidentModel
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
        public string DateTimeOccured { get; set; }

        /// <summary>
        /// Gets or sets the message code.
        /// </summary>
        public string MessageCode { get; set; }

        /// <summary>
        /// Gets or sets the AdditionalData.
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

        /// <summary>
        /// Gets or sets the message code.
        /// </summary>
        public string GlobalMessageCode { get; set; }
    }
}
