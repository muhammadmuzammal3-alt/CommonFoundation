namespace CF.TotalCare.Api.Models
{
    public class MessageAndCodeModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the Global Code.
        /// </summary>
        public string MessageCode { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the IsGlobalMessages.
        /// </summary>
        public bool IsGlobalMessages { get; set; } =true;

    }
}
