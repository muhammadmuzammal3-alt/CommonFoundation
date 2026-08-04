using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{
    /// <summary>
    /// The City Model.
    /// </summary>
    public class CityModel : IdNameModelBase
    {
        /// <summary>
        /// Gets or sets the latin name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string NameLatin { get; set; }

        /// <summary>
        /// Gets or sets the county id.
        /// </summary>
        public int CountyId { get; set; }

        /// <summary>
        /// Gets or sets the country id.
        /// </summary>
        public int CountryId { get; set; }

        /// <summary>
        /// Gets or sets the country.
        /// </summary>
        public CountryModel Country { get; set; }
    }
}
