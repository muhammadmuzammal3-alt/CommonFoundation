using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models.Privileges
{
    /// <summary>
    /// The user preferences Model.
    /// </summary>
    public class UserPreferencesModel
    {
        /// <summary>
        /// Right now user preferences only contains locale property.
        /// Locale property can store any string value, which is stored and read by front end.
        /// Front end contians logic to show language specific text based on saved and preferred locale.
        /// Front end supports two locale, "en" for English and "el" for Greek.
        /// </summary>
        [MaxLength(50)]
        public string? Locale { get; set; } = "en";

        /// <summary>
        /// Get or sets the page size used to display number of rows in grid
        /// </summary>
        public int? PageSize { get; set; } = 100;

        /// <summary>
        /// Language orientation left to right (ltr) or right to left (rtl)
        /// </summary>
        [StringLength(50)]
        public string LanguageOrientation { get; set; } = "ltr";
    }
}
