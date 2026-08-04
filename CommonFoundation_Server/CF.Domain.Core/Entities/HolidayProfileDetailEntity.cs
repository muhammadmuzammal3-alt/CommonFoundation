
using System.ComponentModel.DataAnnotations;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The holiday profile detail entity.
    /// </summary>
    public class HolidayProfileDetailEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the holiday profile id.
        /// </summary>
        public int HolidayProfileId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the date in unix timestamp format.
        /// </summary>
        [Required]
        public long Date { get; set; }

        /// <summary>
        /// Gets or sets to date in unix timestamp format.
        /// </summary>
        public long? ToDate { get; set; }

        /// <summary>
        /// Gets or sets holiday profile stable.
        /// </summary>
        public bool Stable { get; set; }

        /// <summary>
        /// Gets or sets the holiday profile.
        /// </summary>
        public HolidayProfileEntity HolidayProfile { get; set; }
    }
}
