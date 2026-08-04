using CF.Shared.Models.Models;
using System.Collections.Generic;
using System.Linq;

namespace CF.Shared.Models.Privileges
{
    /// <summary>
    /// The user read privileges Model.
    /// </summary>
    public class UserReadPrivilegesModel : UserReadModel
    {
        /// <summary>
        /// Gets or sets the list of screen priviliges.
        /// </summary>
        public List<RoleScreenModel> ScreenPriviliges { get; set; }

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
        /// Gets or sets the column preferences.
        /// </summary>
        public List<ReadColPrivilegesModel> ColumnPreferences { get; set; }

        /// <summary>
        /// Gets or sets the screen preferences.
        /// </summary>
        public List<int> ScreenPreferences { get; set; }

        /// <summary>
        /// Gets or sets the screen page size preferences.
        /// </summary>
        public List<PageSizePreferenceModel> PageSizePreferences { get; set; }

        /// <summary>
        /// Gets or sets the screen filter preferences.
        /// </summary>
        public List<FilterPreferenceModel> FilterPreferences { get; set; }

        /// <summary>
        /// Gets or sets the allowed applications.
        /// </summary>
        public List<string> AllowedApplications { get; set; }

        /// <summary>
        /// Gets the allowed screens list.
        /// </summary>
        /// <returns>A list of string.</returns>
        public List<string> GetAllowedScreensList()
            => ScreenPriviliges != null ? ScreenPriviliges.Where(x => x.HasAdminOrCustomPrivilege()).Select(x => x.ScreenName).ToList() : new List<string>();
    }
}
