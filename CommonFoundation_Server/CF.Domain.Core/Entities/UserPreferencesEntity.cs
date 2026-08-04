using System.ComponentModel.DataAnnotations;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The user role mapping entity to resolve 1-1 relation between User and User Preferences.
    /// </summary>
    public class UserPreferencesEntity
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the user.
        /// </summary>
        public UserEntity User { get; set; }

        /// <summary>
        /// Right now user preferences only contains locale property.
        /// Locale property can store any string value, which is stored and read by front end.
        /// Front end contians logic to show language specific text based on saved and preferred locale.
        /// Front end supports two locale, "en" for English and "el" for Greek.
        /// </summary>
        public string Locale { get; set; }

        public int? PageSize { get; set; }

        [StringLength(50)]
        public string LanguageOrientation { get; set; }
    }
}
