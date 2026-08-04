using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The county entity.
    /// </summary>
    public class CountyEntity : BaseEntity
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
        /// Gets or sets the geographical dept id.
        /// </summary>
        public int? GeographicalDeptId { get; set; }


        /// <summary>
        /// Gets or sets the geographical dept.
        /// </summary>
        public GeographicalDeptEntity GeographicalDept { get; set; }

        /// <summary>
        /// Gets or sets the cities.
        /// </summary>
        public ICollection<CityEntity> Cities { get; set; }
    }
}
