using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The location entity.
    /// </summary>
    public class LocationEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the organization id.
        /// </summary>
        public int? OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the address id.
        /// </summary>
        public int? AddressId { get; set; }

        /// <summary>
        /// Gets or sets the holiday profile id.
        /// </summary>
        public int? HolidayProfileId { get; set; }

        /// <summary>
        /// Gets or sets the working schedule id.
        /// </summary>
        public int? WorkingScheduleId { get; set; }

        /// <summary>
        /// Gets or sets the address.
        /// </summary>
        public AddressEntity Address { get; set; }

        /// <summary>
        /// Gets or sets the organization.
        /// </summary>
        public OrganizationEntity Organization { get; set; }

        /// <summary>
        /// Gets or sets the holiday profile.
        /// </summary>
        public HolidayProfileEntity HolidayProfile { get; set; }

        /// <summary>
        /// Gets or sets the working schedule.
        /// </summary>
        public WorkingScheduleEntity WorkingSchedule { get; set; }

        /// <summary>
        /// Gets or sets the service points.
        /// </summary>
        public ICollection<ServicePointEntity> ServicePoints { get; set; }

        /// <summary>
        /// Gets or sets the service points.
        /// </summary>
        public ICollection<ContactLocationEntity> ContactLocations { get; set; }
    }
}
