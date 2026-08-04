namespace CF.Communication.Api.Models
{
    /// <summary>
    /// This is a message Body
    /// </summary>
    public class MessageBodyOptions
    {
        /// <summary>
        /// Text = {message}
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Caption = "Click Here"
        /// </summary>
        public string Caption { get; set; }

        /// <summary>
        /// action = "http://example.com/"
        /// </summary>
        public string Action { get; set; }

        /// <summary>
        /// Image  = "http://aplaceholder.com/350x350"
        /// </summary>
        public string Image { get; set; }
    }
}
