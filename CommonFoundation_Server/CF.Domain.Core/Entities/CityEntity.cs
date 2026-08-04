using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The city entity.
    /// </summary>
    public class CityEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the name latin.
        /// </summary>
        public string NameLatin { get; set; }

        /// <summary>
        /// Gets or sets the country id.
        /// </summary>
        public int? CountyId { get; set; }

        /// <summary>
        /// Gets or sets the country.
        /// </summary>
        public CountyEntity County { get; set; }

        /// <summary>
        /// Gets or sets the country id.
        /// </summary>
        public int? CountryId { get; set; }

        /// <summary>
        /// Gets or sets the country.
        /// </summary>
        public CountryEntity Country { get; set; }

        /// <summary>
        /// Gets or sets the addresses.
        /// </summary>
        public ICollection<AddressEntity> Addresses { get; set; }
    }
}
