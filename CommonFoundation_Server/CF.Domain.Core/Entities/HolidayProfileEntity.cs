using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The holiday profile entity.
    /// </summary>
    public class HolidayProfileEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the organization id.
        /// </summary>
        public int? OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the organization.
        /// </summary>
        public OrganizationEntity Organization { get; set; }

        /// <summary>
        /// Gets or sets the detail.
        /// </summary>
        public ICollection<HolidayProfileDetailEntity> Detail { get; set; }

        /// <summary>
        /// Gets or sets the locations.
        /// </summary>
        public ICollection<LocationEntity> Locations { get; set; }

        /// <summary>
        /// Gets or sets the service points.
        /// </summary>
        public ICollection<ServicePointEntity> ServicePoints { get; set; }
    }
}
