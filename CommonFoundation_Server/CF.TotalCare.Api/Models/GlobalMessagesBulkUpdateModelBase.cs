namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when updating bulk Global messages.
    /// </summary>
    public class GlobalMessagesBulkUpdateModelBase
    {
        /// <summary>
        /// Gets or sets the Severity Id.
        /// </summary>
        public long? SeverityId { get; set; }

        /// <summary>
        /// Gets or sets the ColourId.
        /// </summary>
        public long? ColourId { get; set; }

        /// <summary>
        /// Gets or sets the Source Id.
        /// </summary>
        public long? SourceId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalCategory Id.
        /// </summary>
        public long? GlobalCategoryId { get; set; }

        /// <summary>
        /// Gets or sets the Downtime Category Setup Id.
        /// </summary>
        public long? DowntimeCategorySetupId { get; set; }
    }
}
