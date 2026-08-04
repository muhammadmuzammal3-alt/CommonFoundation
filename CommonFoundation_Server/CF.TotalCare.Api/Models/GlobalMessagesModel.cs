using CF.Shared.Models.Models;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when retriving Global messages.
    /// </summary>
    public class GlobalMessagesModel : GlobalMessagesAddModel
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the GlobalCategory.
        /// </summary>
        public GlobalCategoryModel GlobalCategory { get; set; }

        /// <summary>
        /// Gets or sets the GlobalCategory.
        /// </summary>
        public DowntimeCategoryListModel? DowntimeMessageCategory { get; set; }

        /// <summary>
        /// Gets or sets the Severity.
        /// </summary>
        public SeverityModel Severity { get; set; }

        /// <summary>
        /// Gets or sets the Source.
        /// </summary>
        public SourceModel Source { get; set; }

        /// <summary>
        /// Gets or sets the Colour.
        /// </summary>
        public ColourModel Colour { get; set; }

        /// <summary>
        /// Gets or sets the IsActive.
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
