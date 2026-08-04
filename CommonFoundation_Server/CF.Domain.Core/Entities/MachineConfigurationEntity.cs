
using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The machine configuration entity.
    /// </summary>
    public class MachineConfigurationEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the machine model id.
        /// </summary>
        public int MachineModelId { get; set; }

        /// <summary>
        /// Gets or sets the MachineModel.
        /// </summary>
        public MachineModelEntity MachineModel { get; set; }

        /// <summary>
        /// Gets or sets the Peripherals associated with the machine configuration.
        /// </summary>
        public ICollection<MachineConfigurationPeripheralEntity> MachineConfigurationPeripherals { get; set; }

        /// <summary>
        /// Gets or sets the Images associated with the machine configuration.
        /// </summary>
        public ICollection<MachineConfigurationImageEntity> MachineConfigurationImages { get; set; }
    }
}
