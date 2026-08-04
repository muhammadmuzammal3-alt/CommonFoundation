namespace CF.Communication.Api.Models
{
    /// <summary>
    /// Flow of message
    /// </summary>
    public class FlowOptions
    {
        /// <summary>
        /// Viber or SMS flow
        /// </summary>
        public ViberOptions Viber { get; set; }
    }
}
