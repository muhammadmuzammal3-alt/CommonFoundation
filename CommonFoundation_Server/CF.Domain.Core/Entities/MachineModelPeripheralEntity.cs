
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The n-n relation between Machines and Peripherals entities.
    /// </summary>
    public class MachineModelPeripheralEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the Machine model id.
        /// </summary>
        public int MachineModelId { get; set; }

        /// <summary>
        /// Gets or sets the peripheral id.
        /// </summary>
        public int PeripheralId { get; set; }

        /// <summary>
        /// Gets or sets the Machine model.
        /// </summary>
        public MachineModelEntity MachineModel { get; set; }
        /// <summary>
        /// Gets or sets the peripheral.
        /// </summary>
        public PeripheralEntity Peripheral { get; set; }
    }
}
