
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The machine configuration image entity.
    /// </summary>
    public class MachineConfigurationImageEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the machine model image id.
        /// </summary>
        public int MachineModelImageId { get; set; }

        /// <summary>
        /// Gets or sets the Machine configuration id.
        /// </summary>
        public int MachineConfigurationId { get; set; }

        /// <summary>
        /// Gets or sets the file path of the image.
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// Gets or sets the Machine configuration.
        /// </summary>
        public MachineConfigurationEntity MachineConfiguration { get; set; }

        /// <summary>
        /// Gets or sets the machine model image.
        /// </summary>
        public MachineModelImageEntity MachineModelImage { get; set; }
    }
}
