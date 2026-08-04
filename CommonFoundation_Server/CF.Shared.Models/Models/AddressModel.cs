
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{
    /// <summary>
    /// The address Model.
    /// </summary>
    public class AddressModel
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets the address name.
        /// </summary>
        public string Name
        {
            get
            {
                if (string.IsNullOrWhiteSpace(StateProvinceRegion))
                    return $"{StreetNumber}, {StreetName}, {CityName}, {CountryName}";
                else
                    return $"{StreetNumber}, {StreetName}, {CityName}, {StateProvinceRegion}, {CountryName}";
            }
        }

        /// <summary>
        /// Gets or sets the street name.
        /// </summary>
        [MaxLength(50)]
        public string StreetName { get; set; }

        /// <summary>
        /// Gets or sets the street number.
        /// </summary>
        [MaxLength(50)]
        public string StreetNumber { get; set; }

        /// <summary>
        /// Gets or sets the post code.
        /// </summary>
        [MaxLength(50)]
        public string? PostCode { get; set; }

        /// <summary>
        /// Gets or sets the area id.
        /// </summary>
        public int? AreaId { get; set; }

        /// <summary>
        /// Gets or sets the city id.
        /// </summary>
        public int? CityId { get; set; }

        /// <summary>
        /// Gets or sets the city Name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string CityName { get; set; }

        /// <summary>
        /// Gets or sets the city Name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string CountryName { get; set; }

        /// <summary>
        /// Gets or sets the city Name.
        /// </summary>
        [MaxLength(50)]
        public string? CountryCode { get; set; }

        /// <summary>
        /// Gets or sets the longitute.
        /// </summary>
        public decimal? Longitude { get; set; }

        /// <summary>
        /// Gets or sets the latitude.
        /// </summary>
        public decimal? Latitude { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Gets or sets the state / province / region.
        /// </summary>
        public string? StateProvinceRegion { get; set; }

        /// <summary>
        /// Gets or sets the city.
        /// </summary>
        public CityModel City { get; set; }
    }
}
