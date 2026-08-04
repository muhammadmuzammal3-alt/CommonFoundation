using CF.Domain.Core.Entities.AppContainer;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The screen entity.
    /// </summary>
    public class ScreenEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the screen name.
        /// </summary>
        public string ScreenName { get; set; }

        /// <summary>
        /// Gets or sets the application id.
        /// </summary>
        public int ApplicationId { get; set; }

        /// <summary>
        /// Gets or sets the application.
        /// </summary>
        public ApplicationEntity Application { get; set; }

        /// <summary>
        /// Gets or sets the role screens.
        /// </summary>
        public ICollection<RoleScreenEntity> RoleScreens { get; set; }

        /// <summary>
        /// Gets or sets the screen columns.
        /// </summary>
        public ICollection<ScreenColumnEntity> ScreenColumns { get; set; }

        /// <summary>
        /// Gets or sets the column preferences.
        /// </summary>
        public ICollection<ColumnPreferenceEntity> ColumnPreferences { get; set; }

        /// <summary>
        /// Gets or sets the user screen preferences.
        /// </summary>
        public ICollection<UserScreenPreferenceEntity> UserScreenPreferences { get; set; }

        /// <summary>
        /// Gets or sets list of localizations
        /// </summary>
        public ICollection<LocalizationEntity> Localizations { get; set; }
    }
}
