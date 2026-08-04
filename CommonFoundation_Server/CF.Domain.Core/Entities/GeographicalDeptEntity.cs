using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The geographical department entity.
    /// </summary>
    public class GeographicalDeptEntity : BaseEntity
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
        public int? CountryId { get; set; }

        /// <summary>
        /// Gets or sets the country.
        /// </summary>
        public CountryEntity Country { get; set; }

        /// <summary>
        /// Gets or sets the counties.
        /// </summary>
        public ICollection<CountyEntity> Counties { get; set; }
    }
}
