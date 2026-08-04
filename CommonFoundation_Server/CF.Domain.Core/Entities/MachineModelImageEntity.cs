
using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The n-1 relation between MachineModel entity and its images.
    /// </summary>
    public class MachineModelImageEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the Machine model id.
        /// </summary>
        public int MachineModelId { get; set; }

        /// <summary>
        /// Gets or sets the asset's file path.
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// Gets or sets the Machine model.
        /// </summary>
        public MachineModelEntity MachineModel { get; set; }

        /// <summary>
        /// Gets or sets the machine configuration images.
        /// </summary>
        public ICollection<MachineConfigurationImageEntity> MachineConfigurationImages { get; set; }
    }
}
