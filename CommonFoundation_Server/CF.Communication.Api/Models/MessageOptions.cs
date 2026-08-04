using System.Collections.Generic;

namespace CF.Communication.Api.Models
{
    /// <summary>
    /// Json to send on URL
    /// </summary>
    public class MessageOptions
    {
        /// <summary>
        /// Url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// HeaderName
        /// </summary>
        public string HeaderName { get; set; }

        /// <summary>
        /// HeaderValue
        /// </summary>
        public string HeaderValue { get; set; }

        /// <summary>
        /// Chennel = B9oD47
        /// </summary>
        public string Chennel { get; set; }

        /// <summary>
        /// unique_id = "auto"
        /// </summary>
        public string Unique_id { get; set; }

        /// <summary>
        /// Destination = MobileNumber
        /// </summary>
        public string Destination { get; set; }

        /// <summary>
        /// Flow of message
        /// </summary>
        public List<FlowOptions> Flow { get; set; }
    }
}
