using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The working schedule entity.
    /// </summary>
    public class WorkingScheduleEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the organization id.
        /// </summary>
        public int? OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the working schedule name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the organization.
        /// </summary>
        public OrganizationEntity Organization { get; set; }

        /// <summary>
        /// Gets or sets the detail.
        /// </summary>
        public ICollection<WorkingScheduleDetailEntity> Detail { get; set; }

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
