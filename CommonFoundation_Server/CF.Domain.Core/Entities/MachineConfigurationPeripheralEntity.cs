
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The n-n relation between MachineConfigurations and Peripherals entities.
    /// </summary>
    public class MachineConfigurationPeripheralEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the peripheral id.
        /// </summary>
        public int PeripheralId { get; set; }

        /// <summary>
        /// Gets or sets the Machine configuration id.
        /// </summary>
        public int MachineConfigurationId { get; set; }

        /// <summary>
        /// Gets or sets the peripheral.
        /// </summary>
        public PeripheralEntity Peripheral { get; set; }

        /// <summary>
        /// Gets or sets the Machine configuration.
        /// </summary>
        public MachineConfigurationEntity MachineConfiguration { get; set; }
    }
}
