using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The country entity.
    /// </summary>
    public class CountryEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the geographical depts.
        /// </summary>
        public ICollection<GeographicalDeptEntity> GeographicalDepts { get; set; }
    }
}
