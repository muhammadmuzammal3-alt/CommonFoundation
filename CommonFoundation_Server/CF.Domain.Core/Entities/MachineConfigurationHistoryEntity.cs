
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The machine configuration history entity.
    /// </summary>
    public class MachineConfigurationHistoryEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the machine id.
        /// </summary>
        public int MachineId { get; set; }

        /// <summary>
        /// Gets or sets the Machine configuration id.
        /// </summary>
        public int MachineConfigurationId { get; set; }

        /// <summary>
        /// Gets or sets the Machine.
        /// </summary>
        public MachineEntity Machine { get; set; }

        /// <summary>
        /// Gets or sets the Machine configuration.
        /// </summary>
        public MachineConfigurationEntity MachineConfiguration { get; set; }
    }
}
