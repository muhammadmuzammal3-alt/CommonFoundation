using CF.Shared.Models.Privileges;
using System.Collections.Generic;

namespace CF.Shared.Models.Models
{
    public class UserDetailModel
    {
        /// <summary>
        /// Gets or sets DateFormat.
        /// </summary>
        public DateFormatModel DateFormat { get; set; }

        /// <summary>
        /// Gets or sets ThousandSeparator.
        /// </summary>
        public ThousandSeparatorModel ThousandSeparator { get; set; }

        /// <summary>
        /// Gets or sets DecimalSeparator.
        /// </summary>
        public ThousandSeparatorModel DecimalSeparator { get; set; }

        /// <summary>
        /// Gets or sets the list of screen priviliges.
        /// </summary>
        public List<AdminReportsModel> Reports { get; set; } = new();

        /// <summary>
        /// Gets or sets the user preferences.
        /// Right now user preferences only contains locale property.
        /// Locale property can store any string value, which is stored and read by front end.
        /// Front end contians logic to show language specific text based on saved and preferred locale.
        /// Front end supports two locale, "en" for English and "el" for Greek.
        /// </summary>
        public UserPreferencesModel Preferences { get; set; }

        /// <summary>
        /// Gets or sets the Translation.
        /// </summary>
        public TranslationModelBase Translation { get; set; }
    }
}
