using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The machine family entity.
    /// </summary>
    public class MachineFamilyEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Vendor id.
        /// </summary>
        public int? VendorId { get; set; }

        /// <summary>
        /// Gets or sets the Vendor.
        /// </summary>
        public VendorEntity Vendor { get; set; }

        /// <summary>
        /// Gets or sets the machine models.
        /// </summary>
        public ICollection<MachineModelEntity> MachineModels { get; set; }
    }
}
