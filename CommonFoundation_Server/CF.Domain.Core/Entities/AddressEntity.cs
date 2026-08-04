using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The address entity.
    /// </summary>
    public class AddressEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the street name.
        /// </summary>
        public string StreetName { get; set; }

        /// <summary>
        /// Gets or sets the street number.
        /// </summary>
        public string StreetNumber { get; set; }

        /// <summary>
        /// Gets or sets the post code.
        /// </summary>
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
        /// Gets or sets the longitute.
        /// </summary>
        public decimal? Longitude { get; set; }

        /// <summary>
        /// Gets or sets the latitude.
        /// </summary>
        public decimal? Latitude { get; set; }

        /// <summary>
        /// Gets or sets the state / province / region.
        /// </summary>
        public string? StateProvinceRegion { get; set; }

        /// <summary>
        /// Gets or sets the city.
        /// </summary>
        public CityEntity City { get; set; }

        /// <summary>
        /// Gets or sets the locations.
        /// </summary>
        public ICollection<LocationEntity> Locations { get; set; }
    }
}
