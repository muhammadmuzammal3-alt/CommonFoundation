using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The machine model entity.
    /// </summary>
    public class MachineModelEntity : BaseEntity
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
        /// Gets or sets the Machine family id.
        /// </summary>
        public int? MachineFamilyId { get; set; }

        /// <summary>
        /// Gets or sets the Machine family.
        /// </summary>
        public MachineFamilyEntity MachineFamily { get; set; }

        /// <summary>
        /// Gets or sets the machine model images.
        /// </summary>
        public ICollection<MachineModelImageEntity> MachineModelImages { get; set; }

        /// <summary>
        /// Gets or sets the machine configurations.
        /// </summary>
        public ICollection<MachineConfigurationEntity> MachineConfigurations { get; set; }
    }
}
