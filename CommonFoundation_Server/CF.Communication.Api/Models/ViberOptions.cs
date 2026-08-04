namespace CF.Communication.Api.Models
{
    /// <summary>
    /// Viber or SMS Flow
    /// </summary>
    public class ViberOptions
    {
        /// <summary>
        /// Message Body to send
        /// </summary>
        public MessageBodyOptions Message { get; set; }

        /// <summary>
        /// Type = 108
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// ValidityPeriod = 120
        /// </summary>
        public int Validity_period { get; set; }
    }
}
