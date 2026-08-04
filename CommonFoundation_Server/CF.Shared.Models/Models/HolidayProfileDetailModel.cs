using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{
    /// <summary>
    /// The Holiday Profile detail Model.
    /// </summary>
    public class HolidayProfileDetailModel
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the date of the holiday.
        /// Utc format.
        /// </summary>
        [Required]
        public long Date { get; set; }

        /// <summary>
        /// Gets or sets the to date of the holiday profile.
        /// Will be used to select range i.e., (from) date -> to date.
        /// Utc format.
        /// </summary>
        public long? ToDate { get; set; }

        public bool Stable { get; set; }
    }
}
