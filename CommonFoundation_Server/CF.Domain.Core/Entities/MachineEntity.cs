using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The machine entity.
    /// </summary>
    public class MachineEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the machine configuration id.
        /// </summary>
        public int? ConfigId { get; set; }

        /// <summary>
        /// Gets or sets the serial number.
        /// </summary>
        public string SerialNumber { get; set; }

        /// <summary>
        /// Gets or sets the production date.
        /// Gets or sets the date in unix timestamp format.
        /// </summary>
        public long? ProductionDate { get; set; }

        /// <summary>
        /// Gets or sets the machine configuration.
        /// </summary>
        public MachineConfigurationEntity Config { get; set; }

        /// <summary>
        /// Gets or sets the machine configuration images.
        /// </summary>
        public ICollection<MachineImageEntity> MachineImages { get; set; }

        /// <summary>
        /// Gets or sets the service points.
        /// </summary>
        public ICollection<ServicePointEntity> ServicePoints { get; set; }
    }
}
