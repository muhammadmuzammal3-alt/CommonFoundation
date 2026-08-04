namespace CF.TotalCare.Api.Models
{
    public class AlertUpdateModel: AlertAddModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool IsActive { get; set; }

        public long AlertNotificationId { get; set; }
    }
}
